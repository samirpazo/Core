USE SUNEXPERT_DEMO
GO

IF OBJECT_ID('dbo.HmnPublicRecruitmentContactEvent', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.HmnPublicRecruitmentContactEvent (
        EventID           INT IDENTITY(1,1) PRIMARY KEY,
        PmaID             INT           NOT NULL,
        MrcID             INT           NOT NULL,
        Channel           TINYINT       NOT NULL,
        Provider          VARCHAR(30)   NULL,
        TemplateName      VARCHAR(100)  NULL,
        MessageProviderID VARCHAR(200)  NULL,
        SendStatus        TINYINT       NOT NULL,
        ErrorCode         VARCHAR(50)   NULL,
        ErrorMessage      NVARCHAR(500) NULL,
        UnitCost          DECIMAL(10,4) NOT NULL CONSTRAINT DF_HPRCE_UnitCost DEFAULT(0),
        Currency          CHAR(3)       NULL,
        SentAt            DATETIME      NOT NULL CONSTRAINT DF_HPRCE_SentAt DEFAULT(GETDATE()),
        SecStatus         TINYINT       NOT NULL CONSTRAINT DF_HPRCE_SecStatus DEFAULT(1),
        UsrCreateID       INT           NOT NULL,
        SecCreate         DATETIME      NOT NULL CONSTRAINT DF_HPRCE_SecCreate DEFAULT(GETDATE()),
        UsrUpdateID       INT           NULL,
        SecUpdate         DATETIME      NULL
    );

    CREATE INDEX IX_HPRCE_MrcID    ON dbo.HmnPublicRecruitmentContactEvent(MrcID);
    CREATE INDEX IX_HPRCE_PmaID    ON dbo.HmnPublicRecruitmentContactEvent(PmaID);
    CREATE INDEX IX_HPRCE_SendDate ON dbo.HmnPublicRecruitmentContactEvent(SentAt);
END
GO

CREATE OR ALTER PROCEDURE dbo.HmnPublicRecruitmentContactEvent_I
    @PmaID             INT,
    @MrcID             INT,
    @Channel           TINYINT,
    @Provider          VARCHAR(30) = NULL,
    @TemplateName      VARCHAR(100) = NULL,
    @MessageProviderID VARCHAR(200) = NULL,
    @SendStatus        TINYINT,
    @ErrorCode         VARCHAR(50) = NULL,
    @ErrorMessage      NVARCHAR(500) = NULL,
    @UnitCost          DECIMAL(10,4) = 0,
    @Currency          CHAR(3) = 'USD',
    @SentAt            DATETIME = NULL,
    @SecStatus         TINYINT = 1,
    @UsrCreateID       INT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.HmnPublicRecruitmentContactEvent
    (
        PmaID, MrcID, Channel, Provider, TemplateName, MessageProviderID,
        SendStatus, ErrorCode, ErrorMessage, UnitCost, Currency, SentAt,
        SecStatus, UsrCreateID
    )
    VALUES
    (
        @PmaID, @MrcID, @Channel, @Provider, @TemplateName, @MessageProviderID,
        @SendStatus, @ErrorCode, @ErrorMessage, @UnitCost, @Currency, ISNULL(@SentAt, GETDATE()),
        @SecStatus, @UsrCreateID
    );

    IF @SendStatus = 1
    BEGIN
        UPDATE dbo.HmnPublicRecruitment
        SET SendContactQuantity = ISNULL(SendContactQuantity, 0) + 1,
            UsrUpdateID = @UsrCreateID,
            SecUpdate = GETDATE()
        WHERE PmaID = @PmaID;
    END

    SELECT SCOPE_IDENTITY() AS EventID;
END
GO

CREATE OR ALTER PROCEDURE dbo.HmnPublicRecruitmentContactEvent_U
    @EventID           INT,
    @PmaID             INT,
    @MrcID             INT,
    @Channel           TINYINT,
    @Provider          VARCHAR(30) = NULL,
    @TemplateName      VARCHAR(100) = NULL,
    @MessageProviderID VARCHAR(200) = NULL,
    @SendStatus        TINYINT,
    @ErrorCode         VARCHAR(50) = NULL,
    @ErrorMessage      NVARCHAR(500) = NULL,
    @UnitCost          DECIMAL(10,4) = 0,
    @Currency          CHAR(3) = 'USD',
    @SentAt            DATETIME,
    @SecStatus         TINYINT,
    @UsrUpdateID       INT,
    @SecUpdate         DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.HmnPublicRecruitmentContactEvent
    SET PmaID             = @PmaID,
        MrcID             = @MrcID,
        Channel           = @Channel,
        Provider          = @Provider,
        TemplateName      = @TemplateName,
        MessageProviderID = @MessageProviderID,
        SendStatus        = @SendStatus,
        ErrorCode         = @ErrorCode,
        ErrorMessage      = @ErrorMessage,
        UnitCost          = @UnitCost,
        Currency          = @Currency,
        SentAt            = @SentAt,
        SecStatus         = @SecStatus,
        UsrUpdateID       = @UsrUpdateID,
        SecUpdate         = @SecUpdate
    WHERE EventID = @EventID;

    SELECT @EventID AS EventID;
END
GO

CREATE OR ALTER PROCEDURE dbo.HmnPublicRecruitmentContactEvent_P
    @Length  INT = 10,
    @Start   INT = 0,
    @Column  VARCHAR(32) = '',
    @Dir     VARCHAR(4) = 'desc',
    @Search  VARCHAR(200) = '',
    @MrcID   INT = NULL,
    @PmaID   INT = NULL,
    @SendStatus TINYINT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        EventID,
        PmaID,
        MrcID,
        Channel,
        Provider,
        TemplateName,
        MessageProviderID,
        SendStatus,
        ErrorCode,
        ErrorMessage,
        UnitCost,
        Currency,
        SentAt,
        SecStatus,
        UsrCreateID,
        SecCreate,
        UsrUpdateID,
        SecUpdate
    INTO #RESULT
    FROM dbo.HmnPublicRecruitmentContactEvent
    WHERE SecStatus = 1
      AND (@MrcID IS NULL OR MrcID = @MrcID)
      AND (@PmaID IS NULL OR PmaID = @PmaID)
      AND (@SendStatus IS NULL OR SendStatus = @SendStatus)
      AND (
            @Search = ''
            OR Provider LIKE '%' + @Search + '%'
            OR TemplateName LIKE '%' + @Search + '%'
            OR ErrorMessage LIKE '%' + @Search + '%'
          );

    SELECT RecordTotal = COUNT(1) FROM #RESULT;

    SELECT *
    FROM #RESULT
    ORDER BY EventID DESC
    OFFSET @Start ROWS FETCH NEXT @Length ROWS ONLY;
END
GO

CREATE OR ALTER PROCEDURE dbo.HmnPublicRecruitmentContactEvent_L
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        EventID,
        PmaID,
        MrcID,
        Channel,
        Provider,
        TemplateName,
        MessageProviderID,
        SendStatus,
        ErrorCode,
        ErrorMessage,
        UnitCost,
        Currency,
        SentAt,
        SecStatus,
        UsrCreateID,
        SecCreate,
        UsrUpdateID,
        SecUpdate
    FROM dbo.HmnPublicRecruitmentContactEvent
    WHERE SecStatus = 1
    ORDER BY EventID DESC;
END
GO
