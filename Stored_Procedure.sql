USE EstateXpert;
GO
-- ==============================================================
-- 1. sp_UserMaster
-- ==============================================================
CREATE PROCEDURE dbo.sp_UserMaster
    @Flag          VARCHAR(20),
    @UserId        INT = NULL,
    @Email         VARCHAR(100) = NULL,
    @PasswordHash  VARCHAR(255) = NULL,
    @FullName      VARCHAR(100) = NULL,
    @Phone         BIGINT = NULL,
    @Role          VARCHAR(20) = NULL,
    @IsActive      BIT = NULL,
    @IsPremium     BIT = NULL,
    @ActionBy      INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @NewId INT, @DeletedJson VARCHAR(MAX)

    BEGIN TRY
        IF @Flag = 'GETALL'
            SELECT UserId, Email, FullName, Phone, Role, IsActive, IsPremium, CreatedAt
            FROM dbo.mtbl_User WHERE IsDeleted = 0 ORDER BY UserId DESC

        ELSE IF @Flag = 'GETBYID'
        BEGIN
            IF @UserId IS NULL THROW 50001, 'UserId required', 1
            SELECT * FROM dbo.mtbl_User WHERE UserId = @UserId AND IsDeleted = 0
        END

        ELSE IF @Flag = 'INSERT'
        BEGIN
            IF @Email IS NULL OR @FullName IS NULL OR @Role IS NULL
                THROW 50001, 'Email, FullName and Role required', 1

            INSERT INTO dbo.mtbl_User (Email, PasswordHash, FullName, Phone, Role, IsActive, IsPremium, CreatedBy)
            VALUES (@Email, ISNULL(@PasswordHash,''), @FullName, @Phone, @Role, 1, ISNULL(@IsPremium,0), @ActionBy)

            SET @NewId = SCOPE_IDENTITY()
            SELECT @NewId AS NewUserId
        END

        ELSE IF @Flag = 'UPDATE'
        BEGIN
            IF @UserId IS NULL THROW 50001, 'UserId required', 1
            UPDATE dbo.mtbl_User SET
                Email      = ISNULL(@Email, Email),
                FullName   = ISNULL(@FullName, FullName),
                Phone      = ISNULL(@Phone, Phone),
                Role       = ISNULL(@Role, Role),
                IsActive   = ISNULL(@IsActive, IsActive),
                IsPremium  = ISNULL(@IsPremium, IsPremium),
                UpdatedAt  = GETDATE(),
                UpdatedBy  = @ActionBy
            WHERE UserId = @UserId AND IsDeleted = 0
        END

        ELSE IF @Flag = 'DELETE'
        BEGIN
            IF @UserId IS NULL THROW 50001, 'UserId required', 1
            IF NOT EXISTS (SELECT 1 FROM dbo.mtbl_User WHERE UserId = @UserId AND IsDeleted = 0)
                THROW 50001, 'Invalid UserId', 1

            BEGIN TRAN
                SELECT @DeletedJson = (SELECT * FROM dbo.mtbl_User WHERE UserId = @UserId FOR JSON AUTO)
                INSERT INTO dbo.tbl_CommonDeletedRecords (TableName, RecordId, JsonData, DeletedBy)
                VALUES ('mtbl_User', @UserId, @DeletedJson, @ActionBy)

                UPDATE dbo.mtbl_User SET IsDeleted = 1, UpdatedAt = GETDATE(), UpdatedBy = @ActionBy
                WHERE UserId = @UserId
            COMMIT TRAN
        END
        ELSE THROW 50001, 'Invalid Flag', 1
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END
GO

-- ==============================================================
-- 2. sp_PropertyMaster
-- ==============================================================
CREATE OR ALTER PROCEDURE dbo.sp_PropertyMaster
    @Flag         VARCHAR(20),
    @PropertyId   INT = NULL,
    @VendorId     INT = NULL,
    @Title        VARCHAR(200) = NULL,
    @Slug         VARCHAR(250) = NULL,
    @Description  VARCHAR(MAX) = NULL,
    @PropertyType VARCHAR(50) = NULL,
    @Category     VARCHAR(10) = NULL,
    @Price        DECIMAL(18,2) = NULL,
    @Area         DECIMAL(10,2) = NULL,
    @City         VARCHAR(100) = NULL,
    @Status       VARCHAR(20) = NULL,
    @IsFeatured   BIT = NULL,
    @ActionBy     INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @NewId INT, @DeletedJson VARCHAR(MAX)

    BEGIN TRY
        IF @Flag = 'GETALL'
            SELECT p.*, u.FullName AS VendorName
            FROM dbo.mtbl_Property p
            JOIN dbo.mtbl_User u ON p.VendorId = u.UserId
            WHERE p.IsDeleted = 0
            ORDER BY p.PropertyId DESC

        ELSE IF @Flag = 'GETBYID'
        BEGIN
            IF @PropertyId IS NULL THROW 50001, 'PropertyId required', 1
            SELECT p.*, u.FullName AS VendorName FROM dbo.mtbl_Property p
            JOIN dbo.mtbl_User u ON p.VendorId = u.UserId
            WHERE p.PropertyId = @PropertyId AND p.IsDeleted = 0
        END

        ELSE IF @Flag = 'INSERT'
        BEGIN
            IF @VendorId IS NULL OR @Title IS NULL OR @Price IS NULL
                THROW 50001, 'VendorId, Title and Price required', 1

            INSERT INTO dbo.mtbl_Property (VendorId, Title, Slug, Description, PropertyType, Category, Price, Area, City, Status, IsFeatured, CreatedBy)
            VALUES (@VendorId, @Title, 
                    LOWER(REPLACE(@Title,' ','-')) + '-' + CAST(NEXT VALUE FOR seq_PropertyId AS VARCHAR(20)),
                    @Description, @PropertyType, @Category, @Price, @Area, @City, 'Pending', ISNULL(@IsFeatured,0), @ActionBy)

            SET @NewId = SCOPE_IDENTITY()
            SELECT @NewId AS NewPropertyId
        END

        ELSE IF @Flag = 'UPDATE'
        BEGIN
            IF @PropertyId IS NULL THROW 50001, 'PropertyId required', 1
            UPDATE dbo.mtbl_Property SET
                Title = ISNULL(@Title, Title),
                Description = ISNULL(@Description, Description),
                Price = ISNULL(@Price, Price),
                Area = ISNULL(@Area, Area),
                City = ISNULL(@City, City),
                Status = ISNULL(@Status, Status),
                IsFeatured = ISNULL(@IsFeatured, IsFeatured),
                UpdatedAt = GETDATE(),
                UpdatedBy = @ActionBy
            WHERE PropertyId = @PropertyId AND IsDeleted = 0
        END

        ELSE IF @Flag = 'DELETE'
        BEGIN
            IF @PropertyId IS NULL THROW 50001, 'PropertyId required', 1
            BEGIN TRAN
                SELECT @DeletedJson = (SELECT p.* FROM dbo.mtbl_Property p WHERE PropertyId = @PropertyId FOR JSON AUTO)
                INSERT INTO dbo.tbl_CommonDeletedRecords (TableName, RecordId, JsonData, DeletedBy)
                VALUES ('mtbl_Property', @PropertyId, @DeletedJson, @ActionBy)

                UPDATE dbo.mtbl_Property SET IsDeleted = 1, UpdatedAt = GETDATE(), UpdatedBy = @ActionBy
                WHERE PropertyId = @PropertyId
            COMMIT TRAN
        END
        ELSE THROW 50001, 'Invalid Flag', 1
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END
GO

-- ==============================================================
-- 3. sp_VisitMaster
-- ==============================================================
CREATE PROCEDURE dbo.sp_VisitMaster
    @Flag            VARCHAR(20),
    @VisitId         INT = NULL,
    @PropertyId      INT = NULL,
    @BuyerId         INT = NULL,
    @BuyerName       VARCHAR(100) = NULL,
    @BuyerPhone      VARCHAR(20) = NULL,
    @AgentId         INT = NULL,
    @ScheduledDate   DATETIME = NULL,
    @Status          VARCHAR(20) = NULL,
    @Feedback        VARCHAR(MAX) = NULL,
    @Rating          TINYINT = NULL,
    @ActionBy        INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @NewId INT, @DeletedJson VARCHAR(MAX)

    BEGIN TRY
        IF @Flag = 'GETALL'
            SELECT v.*, p.Title, u.FullName AS BuyerName, a.FullName AS AgentName
            FROM dbo.tbl_Visit v
            LEFT JOIN dbo.mtbl_Property p ON v.PropertyId = p.PropertyId
            LEFT JOIN dbo.mtbl_User u ON v.BuyerId = u.UserId
            LEFT JOIN dbo.mtbl_User a ON v.AgentId = a.UserId
            WHERE v.IsDeleted = 0
            ORDER BY v.VisitId DESC

        ELSE IF @Flag = 'INSERT'
        BEGIN
            INSERT INTO dbo.tbl_Visit (PropertyId, BuyerId, BuyerName, BuyerPhone, AgentId, ScheduledDate, Status, CreatedAt)
            VALUES (@PropertyId, @BuyerId, @BuyerName, @BuyerPhone, @AgentId, @ScheduledDate, ISNULL(@Status,'Requested'), GETDATE())
            SET @NewId = SCOPE_IDENTITY()
            SELECT @NewId AS NewVisitId
        END

        ELSE IF @Flag = 'UPDATE'
        BEGIN
            UPDATE dbo.tbl_Visit SET
                AgentId = ISNULL(@AgentId, AgentId),
                ScheduledDate = ISNULL(@ScheduledDate, ScheduledDate),
                Status = ISNULL(@Status, Status),
                Feedback = ISNULL(@Feedback, Feedback),
                Rating = @Rating
            WHERE VisitId = @VisitId AND IsDeleted = 0
        END

        ELSE IF @Flag = 'DELETE'
        BEGIN
            BEGIN TRAN
                SELECT @DeletedJson = (SELECT * FROM dbo.tbl_Visit WHERE VisitId = @VisitId FOR JSON AUTO)
                INSERT INTO dbo.tbl_CommonDeletedRecords (TableName, RecordId, JsonData, DeletedBy)
                VALUES ('tbl_Visit', @VisitId, @DeletedJson, @ActionBy)
                UPDATE dbo.tbl_Visit SET IsDeleted = 1 WHERE VisitId = @VisitId
            COMMIT
        END
    END TRY
    BEGIN CATCH IF XACT_STATE() <> 0 ROLLBACK; THROW; END CATCH
END
GO

-- ==============================================================
-- 4. sp_CommissionMaster
-- ==============================================================
CREATE PROCEDURE dbo.sp_CommissionMaster
    @Flag             VARCHAR(20),
    @CommissionId     INT = NULL,
    @PropertyId       INT = NULL,
    @VisitId          INT = NULL,
    @AgentId          INT = NULL,
    @TotalDealAmount  DECIMAL(18,2) = NULL,
    @CompanyPct       DECIMAL(5,2) = 2.00,
    @AgentPct         DECIMAL(5,2) = 50.00,
    @Status           VARCHAR(20) = NULL,
    @ActionBy         INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @NewId INT, @CompanyAmt DECIMAL(18,2), @AgentAmt DECIMAL(18,2), @VendorAmt DECIMAL(18,2)

    BEGIN TRY
        IF @Flag = 'CALCULATE'  -- Special flag for auto calculation
        BEGIN
            IF @PropertyId IS NULL OR @TotalDealAmount IS NULL THROW 50001, 'PropertyId & TotalDealAmount required', 1

            SET @CompanyAmt = @TotalDealAmount * @CompanyPct / 100
            SET @AgentAmt   = @CompanyAmt * @AgentPct / 100
            SET @VendorAmt  = @TotalDealAmount - @CompanyAmt

            INSERT INTO dbo.tbl_Commission (PropertyId, VisitId, AgentId, TotalDealAmount, CompanyAmount, AgentAmount, VendorPayout, Status, CreatedBy)
            VALUES (@PropertyId, @VisitId, @AgentId, @TotalDealAmount, @CompanyAmt, @AgentAmt, @VendorAmt, 'Calculated', @ActionBy)

            SET @NewId = SCOPE_IDENTITY()
            SELECT @NewId AS NewCommissionId
        END

        ELSE IF @Flag = 'GETALL'
            SELECT c.*, p.Title AS PropertyTitle, u.FullName AS AgentName
            FROM dbo.tbl_Commission c
            LEFT JOIN dbo.mtbl_Property p ON c.PropertyId = p.PropertyId
            LEFT JOIN dbo.mtbl_User u ON c.AgentId = u.UserId
            WHERE c.IsDeleted = 0
            ORDER BY c.CreatedAt DESC

        ELSE IF @Flag = 'GETBYID'
        BEGIN
            IF @CommissionId IS NULL THROW 50001, 'CommissionId required', 1
            SELECT c.*, p.Title AS PropertyTitle, u.FullName AS AgentName
            FROM dbo.tbl_Commission c
            LEFT JOIN dbo.mtbl_Property p ON c.PropertyId = p.PropertyId
            LEFT JOIN dbo.mtbl_User u ON c.AgentId = u.UserId
            WHERE c.CommissionId = @CommissionId AND c.IsDeleted = 0
        END

        ELSE IF @Flag = 'INSERT'
        BEGIN
            IF @PropertyId IS NULL OR @TotalDealAmount IS NULL THROW 50001, 'PropertyId & TotalDealAmount required', 1

            SET @CompanyAmt = @TotalDealAmount * @CompanyPct / 100
            SET @AgentAmt   = @CompanyAmt * @AgentPct / 100
            SET @VendorAmt  = @TotalDealAmount - @CompanyAmt

            INSERT INTO dbo.tbl_Commission (PropertyId, VisitId, AgentId, TotalDealAmount, CompanyAmount, AgentAmount, VendorPayout, Status, CreatedBy)
            VALUES (@PropertyId, @VisitId, @AgentId, @TotalDealAmount, @CompanyAmt, @AgentAmt, @VendorAmt, ISNULL(@Status, 'Calculated'), @ActionBy)

            SET @NewId = SCOPE_IDENTITY()
            SELECT @NewId AS NewCommissionId
        END

        ELSE IF @Flag = 'UPDATE'
        BEGIN
            IF @CommissionId IS NULL THROW 50001, 'CommissionId required', 1
            UPDATE dbo.tbl_Commission SET
                Status = ISNULL(@Status, Status),
                PaidAt = CASE WHEN @Status = 'Paid' THEN GETDATE() ELSE PaidAt END
            WHERE CommissionId = @CommissionId AND IsDeleted = 0
        END

        ELSE IF @Flag = 'DELETE'
        BEGIN
            IF @CommissionId IS NULL THROW 50001, 'CommissionId required', 1
            DECLARE @DeletedJson VARCHAR(MAX)
            BEGIN TRAN
                SELECT @DeletedJson = (SELECT * FROM dbo.tbl_Commission WHERE CommissionId = @CommissionId FOR JSON AUTO)
                INSERT INTO dbo.tbl_CommonDeletedRecords (TableName, RecordId, JsonData, DeletedBy)
                VALUES ('tbl_Commission', @CommissionId, @DeletedJson, @ActionBy)

                UPDATE dbo.tbl_Commission SET IsDeleted = 1
                WHERE CommissionId = @CommissionId
            COMMIT TRAN
        END
        ELSE THROW 50001, 'Invalid Flag', 1
    END TRY
    BEGIN CATCH IF XACT_STATE() <> 0 ROLLBACK; THROW; END CATCH
END
GO

USE EstateXpert;
GO

-- ==============================================================
-- 5. sp_VendorMaster
-- ==============================================================
CREATE PROCEDURE dbo.sp_VendorMaster
    @Flag         VARCHAR(20),
    @VendorId     INT = NULL,
    @CompanyName  VARCHAR(200) = NULL,
    @GSTIN        VARCHAR(15) = NULL,
    @KYCStatus    VARCHAR(20) = NULL,
    @ActionBy     INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @DeletedJson VARCHAR(MAX)

    BEGIN TRY
        IF @Flag = 'GETALL'
            SELECT v.*, u.Email, u.FullName, u.Phone 
            FROM dbo.mtbl_Vendor v
            JOIN dbo.mtbl_User u ON v.VendorId = u.UserId
            WHERE v.IsDeleted = 0

        ELSE IF @Flag = 'GETBYID'
        BEGIN
            IF @VendorId IS NULL THROW 50001, 'VendorId required', 1
            SELECT v.*, u.Email, u.FullName, u.Phone 
            FROM dbo.mtbl_Vendor v
            JOIN dbo.mtbl_User u ON v.VendorId = u.UserId
            WHERE v.VendorId = @VendorId AND v.IsDeleted = 0
        END

        ELSE IF @Flag = 'INSERT'
        BEGIN
            IF @VendorId IS NULL THROW 50001, 'VendorId (UserId) required', 1
            INSERT INTO dbo.mtbl_Vendor (VendorId, CompanyName, GSTIN, KYCStatus)
            VALUES (@VendorId, @CompanyName, @GSTIN, ISNULL(@KYCStatus,'Pending'))
        END

        ELSE IF @Flag = 'UPDATE'
        BEGIN
            IF @VendorId IS NULL THROW 50001, 'VendorId required', 1
            UPDATE dbo.mtbl_Vendor SET
                CompanyName = ISNULL(@CompanyName, CompanyName),
                GSTIN       = ISNULL(@GSTIN, GSTIN),
                KYCStatus   = ISNULL(@KYCStatus, KYCStatus)
            WHERE VendorId = @VendorId AND IsDeleted = 0
        END

        ELSE IF @Flag = 'DELETE'
        BEGIN
            IF @VendorId IS NULL THROW 50001, 'VendorId required', 1
            BEGIN TRAN
                SELECT @DeletedJson = (SELECT * FROM dbo.mtbl_Vendor WHERE VendorId = @VendorId FOR JSON AUTO)
                INSERT INTO dbo.tbl_CommonDeletedRecords (TableName, RecordId, JsonData, DeletedBy)
                VALUES ('mtbl_Vendor', @VendorId, @DeletedJson, @ActionBy)

                UPDATE dbo.mtbl_Vendor SET IsDeleted = 1 WHERE VendorId = @VendorId
            COMMIT TRAN
        END
        ELSE THROW 50001, 'Invalid Flag', 1
    END TRY
    BEGIN CATCH IF XACT_STATE() <> 0 ROLLBACK; THROW; END CATCH
END
GO


-- ==============================================================
-- 6. sp_AgentMaster
-- ==============================================================
CREATE PROCEDURE dbo.sp_AgentMaster
    @Flag             VARCHAR(20),
    @AgentId          INT = NULL,
    @EmployeeCode     VARCHAR(30) = NULL,
    @Branch           VARCHAR(100) = NULL,
    @CommissionPercent DECIMAL(5,2) = NULL,
    @ActionBy         INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @DeletedJson VARCHAR(MAX)

    BEGIN TRY
        IF @Flag = 'GETALL'
            SELECT a.*, u.Email, u.FullName, u.Phone 
            FROM dbo.mtbl_Agent a
            JOIN dbo.mtbl_User u ON a.AgentId = u.UserId
            WHERE a.IsDeleted = 0

        ELSE IF @Flag = 'INSERT'
        BEGIN
            IF @AgentId IS NULL OR @EmployeeCode IS NULL THROW 50001, 'AgentId & EmployeeCode required', 1
            INSERT INTO dbo.mtbl_Agent (AgentId, EmployeeCode, Branch, CommissionPercent)
            VALUES (@AgentId, @EmployeeCode, @Branch, ISNULL(@CommissionPercent,50.00))
        END

        ELSE IF @Flag = 'UPDATE'
        BEGIN
            IF @AgentId IS NULL THROW 50001, 'AgentId required', 1
            UPDATE dbo.mtbl_Agent SET
                EmployeeCode      = ISNULL(@EmployeeCode, EmployeeCode),
                Branch            = ISNULL(@Branch, Branch),
                CommissionPercent = ISNULL(@CommissionPercent, CommissionPercent)
            WHERE AgentId = @AgentId AND IsDeleted = 0
        END

        ELSE IF @Flag = 'DELETE'
        BEGIN
            IF @AgentId IS NULL THROW 50001, 'AgentId required', 1
            BEGIN TRAN
                SELECT @DeletedJson = (SELECT * FROM dbo.mtbl_Agent WHERE AgentId = @AgentId FOR JSON AUTO)
                INSERT INTO dbo.tbl_CommonDeletedRecords (TableName, RecordId, JsonData, DeletedBy)
                VALUES ('mtbl_Agent', @AgentId, @DeletedJson, @ActionBy)
                UPDATE dbo.mtbl_Agent SET IsDeleted = 1 WHERE AgentId = @AgentId
            COMMIT TRAN
        END
        ELSE THROW 50001, 'Invalid Flag', 1
    END TRY
    BEGIN CATCH IF XACT_STATE() <> 0 ROLLBACK; THROW; END CATCH
END
GO


-- ==============================================================
-- 7. sp_SubscriptionMaster
-- ==============================================================
CREATE PROCEDURE dbo.sp_SubscriptionMaster
    @Flag           VARCHAR(20),
    @SubscriptionId INT = NULL,
    @UserId         INT = NULL,
    @Plans           VARCHAR(20) = NULL,        
    @Amount         DECIMAL(10,2) = NULL,
    @ActivatedAt    DATETIME = NULL,
    @ExpiresAt      DATETIME = NULL,
    @ActionBy       INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @NewId INT, @DeletedJson VARCHAR(MAX)

    BEGIN TRY
        IF @Flag = 'GETALL'
        BEGIN
            SELECT s.*, u.FullName, u.Email 
            FROM dbo.tbl_Subscription s
            JOIN dbo.mtbl_User u ON s.UserId = u.UserId
            WHERE s.IsDeleted = 0
            ORDER BY s.SubscriptionId DESC
        END

        ELSE IF @Flag = 'INSERT'
        BEGIN
            IF @UserId IS NULL OR @Plans IS NULL 
                THROW 50001, 'UserId and Plan are required', 1

            IF @Plans NOT IN ('Monthly','Yearly')
                THROW 50001, 'Plan must be Monthly or Yearly', 1

            DECLARE @Months INT = CASE WHEN @Plans = 'Monthly' THEN 1 ELSE 12 END
            DECLARE @Expiry DATETIME = DATEADD(MONTH, @Months, GETDATE())

            BEGIN TRAN
                INSERT INTO dbo.tbl_Subscription (UserId, Plans, Amount, ActivatedAt, ExpiresAt, ActivatedBy)
                VALUES (@UserId, @Plans, @Amount, ISNULL(@ActivatedAt, GETDATE()), @Expiry, @ActionBy)

                UPDATE dbo.mtbl_User 
                SET IsPremium = 1, 
                    PremiumExpires = @Expiry
                WHERE UserId = @UserId AND IsDeleted = 0

                SET @NewId = SCOPE_IDENTITY()
                SELECT @NewId AS NewSubscriptionId
            COMMIT TRAN
        END

        ELSE IF @Flag = 'GETBYID'
        BEGIN
            IF @SubscriptionId IS NULL 
                THROW 50001, 'SubscriptionId required', 1
            SELECT s.*, u.FullName, u.Email 
            FROM dbo.tbl_Subscription s
            JOIN dbo.mtbl_User u ON s.UserId = u.UserId
            WHERE s.SubscriptionId = @SubscriptionId AND s.IsDeleted = 0
        END

        ELSE IF @Flag = 'UPDATE'
        BEGIN
            IF @SubscriptionId IS NULL 
                THROW 50001, 'SubscriptionId required', 1
            UPDATE dbo.tbl_Subscription SET
                Plans = ISNULL(@Plans, Plans),
                Amount = ISNULL(@Amount, Amount),
                ActivatedAt = ISNULL(@ActivatedAt, ActivatedAt),
                ExpiresAt = ISNULL(@ExpiresAt, ExpiresAt)
            WHERE SubscriptionId = @SubscriptionId AND IsDeleted = 0
        END

        ELSE IF @Flag = 'DELETE'
        BEGIN
            IF @SubscriptionId IS NULL 
                THROW 50001, 'SubscriptionId required', 1

            BEGIN TRAN
                SELECT @DeletedJson = (SELECT * FROM dbo.tbl_Subscription WHERE SubscriptionId = @SubscriptionId FOR JSON AUTO)

                INSERT INTO dbo.tbl_CommonDeletedRecords (TableName, RecordId, JsonData, DeletedBy)
                VALUES ('tbl_Subscription', @SubscriptionId, @DeletedJson, @ActionBy)

                UPDATE dbo.tbl_Subscription 
                SET IsDeleted = 1 
                WHERE SubscriptionId = @SubscriptionId

                -- Turn off premium status
                UPDATE dbo.mtbl_User 
                SET IsPremium = 0, PremiumExpires = NULL
                WHERE UserId = (SELECT UserId FROM dbo.tbl_Subscription WHERE SubscriptionId = @SubscriptionId)
            COMMIT TRAN
        END

        ELSE 
            THROW 50001, 'Invalid Flag. Use GETALL|GETBYID|INSERT|UPDATE|DELETE', 1

    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO


-- ==============================================================
-- 8. sp_MediaMaster
-- ==============================================================
CREATE PROCEDURE dbo.sp_MediaMaster
    @Flag        VARCHAR(20),
    @MediaId     INT = NULL,
    @PropertyId  INT = NULL,
    @FileName    VARCHAR(260) = NULL,
    @FilePath    VARCHAR(500) = NULL,
    @MediaType   VARCHAR(20) = NULL,
    @IsPrimary   BIT = NULL,
    @ActionBy    INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @NewId INT, @DeletedJson VARCHAR(MAX)

    BEGIN TRY
        IF @Flag = 'INSERT'
        BEGIN
            INSERT INTO dbo.tbl_PropertyMedia (PropertyId, FileName, FilePath, MediaType, IsPrimary, SortOrder)
            VALUES (@PropertyId, @FileName, @FilePath, @MediaType, ISNULL(@IsPrimary,0),
                    (SELECT ISNULL(MAX(SortOrder),0)+1 FROM dbo.tbl_PropertyMedia WHERE PropertyId = @PropertyId))
            SET @NewId = SCOPE_IDENTITY()
            SELECT @NewId AS NewMediaId
        END

        ELSE IF @Flag = 'DELETE'
        BEGIN
            IF @MediaId IS NULL THROW 50001, 'MediaId required', 1
            BEGIN TRAN
                SELECT @DeletedJson = (SELECT * FROM dbo.tbl_PropertyMedia WHERE MediaId = @MediaId FOR JSON AUTO)
                INSERT INTO dbo.tbl_CommonDeletedRecords (TableName, RecordId, JsonData, DeletedBy)
                VALUES ('tbl_PropertyMedia', @MediaId, @DeletedJson, @ActionBy)
                UPDATE dbo.tbl_PropertyMedia SET IsDeleted = 1 WHERE MediaId = @MediaId
            COMMIT TRAN
        END
    END TRY
    BEGIN CATCH IF XACT_STATE() <> 0 ROLLBACK; THROW; END CATCH
END
GO


-- ==============================================================
-- 9. sp_Login (Special Authentication SP)
-- ==============================================================

CREATE PROCEDURE dbo.sp_Login
    @Email        VARCHAR(100),
    @PasswordHash VARCHAR(255),
    @IpAddress    VARCHAR(45) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE 
        @UserId          INT,
        @Role            VARCHAR(20),
        @IsActive        BIT,
        @IsPremium       BIT,
        @FailedCount     TINYINT,
        @LockedUntil     DATETIME

    -- Find user
    SELECT 
        @UserId      = UserId,
        @Role        = Role,
        @IsActive    = IsActive,
        @IsPremium   = IsPremium,
        @FailedCount = FailedLoginCount,
        @LockedUntil = LockedUntil
    FROM dbo.mtbl_User
    WHERE Email = @Email 
      AND PasswordHash = @PasswordHash 
      AND IsDeleted = 0

    -- Wrong credentials → increase failed count
    IF @UserId IS NULL
    BEGIN
        UPDATE dbo.mtbl_User
        SET FailedLoginCount = FailedLoginCount + 1,
            LockedUntil = CASE 
                            WHEN FailedLoginCount + 1 >= 5 
                            THEN DATEADD(MINUTE, 15, GETDATE()) 
                            ELSE LockedUntil 
                          END
        WHERE Email = @Email

        RAISERROR('Invalid email or password', 16, 1)
        RETURN
    END

    -- Account inactive or locked
    IF @IsActive = 0 OR (@LockedUntil IS NOT NULL AND @LockedUntil > GETDATE())
    BEGIN
        RAISERROR('Account is locked or inactive', 16, 1)
        RETURN
    END

    -- Success: Reset failed login count and return user data
    UPDATE dbo.mtbl_User
    SET FailedLoginCount = 0,
        LockedUntil = NULL
    WHERE UserId = @UserId

    SELECT 
        @UserId AS UserId,
        @Role AS Role,
        @IsActive AS IsActive,
        @IsPremium AS IsPremium
END

   
GO

PRINT 'All 9 Stored Procedures created successfully!'