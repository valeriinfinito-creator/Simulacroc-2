const express = require('express');
const http = require('http');
const { Server } = require('socket.io');
const nodemailer = require('nodemailer');
const { Pool } = require('pg');
const cron = require('node-cron');

const app = express();
app.use(express.json());

const server = http.createServer(app);
const io = new Server(server, {
  cors: { origin: '*' }
});

// Conexión a PostgreSQL
const pool = new Pool({
  host: process.env.DB_HOST || 'localhost',
  port: process.env.DB_PORT || 5432,
  database: process.env.DB_NAME,
  user: process.env.DB_USER,
  password: process.env.DB_PASSWORD,
});

// Transporte de email
const transporter = nodemailer.createTransport({
  host: process.env.SMTP_HOST,
  port: parseInt(process.env.SMTP_PORT || '587'),
  secure: false,
  auth: {
    user: process.env.SMTP_USER,
    pass: process.env.SMTP_PASSWORD,
  },
});

// Usuarios conectados por socket
const connectedUsers = new Map();

io.on('connection', (socket) => {
  console.log('Cliente conectado:', socket.id);

  socket.on('register', (userId) => {
    connectedUsers.set(userId, socket.id);
    console.log(`Usuario ${userId} registrado`);
  });

  socket.on('disconnect', () => {
    for (const [userId, socketId] of connectedUsers.entries()) {
      if (socketId === socket.id) {
        connectedUsers.delete(userId);
        break;
      }
    }
  });
});

// Templates de notificaciones
const templates = {
  ShipmentCreated: (payload) => ({
    subject: ' Envío creado exitosamente',
    html: `<h2>Tu envío ha sido registrado</h2>
           <p>Número de guía: <strong>${payload.TrackingNumber}</strong></p>
           <p>Puedes rastrear tu envío en cualquier momento.</p>`
  }),
  ShipmentAssigned: (payload) => ({
    subject: ' Conductor asignado a tu envío',
    html: `<h2>Tu envío tiene conductor asignado</h2>
           <p>Guía: <strong>${payload.TrackingNumber}</strong></p>
           <p>Conductor: <strong>${payload.DriverName}</strong></p>`
  }),
  ShipmentDelivered: (payload) => ({
    subject: ' Envío entregado',
    html: `<h2>Tu envío fue entregado</h2>
           <p>Guía: <strong>${payload.TrackingNumber}</strong></p>`
  }),
  IncidentReported: (payload) => ({
    subject: ' Incidencia en tu envío',
    html: `<h2>Se reportó una incidencia</h2>
           <p>Guía: <strong>${payload.TrackingNumber}</strong></p>
           <p>Tu envío requiere atención.</p>`
  }),
  ShipmentStatusUpdated: (payload) => ({
    subject: ` Estado actualizado: ${payload.Status}`,
    html: `<h2>Estado de tu envío actualizado</h2>
           <p>Guía: <strong>${payload.TrackingNumber}</strong></p>
           <p>Nuevo estado: <strong>${payload.Status}</strong></p>`
  }),
};

// Enviar notificación in-app via socket
async function sendInAppNotification(userId, event, title, message, idempotencyKey) {
  try {
    // Verificar idempotencia
    const exists = await pool.query(
      'SELECT "Id" FROM "Notifications" WHERE "IdempotencyKey" = $1',
      [idempotencyKey]
    );
    if (exists.rows.length > 0) {
      console.log(`Notificación duplicada ignorada: ${idempotencyKey}`);
      return;
    }

    // Guardar en BD
    await pool.query(
      `INSERT INTO "Notifications" 
       ("Id","UserId","Event","Type","Title","Message","IdempotencyKey","CreatedAt")
       VALUES (gen_random_uuid(),$1,$2,'InApp',$3,$4,$5,NOW())`,
      [userId, event, title, message, idempotencyKey]
    );

    // Enviar por socket si está conectado
    const socketId = connectedUsers.get(userId);
    if (socketId) {
      io.to(socketId).emit('notification', { event, title, message });
    }
  } catch (err) {
    console.error('Error enviando notificación in-app:', err.message);
  }
}

// Enviar email
async function sendEmail(to, subject, html) {
  try {
    await transporter.sendMail({
      from: `"LogiTrack" <${process.env.SMTP_USER}>`,
      to,
      subject,
      html,
    });
    console.log(`Email enviado a ${to}`);
  } catch (err) {
    console.error('Error enviando email:', err.message);
  }
}

// Procesar mensajes del outbox
async function processOutbox() {
  try {
    const result = await pool.query(
      `SELECT * FROM "OutboxMessages" 
       WHERE "IsProcessed" = FALSE AND "RetryCount" < 3
       ORDER BY "CreatedAt" ASC
       LIMIT 10`
    );

    for (const message of result.rows) {
      try {
        const payload = JSON.parse(message.Payload);
        const template = templates[message.EventType];

        if (!template) {
          console.log(`Sin template para evento: ${message.EventType}`);
          continue;
        }

        const { subject, html } = template(payload);
        const idempotencyKey = `${message.EventType}-${message.Id}`;

        // Obtener email del cliente
        if (payload.ClientId) {
          const userResult = await pool.query(
            'SELECT "Email", "Id" FROM "Users" WHERE "Id" = $1',
            [payload.ClientId]
          );

          if (userResult.rows.length > 0) {
            const user = userResult.rows[0];
            await sendEmail(user.Email, subject, html);
            await sendInAppNotification(
              user.Id, message.EventType,
              subject, html, idempotencyKey
            );
          }
        }

        // Marcar como procesado
        await pool.query(
          `UPDATE "OutboxMessages" 
           SET "IsProcessed" = TRUE, "ProcessedAt" = NOW()
           WHERE "Id" = $1`,
          [message.Id]
        );

      } catch (err) {
        console.error(`Error procesando mensaje ${message.Id}:`, err.message);
        await pool.query(
          `UPDATE "OutboxMessages" 
           SET "RetryCount" = "RetryCount" + 1, "Error" = $1
           WHERE "Id" = $2`,
          [err.message, message.Id]
        );
      }
    }
  } catch (err) {
    console.error('Error en processOutbox:', err.message);
  }
}

// Cron: procesar outbox cada 10 segundos
cron.schedule('*/10 * * * * *', processOutbox);

// Endpoints
app.get('/health', (req, res) => {
  res.json({ status: 'ok', service: 'notification-service' });
});

app.post('/notify', async (req, res) => {
  const { userId, event, title, message, idempotencyKey } = req.body;
  await sendInAppNotification(userId, event, title, message, idempotencyKey);
  res.json({ ok: true });
});

const PORT = process.env.PORT || 8002;
server.listen(PORT, () => {
  console.log(`Notification service corriendo en puerto ${PORT}`);
});