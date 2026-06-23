# LogiTrack 

Plataforma unificada de gestión logística con trazabilidad en tiempo real, validación de entregas por IA y notificaciones omnicanal.

---

## Arquitectura
┌─────────────────────────────────────────────────────┐

│                   Docker Compose                     │

│                                                     │

│  ┌─────────────┐  ┌─────────────┐  ┌─────────────┐ │

│  │  .NET 10    │  │  Python     │  │  Node.js    │ │

│  │  Core API   │  │  AI Service │  │  Notif +    │ │

│  │  :8080      │  │  :8001      │  │  Reports    │ │

│  └──────┬──────┘  └──────┬──────┘  │  :8002/8003 │ │

│         │                │          └──────┬──────┘ │

│  ┌──────▼────────────────▼─────────────────▼──────┐ │

│  │                  PostgreSQL :5432               │ │

│  └─────────────────────────────────────────────────┘ │

│  ┌─────────────────────────────────────────────────┐ │

│  │                  MinIO :9000                    │ │

│  └─────────────────────────────────────────────────┘ │

└─────────────────────────────────────────────────────┘
---

### Stack
| Capa | Tecnología | Justificación |
|---|---|---|
| Core API | .NET 10 / ASP.NET Core | Obligatorio. Clean Architecture |
| Validación IA | Python FastAPI + Claude Vision | OCR de guías de entrega |
| Notificaciones | Node.js + Socket.io + Nodemailer | Tiempo real + email real |
| Reportes | Node.js + ExcelJS | Generación de .xlsx profesional |
| Base de datos | PostgreSQL + PostGIS | Soporte geoespacial para GPS |
| Storage | MinIO | Object storage S3-compatible para evidencias |
| Orquestación | Docker Compose | Entorno reproducible en un comando |

---

## Decisiones Arquitectónicas

### Clean Architecture en el Core
El core .NET sigue Clean Architecture con 4 capas: `Domain → Application → Infrastructure → API`. El negocio no depende de frameworks ni de la base de datos. Si mañana cambia el ORM o la BD, solo se toca Infrastructure.

### Inicialización de BD via SQL puro
Las tablas se crean con `init.sql` montado en Docker, no con migraciones automáticas de EF. Esto evita el riesgo de correr migraciones destructivas en producción sin control. EF se usa únicamente para queries.

### Outbox Pattern
Cuando se crea o actualiza un envío, el evento se guarda en la tabla `OutboxMessages` dentro de la misma transacción. El servicio de notificaciones lo procesa cada 10 segundos. Así nunca se pierde una notificación aunque el servicio esté caído momentáneamente.

### Idempotencia en Notificaciones
Cada notificación tiene un `IdempotencyKey` único. Si el sistema intenta enviar la misma notificación dos veces (por un retry), la segunda se ignora silenciosamente.

### Soft Delete
Nada se borra físicamente. Todo se marca con `IsDeleted = true`. El administrador puede auditar el historial completo en cualquier momento.

### Rate Limiting
La API tiene rate limiting por IP: 100 requests/minuto en general y 10 requests/5 minutos en endpoints de autenticación. Protección básica contra abuso y fuerza bruta.

### Versionamiento de API
Todos los endpoints viven bajo `/api/v1/`. Cuando se necesiten cambios breaking, se puede lanzar `/api/v2/` sin romper clientes existentes.

### Separación de Servicios por Responsabilidad
- **IA**: puede fallar sin tumbar las entregas
- **Notificaciones**: escala independientemente del core
- **Reportes**: intensivo en memoria, aislado del core

---

## Levantar el proyecto

### Prerrequisitos
- Docker Desktop instalado y corriendo
- Git

### Pasos

**1. Clonar el repositorio**
```bash
git clone <url-del-repo>
cd LogiTrack
```

**2. Configurar variables de entorno**
```bash
cp .env.example .env
# Editar .env con tus credenciales
```

**3. Levantar todo**
```bash
docker-compose up --build
```

**4. Verificar servicios**
| Servicio | URL |
|---|---|
| Core API | http://localhost:8080 |
| Swagger | http://localhost:8080/swagger |
| AI Service | http://localhost:8001 |
| Notificaciones | http://localhost:8002 |
| Reportes | http://localhost:8003 |
| MinIO Console | http://localhost:9001 |

---

## Credenciales por defecto

| Usuario | Email | Password | Rol |
|---|---|---|---|
| Administrador | admin@logitrack.com | password | Admin |

> Cambiar la contraseña después del primer login.

---

## Endpoints principales

### Auth
POST /api/v1/auth/login

POST /api/v1/auth/register

### Envíos
GET    /api/v1/shipments

POST   /api/v1/shipments

GET    /api/v1/shipments/{id}

GET    /api/v1/shipments/tracking/{trackingNumber}

GET    /api/v1/shipments/my-shipments

PUT    /api/v1/shipments/{id}/assign

PUT    /api/v1/shipments/{id}/status

### Conductores
GET    /api/v1/drivers

POST   /api/v1/drivers

PUT    /api/v1/drivers/{id}

PATCH  /api/v1/drivers/{id}/toggle-active

GET    /api/v1/drivers/{id}/availability

### Vehículos
GET    /api/v1/vehicles

POST   /api/v1/vehicles

PUT    /api/v1/vehicles/{id}/maintenance

### Dashboard
GET    /api/v1/dashboard/operational

GET    /api/v1/dashboard/financial?from=&to=

### Reportes Excel
GET    http://localhost:8003/reports/shipments?from=&to=&driverId=&clientId=

### Validación IA
POST   http://localhost:8001/validate-delivery  (multipart/form-data)
---

## Roles y permisos

| Endpoint | Admin | Operador | Conductor | Cliente |
|---|---|---|---|---|
| Ver todos los envíos | Si | Si | No | No |
| Crear envío | Si | Si | No | Si |
| Asignar conductor | Si | Si | No | No |
| Ver mis envíos | No | No | No | Si |
| Reportar incidencia | No | No | Si | No |
| Dashboard operativo | Si | Si | No | No |
| Dashboard financiero | Si | No | No | No |
| Gestionar tarifas | Si | No | No | No |
| Gestionar usuarios | Si | No | No | No |

---

## Health Checks
Todos los servicios exponen `/health`:
```bash
curl http://localhost:8080/health
curl http://localhost:8001/health
curl http://localhost:8002/health
curl http://localhost:8003/health
```