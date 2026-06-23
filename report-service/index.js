const express = require('express');
const ExcelJS = require('exceljs');
const { Pool } = require('pg');

const app = express();
app.use(express.json());

const pool = new Pool({
  host: process.env.DB_HOST || 'localhost',
  port: process.env.DB_PORT || 5432,
  database: process.env.DB_NAME,
  user: process.env.DB_USER,
  password: process.env.DB_PASSWORD,
});

app.get('/health', (req, res) => {
  res.json({ status: 'ok', service: 'report-service' });
});

app.get('/reports/shipments', async (req, res) => {
  try {
    const { from, to, driverId, vehicleId, clientId } = req.query;

    let query = `
      SELECT 
        s."TrackingNumber" AS "Número de Guía",
        u."FullName" AS "Cliente",
        COALESCE(du."FullName", 'Sin asignar') AS "Conductor",
        CONCAT(r."OriginAddress", ' → ', r."DestinationAddress") AS "Ruta",
        s."EstimatedDeliveryDate" AS "Fecha Estimada",
        s."ActualDeliveryDate" AS "Fecha Entrega",
        s."Status" AS "Estado",
        s."Cost" AS "Costo",
        s."Priority" AS "Prioridad",
        s."WeightKg" AS "Peso (kg)",
        s."MerchandiseType" AS "Tipo Mercancía"
      FROM "Shipments" s
      JOIN "Users" u ON s."ClientId" = u."Id"
      LEFT JOIN "Drivers" d ON s."DriverId" = d."Id"
      LEFT JOIN "Users" du ON d."UserId" = du."Id"
      LEFT JOIN "Routes" r ON s."RouteId" = r."Id"
      WHERE s."IsDeleted" = FALSE
    `;

    const params = [];
    let paramCount = 1;

    if (from) {
      query += ` AND s."CreatedAt" >= $${paramCount++}`;
      params.push(new Date(from));
    }
    if (to) {
      query += ` AND s."CreatedAt" <= $${paramCount++}`;
      params.push(new Date(to));
    }
    if (driverId) {
      query += ` AND s."DriverId" = $${paramCount++}`;
      params.push(driverId);
    }
    if (vehicleId) {
      query += ` AND s."VehicleId" = $${paramCount++}`;
      params.push(vehicleId);
    }
    if (clientId) {
      query += ` AND s."ClientId" = $${paramCount++}`;
      params.push(clientId);
    }

    query += ` ORDER BY s."CreatedAt" DESC`;

    const result = await pool.query(query, params);

    // Crear Excel
    const workbook = new ExcelJS.Workbook();
    workbook.creator = 'LogiTrack';
    workbook.created = new Date();

    const worksheet = workbook.addWorksheet('Envíos', {
      pageSetup: { fitToPage: true, orientation: 'landscape' }
    });

    // Título
    worksheet.mergeCells('A1:K1');
    const titleCell = worksheet.getCell('A1');
    titleCell.value = `Reporte de Envíos — LogiTrack — ${new Date().toLocaleDateString('es-CO')}`;
    titleCell.font = { bold: true, size: 14, color: { argb: 'FFFFFFFF' } };
    titleCell.fill = { type: 'pattern', pattern: 'solid', fgColor: { argb: 'FF1B4F72' } };
    titleCell.alignment = { horizontal: 'center', vertical: 'middle' };
    worksheet.getRow(1).height = 30;

    // Columnas
    worksheet.columns = [
      { key: 'Número de Guía',    width: 22 },
      { key: 'Cliente',           width: 25 },
      { key: 'Conductor',         width: 25 },
      { key: 'Ruta',              width: 40 },
      { key: 'Fecha Estimada',    width: 18 },
      { key: 'Fecha Entrega',     width: 18 },
      { key: 'Estado',            width: 15 },
      { key: 'Costo',             width: 14 },
      { key: 'Prioridad',         width: 14 },
      { key: 'Peso (kg)',         width: 12 },
      { key: 'Tipo Mercancía',    width: 20 },
    ];

    // Encabezados
    const headerRow = worksheet.addRow(worksheet.columns.map(c => c.key));
    headerRow.eachCell(cell => {
      cell.font = { bold: true, color: { argb: 'FFFFFFFF' } };
      cell.fill = { type: 'pattern', pattern: 'solid', fgColor: { argb: 'FF2E86C1' } };
      cell.alignment = { horizontal: 'center', vertical: 'middle' };
      cell.border = {
        top: { style: 'thin' }, bottom: { style: 'thin' },
        left: { style: 'thin' }, right: { style: 'thin' }
      };
    });
    worksheet.getRow(2).height = 20;

    // Colores por estado
    const statusColors = {
      Delivered: 'FFD5F5E3',
      Cancelled: 'FFFDECEA',
      Failed:    'FFFDECEA',
      Pending:   'FFFFF9C4',
      Assigned:  'FFE3F2FD',
      InTransit: 'FFE8F5E9',
    };

    // Datos
    result.rows.forEach((row, index) => {
      const dataRow = worksheet.addRow([
        row['Número de Guía'],
        row['Cliente'],
        row['Conductor'],
        row['Ruta'],
        row['Fecha Estimada'] ? new Date(row['Fecha Estimada']).toLocaleDateString('es-CO') : '—',
        row['Fecha Entrega']  ? new Date(row['Fecha Entrega']).toLocaleDateString('es-CO')  : '—',
        row['Estado'],
        parseFloat(row['Costo'] || 0).toLocaleString('es-CO', { style: 'currency', currency: 'COP' }),
        row['Prioridad'],
        row['Peso (kg)'],
        row['Tipo Mercancía'],
      ]);

      const bgColor = statusColors[row['Estado']] || (index % 2 === 0 ? 'FFF5F5F5' : 'FFFFFFFF');
      dataRow.eachCell(cell => {
        cell.fill = { type: 'pattern', pattern: 'solid', fgColor: { argb: bgColor } };
        cell.border = {
          top: { style: 'thin', color: { argb: 'FFD0D0D0' } },
          bottom: { style: 'thin', color: { argb: 'FFD0D0D0' } },
          left: { style: 'thin', color: { argb: 'FFD0D0D0' } },
          right: { style: 'thin', color: { argb: 'FFD0D0D0' } },
        };
        cell.alignment = { vertical: 'middle' };
      });
    });

    // Fila de totales
    const totalRow = worksheet.addRow([
      `Total: ${result.rows.length} envíos`, '', '', '', '', '', '',
      result.rows.reduce((sum, r) => sum + parseFloat(r['Costo'] || 0), 0)
        .toLocaleString('es-CO', { style: 'currency', currency: 'COP' }),
      '', '', ''
    ]);
    totalRow.eachCell(cell => {
      cell.font = { bold: true };
      cell.fill = { type: 'pattern', pattern: 'solid', fgColor: { argb: 'FFD6EAF8' } };
    });

    // Responder con el archivo
    res.setHeader('Content-Type', 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet');
    res.setHeader('Content-Disposition', `attachment; filename=reporte-envios-${Date.now()}.xlsx`);

    await workbook.xlsx.write(res);
    res.end();

  } catch (err) {
    console.error('Error generando reporte:', err);
    res.status(500).json({ error: err.message });
  }
});

const PORT = process.env.PORT || 8003;
app.listen(PORT, () => {
  console.log(`Report service corriendo en puerto ${PORT}`);
});