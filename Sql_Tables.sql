

USE master;
GO

IF DB_ID('EstateXpert') IS NOT NULL
    DROP DATABASE EstateXpert;
GO

CREATE DATABASE EstateXpert;
GO

USE EstateXpert;
GO

-- 1. Common Deleted Records (Soft Delete Backup)
CREATE TABLE dbo.tbl_CommonDeletedRecords (
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    TableName   VARCHAR(50) NOT NULL,
    RecordId    INT NOT NULL,
    JsonData    VARCHAR(MAX) NOT NULL,
    DeletedBy   INT NULL,
    DeletedByName VARCHAR(100) NULL,
    DeletedAt   DATETIME DEFAULT GETDATE(),
    IpAddress   VARCHAR(45) NULL
);
GO

-- 2. Users Master
CREATE TABLE dbo.mtbl_User (
    UserId          INT IDENTITY(1,1) PRIMARY KEY,
    Email           VARCHAR(100) NOT NULL UNIQUE,
    PasswordHash    VARCHAR(255) NOT NULL,
    FullName        VARCHAR(100) NOT NULL,
    Phone           BIGINT NOT NULL UNIQUE CHECK (LEN(CAST(Phone AS VARCHAR(15))) <= 15),
    Role            VARCHAR(20) NOT NULL CHECK (Role IN ('Admin','Vendor','Agent','User')),
    IsActive        BIT DEFAULT 1,
    IsPremium       BIT DEFAULT 0,
    PremiumExpires  DATETIME NULL,
    FailedLoginCount TINYINT DEFAULT 0,
    LockedUntil     DATETIME NULL,
    IsDeleted       BIT DEFAULT 0,
    CreatedAt       DATETIME DEFAULT GETDATE(),
    CreatedBy       INT NULL,
    UpdatedAt       DATETIME NULL,
    UpdatedBy       INT NULL
);
GO

-- 3. Vendors (1:1)
CREATE TABLE dbo.mtbl_Vendor (
    VendorId    INT PRIMARY KEY REFERENCES dbo.mtbl_User(UserId),
    CompanyName VARCHAR(200) NULL,
    GSTIN       VARCHAR(15) NULL,
    KYCStatus   VARCHAR(20) DEFAULT 'Pending',
    IsDeleted   BIT DEFAULT 0
);
GO

-- 4. Agents (1:1)
CREATE TABLE dbo.mtbl_Agent (
    AgentId           INT PRIMARY KEY REFERENCES dbo.mtbl_User(UserId),
    EmployeeCode      VARCHAR(30) NOT NULL UNIQUE,
    Branch            VARCHAR(100) NULL,
    CommissionPercent DECIMAL(5,2) DEFAULT 50.00,
    IsDeleted         BIT DEFAULT 0
);
GO

-- 5. Properties Master
CREATE TABLE dbo.mtbl_Property (
    PropertyId      INT IDENTITY(1,1) PRIMARY KEY,
    VendorId        INT NOT NULL REFERENCES dbo.mtbl_User(UserId),
    Title           VARCHAR(200) NOT NULL,
    Slug            VARCHAR(250) NOT NULL UNIQUE,
    Description     VARCHAR(MAX) NULL,
    PropertyType    VARCHAR(50) NOT NULL,
    Category        VARCHAR(10) NOT NULL CHECK (Category IN ('Sale','Rent')),
    Price           DECIMAL(18,2) NOT NULL,
    Area            DECIMAL(10,2) NOT NULL,
    City            VARCHAR(100) NOT NULL,
    Status          VARCHAR(20) DEFAULT 'Draft',
    IsFeatured      BIT DEFAULT 0,
    FinalDealAmount DECIMAL(18,2) NULL,
    IsDeleted       BIT DEFAULT 0,
    CreatedAt       DATETIME DEFAULT GETDATE(),
    CreatedBy       INT NULL,
    UpdatedAt       DATETIME NULL,
    UpdatedBy       INT NULL
);
GO

-- 6. Property Media (Child)
CREATE TABLE dbo.tbl_PropertyMedia (
    MediaId     INT IDENTITY(1,1) PRIMARY KEY,
    PropertyId  INT NOT NULL REFERENCES dbo.mtbl_Property(PropertyId) ON DELETE CASCADE,
    FileName    VARCHAR(260) NOT NULL,
    FilePath    VARCHAR(500) NOT NULL,
    MediaType   VARCHAR(20) NOT NULL,
    IsPrimary   BIT DEFAULT 0,
    SortOrder   INT DEFAULT 0,
    IsDeleted   BIT DEFAULT 0,
    UploadedAt  DATETIME DEFAULT GETDATE()
);
GO

-- 7. Visits
CREATE TABLE dbo.tbl_Visit (
    VisitId          INT IDENTITY(1,1) PRIMARY KEY,
    PropertyId       INT NOT NULL REFERENCES dbo.mtbl_Property(PropertyId),
    BuyerId          INT NULL REFERENCES dbo.mtbl_User(UserId),
    BuyerName        VARCHAR(100) NULL,
    BuyerPhone       VARCHAR(20) NULL,
    AgentId          INT NULL REFERENCES dbo.mtbl_User(UserId),
    ScheduledDate    DATETIME NULL,
    Status           VARCHAR(20) DEFAULT 'Requested',
    Feedback         VARCHAR(MAX) NULL,
    Rating           TINYINT NULL,
    IsDeleted        BIT DEFAULT 0,
    CreatedAt        DATETIME DEFAULT GETDATE()
);
GO

-- 8. Commissions
CREATE TABLE dbo.tbl_Commission (
    CommissionId     INT IDENTITY(1,1) PRIMARY KEY,
    PropertyId       INT NOT NULL REFERENCES dbo.mtbl_Property(PropertyId),
    VisitId          INT NULL REFERENCES dbo.tbl_Visit(VisitId),
    AgentId          INT NULL,
    TotalDealAmount  DECIMAL(18,2) NOT NULL,
    CompanyAmount    DECIMAL(18,2) NOT NULL,
    AgentAmount      DECIMAL(18,2) NOT NULL,
    VendorPayout     DECIMAL(18,2) NOT NULL,
    Status           VARCHAR(20) DEFAULT 'Calculated',
    PaidAt           DATETIME NULL,
    IsDeleted        BIT DEFAULT 0,
    CreatedAt        DATETIME DEFAULT GETDATE(),
    CreatedBy        INT NULL
);
GO

-- 9. Subscriptions
CREATE TABLE dbo.tbl_Subscription (
    SubscriptionId INT IDENTITY(1,1) PRIMARY KEY,
    UserId         INT NOT NULL REFERENCES dbo.mtbl_User(UserId),
    Plans           VARCHAR(20) NOT NULL,
    Amount         DECIMAL(10,2) NOT NULL,
    ActivatedAt    DATETIME NOT NULL,
    ExpiresAt      DATETIME NOT NULL,
    ActivatedBy    INT NOT NULL,
    IsDeleted      BIT DEFAULT 0
);
GO

-- Indexes
CREATE INDEX IX_Property_Status_City ON dbo.mtbl_Property(Status, City) WHERE IsDeleted = 0;
CREATE INDEX IX_Visit_Agent_Status ON dbo.tbl_Visit(AgentId, Status) WHERE IsDeleted = 0;
CREATE INDEX IX_User_Role ON dbo.mtbl_User(Role) WHERE IsDeleted = 0;

-- Seed Admin
INSERT INTO dbo.mtbl_User (Email, PasswordHash, FullName, Phone, Role, IsActive, IsPremium)
VALUES ('admin@estatexpert.com', '$argon2id$v=19$m=19456,t=2,p=1$...', 'Administrator', '9800000000', 'Admin', 1, 1);