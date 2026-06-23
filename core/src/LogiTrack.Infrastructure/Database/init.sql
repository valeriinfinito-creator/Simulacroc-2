CREATE EXTENSION IF NOT EXISTS "uuid-ossp";
CREATE EXTENSION IF NOT EXISTS postgis;

CREATE TABLE IF NOT EXISTS "Users" (
    "Id" UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    "FullName" VARCHAR(200) NOT NULL,
    "Email" VARCHAR(200) NOT NULL UNIQUE,
    "PasswordHash" TEXT NOT NULL,
    "Role" VARCHAR(50) NOT NULL,
    "IsActive" BOOLEAN NOT NULL DEFAULT TRUE,
    "LastLoginAt" TIMESTAMPTZ,
    "CreatedAt" TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    "UpdatedAt" TIMESTAMPTZ,
    "IsDeleted" BOOLEAN NOT NULL DEFAULT FALSE,
    "DeletedAt" TIMESTAMPTZ,
    "DeletedBy" VARCHAR(200)
);

CREATE TABLE IF NOT EXISTS "Drivers" (
    "Id" UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    "UserId" UUID NOT NULL REFERENCES "Users"("Id"),
    "LicenseNumber" VARCHAR(100) NOT NULL,
    "Phone" VARCHAR(50) NOT NULL,
    "IsAvailable" BOOLEAN NOT NULL DEFAULT TRUE,
    "CurrentLatitude" DOUBLE PRECISION,
    "CurrentLongitude" DOUBLE PRECISION,
    "CreatedAt" TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    "UpdatedAt" TIMESTAMPTZ,
    "IsDeleted" BOOLEAN NOT NULL DEFAULT FALSE,
    "DeletedAt" TIMESTAMPTZ,
    "DeletedBy" VARCHAR(200)
);

CREATE TABLE IF NOT EXISTS "Vehicles" (
    "Id" UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    "Plate" VARCHAR(20) NOT NULL,
    "Brand" VARCHAR(100) NOT NULL,
    "Model" VARCHAR(100) NOT NULL,
    "Year" INT NOT NULL,
    "MaxCapacityKg" DOUBLE PRECISION NOT NULL,
    "IsActive" BOOLEAN NOT NULL DEFAULT TRUE,
    "NextMaintenanceDate" TIMESTAMPTZ,
    "DriverId" UUID REFERENCES "Drivers"("Id"),
    "CreatedAt" TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    "UpdatedAt" TIMESTAMPTZ,
    "IsDeleted" BOOLEAN NOT NULL DEFAULT FALSE,
    "DeletedAt" TIMESTAMPTZ,
    "DeletedBy" VARCHAR(200)
);

CREATE TABLE IF NOT EXISTS "Routes" (
    "Id" UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    "OriginAddress" TEXT NOT NULL,
    "OriginLatitude" DOUBLE PRECISION NOT NULL,
    "OriginLongitude" DOUBLE PRECISION NOT NULL,
    "DestinationAddress" TEXT NOT NULL,
    "DestinationLatitude" DOUBLE PRECISION NOT NULL,
    "DestinationLongitude" DOUBLE PRECISION NOT NULL,
    "EstimatedDistanceKm" DOUBLE PRECISION NOT NULL,
    "EstimatedDurationMinutes" INT NOT NULL,
    "CreatedAt" TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    "UpdatedAt" TIMESTAMPTZ,
    "IsDeleted" BOOLEAN NOT NULL DEFAULT FALSE,
    "DeletedAt" TIMESTAMPTZ,
    "DeletedBy" VARCHAR(200)
);

CREATE TABLE IF NOT EXISTS "Shipments" (
    "Id" UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    "TrackingNumber" VARCHAR(50) NOT NULL UNIQUE,
    "Status" VARCHAR(50) NOT NULL DEFAULT 'Pending',
    "Priority" VARCHAR(50) NOT NULL DEFAULT 'Medium',
    "MerchandiseType" VARCHAR(200) NOT NULL,
    "WeightKg" DOUBLE PRECISION NOT NULL,
    "Observations" TEXT,
    "EstimatedDeliveryDate" TIMESTAMPTZ,
    "ActualDeliveryDate" TIMESTAMPTZ,
    "Cost" NUMERIC(18,2) NOT NULL DEFAULT 0,
    "ClientId" UUID NOT NULL REFERENCES "Users"("Id"),
    "DriverId" UUID REFERENCES "Drivers"("Id"),
    "VehicleId" UUID REFERENCES "Vehicles"("Id"),
    "RouteId" UUID NOT NULL REFERENCES "Routes"("Id"),
    "CreatedAt" TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    "UpdatedAt" TIMESTAMPTZ,
    "IsDeleted" BOOLEAN NOT NULL DEFAULT FALSE,
    "DeletedAt" TIMESTAMPTZ,
    "DeletedBy" VARCHAR(200)
);

CREATE TABLE IF NOT EXISTS "DeliveryEvidences" (
    "Id" UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    "ShipmentId" UUID NOT NULL REFERENCES "Shipments"("Id"),
    "PhotoUrl" TEXT NOT NULL,
    "Latitude" DOUBLE PRECISION NOT NULL,
    "Longitude" DOUBLE PRECISION NOT NULL,
    "CapturedAt" TIMESTAMPTZ NOT NULL,
    "ReceiverName" VARCHAR(200),
    "ReceiverIdNumber" VARCHAR(100),
    "GuideNumber" VARCHAR(100),
    "ValidationResult" VARCHAR(50) NOT NULL DEFAULT 'PendingReview',
    "ValidationNotes" TEXT,
    "CapturedByUserId" UUID NOT NULL REFERENCES "Users"("Id"),
    "CreatedAt" TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    "UpdatedAt" TIMESTAMPTZ,
    "IsDeleted" BOOLEAN NOT NULL DEFAULT FALSE,
    "DeletedAt" TIMESTAMPTZ,
    "DeletedBy" VARCHAR(200)
);

CREATE TABLE IF NOT EXISTS "Incidents" (
    "Id" UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    "ShipmentId" UUID NOT NULL REFERENCES "Shipments"("Id"),
    "Type" VARCHAR(50) NOT NULL,
    "Description" TEXT NOT NULL,
    "IsResolved" BOOLEAN NOT NULL DEFAULT FALSE,
    "ResolvedAt" TIMESTAMPTZ,
    "ReportedByUserId" UUID NOT NULL REFERENCES "Users"("Id"),
    "CreatedAt" TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    "UpdatedAt" TIMESTAMPTZ,
    "IsDeleted" BOOLEAN NOT NULL DEFAULT FALSE,
    "DeletedAt" TIMESTAMPTZ,
    "DeletedBy" VARCHAR(200)
);

CREATE TABLE IF NOT EXISTS "ShipmentEvents" (
    "Id" UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    "ShipmentId" UUID NOT NULL REFERENCES "Shipments"("Id"),
    "Status" VARCHAR(50) NOT NULL,
    "Description" TEXT NOT NULL,
    "Latitude" DOUBLE PRECISION,
    "Longitude" DOUBLE PRECISION,
    "CreatedAt" TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    "UpdatedAt" TIMESTAMPTZ,
    "IsDeleted" BOOLEAN NOT NULL DEFAULT FALSE,
    "DeletedAt" TIMESTAMPTZ,
    "DeletedBy" VARCHAR(200)
);

CREATE TABLE IF NOT EXISTS "Notifications" (
    "Id" UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    "UserId" UUID NOT NULL REFERENCES "Users"("Id"),
    "Event" VARCHAR(50) NOT NULL,
    "Type" VARCHAR(50) NOT NULL,
    "Title" VARCHAR(200) NOT NULL,
    "Message" TEXT NOT NULL,
    "IsRead" BOOLEAN NOT NULL DEFAULT FALSE,
    "ReadAt" TIMESTAMPTZ,
    "IdempotencyKey" VARCHAR(200) UNIQUE,
    "CreatedAt" TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    "UpdatedAt" TIMESTAMPTZ,
    "IsDeleted" BOOLEAN NOT NULL DEFAULT FALSE,
    "DeletedAt" TIMESTAMPTZ,
    "DeletedBy" VARCHAR(200)
);

CREATE TABLE IF NOT EXISTS "OutboxMessages" (
    "Id" UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    "EventType" VARCHAR(100) NOT NULL,
    "Payload" TEXT NOT NULL,
    "IsProcessed" BOOLEAN NOT NULL DEFAULT FALSE,
    "ProcessedAt" TIMESTAMPTZ,
    "RetryCount" INT NOT NULL DEFAULT 0,
    "Error" TEXT,
    "ShipmentId" UUID REFERENCES "Shipments"("Id"),
    "CreatedAt" TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    "UpdatedAt" TIMESTAMPTZ,
    "IsDeleted" BOOLEAN NOT NULL DEFAULT FALSE,
    "DeletedAt" TIMESTAMPTZ,
    "DeletedBy" VARCHAR(200)
);

CREATE TABLE IF NOT EXISTS "AuditLogs" (
    "Id" UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    "UserId" UUID NOT NULL REFERENCES "Users"("Id"),
    "Action" VARCHAR(200) NOT NULL,
    "EntityName" VARCHAR(200) NOT NULL,
    "EntityId" VARCHAR(200),
    "OldValues" TEXT,
    "NewValues" TEXT,
    "IpAddress" VARCHAR(100),
    "CreatedAt" TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    "UpdatedAt" TIMESTAMPTZ,
    "IsDeleted" BOOLEAN NOT NULL DEFAULT FALSE,
    "DeletedAt" TIMESTAMPTZ,
    "DeletedBy" VARCHAR(200)
);

CREATE TABLE IF NOT EXISTS "FavoriteAddresses" (
    "Id" UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    "ClientId" UUID NOT NULL REFERENCES "Users"("Id"),
    "Label" VARCHAR(200) NOT NULL,
    "Address" TEXT NOT NULL,
    "RecipientName" VARCHAR(200),
    "RecipientPhone" VARCHAR(50),
    "CreatedAt" TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    "UpdatedAt" TIMESTAMPTZ,
    "IsDeleted" BOOLEAN NOT NULL DEFAULT FALSE,
    "DeletedAt" TIMESTAMPTZ,
    "DeletedBy" VARCHAR(200)
);

CREATE TABLE IF NOT EXISTS "Tariffs" (
    "Id" UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    "Name" VARCHAR(200) NOT NULL,
    "PricePerKm" NUMERIC(18,2) NOT NULL,
    "PricePerKg" NUMERIC(18,2) NOT NULL,
    "PriorityCharge" NUMERIC(18,2),
    "ApplicablePriority" VARCHAR(50),
    "IsActive" BOOLEAN NOT NULL DEFAULT TRUE,
    "CreatedAt" TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    "UpdatedAt" TIMESTAMPTZ,
    "IsDeleted" BOOLEAN NOT NULL DEFAULT FALSE,
    "DeletedAt" TIMESTAMPTZ,
    "DeletedBy" VARCHAR(200)
);

CREATE INDEX IF NOT EXISTS idx_shipments_client ON "Shipments"("ClientId");
CREATE INDEX IF NOT EXISTS idx_shipments_driver ON "Shipments"("DriverId");
CREATE INDEX IF NOT EXISTS idx_shipments_status ON "Shipments"("Status");
CREATE INDEX IF NOT EXISTS idx_shipments_tracking ON "Shipments"("TrackingNumber");
CREATE INDEX IF NOT EXISTS idx_outbox_unprocessed ON "OutboxMessages"("IsProcessed") WHERE "IsProcessed" = FALSE;
CREATE INDEX IF NOT EXISTS idx_audit_user ON "AuditLogs"("UserId");
CREATE INDEX IF NOT EXISTS idx_notifications_user ON "Notifications"("UserId");

INSERT INTO "Users" ("Id","FullName","Email","PasswordHash","Role","IsActive","CreatedAt")
VALUES (
    uuid_generate_v4(),
    'Administrador',
    'admin@logitrack.com',
    '$2a$11$N9qo8uLOickgx2ZMRZoMyeIjZAgcfl7p92ldGxad68LJZdL17lhWy',
    'Admin',
    TRUE,
    NOW()
) ON CONFLICT ("Email") DO NOTHING;
