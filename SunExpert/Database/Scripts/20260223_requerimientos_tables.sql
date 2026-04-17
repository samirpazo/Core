USE SUNEXPERT_DEMO
BEGIN TRY 
	ALTER TABLE dbo.HmnRecruitmentProcess DROP CONSTRAINT FK_RprReqID; 
END TRY 
BEGIN CATCH 
    PRINT 'FK_RprReqID no existe o ya fue eliminada'
END CATCH
GO

-- FK desde HmnRequirementApproval
BEGIN TRY 
    ALTER TABLE dbo.HmnRequirementApproval DROP CONSTRAINT FK_RapReqID; 
END TRY 
BEGIN CATCH 
    PRINT 'FK_RapReqID no existe o ya fue eliminada'
END CATCH
GO

-- FK desde HmnWeeklyProjection
BEGIN TRY 
    ALTER TABLE dbo.HmnWeeklyProjection DROP CONSTRAINT FK_WprReqID; 
END TRY 
BEGIN CATCH 
    PRINT 'FK_WprReqID no existe o ya fue eliminada'
END CATCH
GO

-- FK antigua (por si existe)
BEGIN TRY 
    ALTER TABLE dbo.HmnStaffingRequirement DROP CONSTRAINT FK_CirReqID; 
END TRY 
BEGIN CATCH 
    PRINT 'FK_CirReqID no existe o ya fue eliminada'
END CATCH
GO

SELECT TOP 10 * FROM GenCampaign WHERE SecStatus = 1
SELECT TOP 10 * FROM GenPosition WHERE SecStatus = 1
SELECT * FROM GenDefinitionDetail WHERE DefID = 1030
SELECT * FROM GenDefinitionDetail WHERE DefID = 1033
SELECT * FROM GenDefinitionDetail WHERE DefID = 1032
SELECT * FROM GenDefinitionDetail WHERE DefID = 1034


/*
-- version de sql
SELECT @@VERSION


	ver compatibilidad 
SELECT compatibility_level 
	FROM sys.databases 
	WHERE name = DB_NAME();

--cambiar compatibilidad si la version es 2019: 150 -> 2016: 130
ALTER DATABASE SUNEXPERT_DEMO
SET COMPATIBILITY_LEVEL = 150;
	
*/

SELECT  * FROM GenArea 
WHERE SecStatus = 1
ORDER BY AreName

BEGIN TRY ALTER TABLE dbo.HmnStaffingRequirement DROP CONSTRAINT FK_CirReqID; END TRY BEGIN CATCH END CATCH


DROP TABLE IF EXISTS dbo.HmnStaffingRequirement;
CREATE TABLE dbo.HmnStaffingRequirement (
    ReqID INT IDENTITY(1,1) PRIMARY KEY,	--id tabla
    CmpID INT NOT NULL,						--campaña activa
    ParentReqID INT NULL,					--relacion con el requerimiento anterior
    TypeRequirement TINYINT NOT NULL,		--tipo de requerimiento, masivo o profesional
    TypeMotiveRequirement TINYINT NOT NULL,		--tipo de motivo -> campaña, vacancia ...
	AreID INT NOT NULL,						--area del solicitante
	ReqPstID INT NOT NULL,					--id del cargo a cubrir
    ReqQuantity INT NOT NULL DEFAULT 1,		--cantidad de vacantes
	ReqEstBudget VARCHAR(50) NULL,		--presupuesto estimado por vacante
	ReqStatus TINYINT NOT NULL,				--estado del requerimiento
    CceID INT NOT NULL,
    ReqEndContract DATE NULL,
    SecStatus TINYINT NOT NULL DEFAULT 1,
    UsrCreateID INT NOT NULL,
    SecCreate DATETIME NOT NULL DEFAULT GETDATE(),
    UsrUpdateID INT NULL,
    SecUpdate DATETIME NULL
);
GO
CREATE OR ALTER PROC [dbo].[HmnStaffingRequirement_I]
	@ReqID INT = 0,
	@CmpID INT,
	@ParentReqID INT,
	@TypeRequirement TINYINT,
	@TypeMotiveRequirement TINYINT,
	@AreID INT,
	@ReqPstID INT,
	@ReqQuantity INT,
	@ReqEstBudget VARCHAR(50),
	@CceID INT,
    @ReqEndContract DATE = NULL,
	@ReqStatus TINYINT,
	@SecStatus TINYINT,
	@UsrCreateID INT
AS
BEGIN
SET NOCOUNT ON;

	-- Validar que no exista otro requerimiento activo para el mismo cargo
	IF EXISTS (
		SELECT 1 
		FROM HmnStaffingRequirement 
		WHERE ReqPstID = @ReqPstID 
		  AND SecStatus = 1
		  AND ReqStatus != 6  -- Cualquier estado excepto ATENDIDO
	)
	BEGIN
		DECLARE @ExistingPstName VARCHAR(100);
		SELECT @ExistingPstName = PstName FROM GenPosition WHERE PstID = @ReqPstID;
		
		DECLARE @ErrorMsg VARCHAR(250) = CONCAT('Ya existe un requerimiento activo para el cargo "', @ExistingPstName, '". Debe ser atendido antes de crear uno nuevo.');
		RAISERROR(@ErrorMsg, 16, 1);
		RETURN;
	END

	INSERT INTO HmnStaffingRequirement(
		CmpID
		, ParentReqID
		, TypeRequirement
		, TypeMotiveRequirement
		, AreID
		, ReqPstID
		, ReqQuantity
		, ReqEstBudget
		, ReqStatus
		, CceID
		, ReqEndContract
		, SecStatus
		, UsrCreateID
	)
	VALUES(
		@CmpID
		, @ParentReqID
		, @TypeRequirement
		, @TypeMotiveRequirement
		, @AreID
		, @ReqPstID
		, @ReqQuantity
		, @ReqEstBudget
		, @ReqStatus
		, @CceID
		, @ReqEndContract
		, @SecStatus
		, @UsrCreateID
	)

	SELECT SCOPE_IDENTITY() AS ReqID;
END
GO
CREATE OR ALTER PROC [dbo].[HmnStaffingRequirement_U]
	@ReqID INT = 0,
	@CmpID INT,
	@ParentReqID INT,
	@TypeRequirement TINYINT,
	@TypeMotiveRequirement TINYINT,
	@AreID INT,
	@ReqPstID INT,
	@ReqQuantity INT,
	@ReqEstBudget VARCHAR(50),
	@ReqStatus TINYINT,
	@CceID INT,
    @ReqEndContract DATE = NULL,
	@SecStatus TINYINT,
	@UsrCreateID INT
AS
BEGIN
SET NOCOUNT ON;

	DECLARE @CurrentStatus TINYINT;
	DECLARE @NewReqID INT;

	-- Obtener estado actual del requerimiento
	SELECT @CurrentStatus = ReqStatus 
	FROM HmnStaffingRequirement 
	WHERE ReqID = @ReqID;

	-- Si está EN CREACIÓN (1): Permitir edición normal
	IF @CurrentStatus = 1
	BEGIN
		UPDATE HmnStaffingRequirement
		SET
			CmpID = @CmpID
			, ParentReqID = @ParentReqID
			, TypeRequirement = @TypeRequirement
			, TypeMotiveRequirement = @TypeMotiveRequirement
			, AreID = @AreID
			, ReqPstID = @ReqPstID
			, ReqQuantity = @ReqQuantity
			, ReqEstBudget = @ReqEstBudget
			, ReqStatus = @ReqStatus
			, CceID =@CceID
			, ReqEndContract = @ReqEndContract
			, SecStatus = @SecStatus
			, UsrUpdateID = @UsrCreateID
			, SecUpdate = GETDATE()
		WHERE ReqID = @ReqID;

		SELECT @ReqID AS ReqID;
		RETURN;
	END

	-- Si está RECHAZADO/ANULADO (7): Crear nuevo requerimiento
	IF @CurrentStatus = 7
	BEGIN
		-- Validar que no exista otro requerimiento activo para el mismo cargo
		IF EXISTS (
			SELECT 1 
			FROM HmnStaffingRequirement 
			WHERE ReqPstID = @ReqPstID 
			  AND SecStatus = 1
			  AND ReqStatus != 6  -- Cualquier estado excepto ATENDIDO
			  AND ReqID != @ReqID  -- Excluir el actual rechazado
		)
		BEGIN
			DECLARE @ExistingPstName VARCHAR(100);
			SELECT @ExistingPstName = PstName FROM GenPosition WHERE PstID = @ReqPstID;
			
			DECLARE @ErrorMsg VARCHAR(250) = CONCAT('Ya existe un requerimiento activo para el cargo "', @ExistingPstName, '". Debe ser atendido antes de crear uno nuevo.');
			RAISERROR(@ErrorMsg, 16, 1);
			RETURN;
		END

		INSERT INTO HmnStaffingRequirement(
			CmpID
			, ParentReqID
			, TypeRequirement
			, TypeMotiveRequirement
			, AreID
			, ReqPstID
			, ReqQuantity
			, ReqEstBudget
			, ReqStatus
			, CceID
			, ReqEndContract
			, SecStatus
			, UsrCreateID
		)
		VALUES(
			@CmpID
			, @ReqID  -- El requerimiento anterior rechazado
			, @TypeRequirement
			, @TypeMotiveRequirement
			, @AreID
			, @ReqPstID
			, @ReqQuantity
			, @ReqEstBudget
			, 1  -- Nuevo requerimiento en creación
			, @CceID
			, @ReqEndContract
			, 1  -- Activo
			, @UsrCreateID
		);

		-- Desactivar lógicamente el requerimiento rechazado anterior
        UPDATE HmnStaffingRequirement 
		SET SecStatus = 0,
			UsrUpdateID = @UsrCreateID,
			SecUpdate = GETDATE()
		WHERE ReqID = @ReqID;

		SET @NewReqID = SCOPE_IDENTITY();
		SELECT @NewReqID AS ReqID;
		RETURN;
	END

	-- Si está EN CIRCUITO o APROBADO (2-6): No permitir cambios
	IF @CurrentStatus BETWEEN 2 AND 6
	BEGIN
		RAISERROR('El requerimiento está en circuito de aprobación. No se puede modificar hasta que sea rechazado.', 16, 1);
		RETURN;
	END

	-- Estado desconocido
	RAISERROR('Estado del requerimiento no válido', 16, 1);
END
GO
CREATE OR ALTER PROC [dbo].[HmnStaffingRequirement_P] 
	@Length		INT         = 10
    , @Start    INT         = 0
    , @Column   VARCHAR(32) = ''
    , @Dir      VARCHAR(4)  = 'asc'
    , @Search   VARCHAR(64) = ''
	, @IsAdmin	BIT = 0
	, @UsrCreateID	INT
	, @PstID INT
AS
BEGIN
	   SELECT
		REQ.*
		,CMP.CmpName AS CmpName
		,PST.PstName AS PstName
		,Are.AreName AS AreName
		,CMP.CmpBeginDate
		,CMP.CmpEndDate
		,TRQ.DedDescription AS TypeRequirementName
		,MTVE.DedDescription AS TypeMotiveRequirementName
		,SRQ.DedDescription AS ReqStatusName
		,CCE.CceName AS CceName
        INTO #RESULT
        FROM HmnStaffingRequirement REQ
		INNER JOIN GenCampaign CMP ON CMP.CmpID = REQ.CmpID
		INNER JOIN GenDefinitionDetail TRQ ON TRQ.DedValue = REQ.TypeRequirement AND TRQ.DefID = 1032 
		INNER JOIN GenDefinitionDetail MTVE ON MTVE.DedValue = REQ.TypeMotiveRequirement AND MTVE.DefID = 1514
		INNER JOIN GenDefinitionDetail SRQ ON SRQ.DedValue = REQ.ReqStatus AND SRQ.DefID = 1033 
		INNER JOIN GenArea ARE ON ARE.AreID = REQ.AreID
		INNER JOIN GenPosition PST ON PST.PstID = REQ.ReqPstID
		INNER JOIN GenCostCenter CCE ON CCE.CceID = REQ.CceID
		WHERE REQ.SecStatus = 1 
		AND (
			@IsAdmin = 1 
			OR REQ.UsrCreateID = @UsrCreateID 
			OR EXISTS (                                -- O si es uno de los aprobadores
				SELECT 1 
				FROM HmnRequirementApproval APP 
				WHERE APP.ReqID = REQ.ReqID            -- Relación con el requerimiento principal
				  AND APP.ApprovalPstID = @PstID       -- Filtro por el Puesto que envías
				  AND APP.SecStatus = 1                -- Solo aprobaciones activas
			)
		);
		
        SELECT RecordTotal = COUNT(1) FROM #RESULT;

        SELECT * FROM #RESULT
        ORDER BY ReqID DESC
        OFFSET @Start ROWS FETCH NEXT @Length ROWS ONLY

		SELECT WPR.*
		FROM HmnWeeklyProjection WPR
		INNER JOIN #RESULT R ON R.ReqID = WPR.ReqID
		WHERE WPR.SecStatus = 1
		ORDER BY PdsID;
END
GO
CREATE OR ALTER PROCEDURE dbo.HmnStaffingRequirement_L
	--@ReqID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        REQ.ReqID,
        REQ.CmpID,
		REQ.ReqEndContract,
        CMP.CmpName,
        CMP.CmpBeginDate,
        CMP.CmpEndDate,
        REQ.TypeRequirement,
        TRQT.DedDescription AS TypeRequirementName,
        REQ.AreID,
        ARE.AreName,
        REQ.ReqPstID,
        PST.PstName,
        PST.PstObjective AS PstDescription,
        REQ.ReqQuantity,
        REQ.ReqEstBudget,
        REQ.ReqStatus,
        REQST.DedDescription AS ReqStatusName,
        REQ.ParentReqID,
        REQ.SecStatus,
        REQ.UsrCreateID,
        USR.UsrName,
        CONCAT(PRS.NtpPaternalSurname,' ' ,PRS.NtpMaternalSurname,' ',PRS.NtpName) AS UsrCreateName,
        REQ.SecCreate,
        REQ.UsrUpdateID,
        REQ.SecUpdate,
		REGLB.DedDescription AS TypeLaborRegimeName,
		PSTBOSS.PstName  AS PstParentName,
		REQ.TypeMotiveRequirement,
		MTVE.DedDescription AS TypeMotiveRequirementName,
		CCE.CceName
    FROM HmnStaffingRequirement REQ
		LEFT JOIN GenCostCenter CCE ON CCE.CceID = REQ.CceID
        LEFT JOIN GenCampaign CMP ON CMP.CmpID = REQ.CmpID
        LEFT JOIN GenDefinitionDetail TRQT ON TRQT.DedValue = REQ.TypeRequirement AND TRQT.DefID = 1032
        LEFT JOIN GenDefinitionDetail MTVE ON MTVE.DedValue = REQ.TypeMotiveRequirement AND MTVE.DefID = 1014
        LEFT JOIN GenDefinitionDetail REQST ON REQST.DedValue = REQ.ReqStatus AND REQST.DefID = 1033
        LEFT JOIN GenArea ARE ON ARE.AreID = REQ.AreID
        LEFT JOIN GenPosition PST ON PST.PstID = REQ.ReqPstID
        LEFT JOIN GenPosition PSTBOSS ON PSTBOSS.PstID = PST.PstParentID
        LEFT JOIN GenDefinitionDetail REGLB ON REGLB.DedHelper = PST.LbrID AND REGLB.DefID = 1481
        LEFT JOIN SecUser USR ON USR.UsrID = REQ.UsrCreateID
        LEFT JOIN GenNaturalPerson PRS ON PRS.NtpID = USR.NtpID
		WHERE REQ.SecStatus = 1
END
GO
---  GenGenericType_Area 'tec',0
ALTER PROCEDURE [dbo].[GenGenericType_Area]
	@GenDescription VARCHAR(256) = ''
	, @TypeArea       TINYINT      = 0
AS
BEGIN

		--IF EXISTS (SELECT TOP 1 1 FROM GenArea WHERE AreName = 'PROYECTOS' AND (@TypeArea = 0 OR TypeArea = @TypeArea) AND SecStatus = 1)

		--	SELECT GenID = ARE.AreID
		--		 , GenDescription = ARE.AreName
		--	FROM GenArea AS ARE
		--	WHERE ARE.areName LIKE '%' + @GenDescription + '%'
		--		  AND (@TypeArea = 0
		--			   OR ARE.TypeArea = @TypeArea)
		--		  AND ARE.SecStatus = 1
		--	ORDER BY ARE.AreName
		--ELSE
		--	 SET @TypeArea = 2
		--	 PRINT 'NETRO'
		--	SELECT GenID = ARE.AreID
		--		 , GenDescription = ARE.AreName
		--	FROM GenArea AS ARE
		--	WHERE ARE.areName LIKE '%' + @GenDescription + '%'
		--		  AND (@TypeArea = 0
		--			   OR ARE.TypeArea = @TypeArea)
		--		  AND ARE.SecStatus = 1
		--	ORDER BY ARE.AreName

    SELECT GenID = ARE.AreID
             , GenDescription = ARE.AreName
        FROM GenArea AS ARE
        WHERE ARE.areName LIKE '%' + @GenDescription + '%'
              AND (@TypeArea = 0
                   OR ARE.TypeArea <= @TypeArea)
              AND ARE.SecStatus = 1
        ORDER BY ARE.AreName
END
GO
CREATE OR ALTER PROC [dbo].[GenGenericType_Position] 
	@GenDescription VARCHAR(256) = ''
	,@AreID INT = 0
AS
BEGIN
    SELECT GenID = ARE.PstID
            , GenDescription = ARE.PstName
    FROM GenPosition AS ARE
    WHERE ARE.PstName LIKE '%' + @GenDescription + '%'
            AND ARE.SecStatus = 1
			AND (AreID=@AreID OR @AreID = 0)
    ORDER BY ARE.PstName
END
GO

DROP TABLE IF EXISTS dbo.HmnWeeklyProjection;
CREATE TABLE dbo.HmnWeeklyProjection (
    WprID INT IDENTITY(1,1) PRIMARY KEY,	--id tabla
    ReqID INT NOT NULL,						--id de tabla de requerimiento HmnStaffingRequirement
	PdsID INT NOT NULL,						--id de la semana para la proyección
	WprQuantityProject INT NOT NULL,		--cantidad de proyeccion estimada dentro de la semana(acumulable)
    SecStatus TINYINT NOT NULL DEFAULT 1,
    UsrCreateID INT NOT NULL,
    SecCreate DATETIME NOT NULL DEFAULT GETDATE(),
    UsrUpdateID INT NULL,
    SecUpdate DATETIME NULL
);
GO
CREATE OR ALTER PROC [dbo].[HmnWeeklyProjection_I]
	@WprID INT = 0,
	@ReqID INT = 0,
	@PdsID INT,
	@WprQuantityProject INT,
	@SecStatus INT,
	@UsrCreateID INT
AS
BEGIN
SET NOCOUNT ON;
	INSERT INTO HmnWeeklyProjection(
		ReqID
		, PdsID
		, WprQuantityProject
		, SecStatus
		, UsrCreateID
	)
	VALUES(
		@ReqID
		, @PdsID
		, @WprQuantityProject
		, 1
		, @UsrCreateID
	)

	SELECT SCOPE_IDENTITY() AS WprID;
END
GO
CREATE OR ALTER PROC [dbo].[HmnWeeklyProjection_U]
	@WprID INT = 0,
	@ReqID INT = 0,
	@PdsID INT,
	@WprQuantityProject INT,
	@SecStatus INT,
	@UsrCreateID INT
AS
BEGIN
SET NOCOUNT ON;
	UPDATE HmnWeeklyProjection
	SET
		ReqID					=	@ReqID
		, PdsID					=	@PdsID
		, WprQuantityProject	=	@WprQuantityProject
		, SecStatus				=	@SecStatus
		, UsrUpdateID			=	@UsrCreateID
	WHERE WprID = @WprID

	SELECT @WprID AS WprID;
END
GO
DROP TABLE IF EXISTS dbo.HmnRequirementApproval;
CREATE TABLE dbo.HmnRequirementApproval (
    RapID INT IDENTITY(1,1) PRIMARY KEY,	--id tabla
    ReqID INT NOT NULL,						--id de tabla de requerimiento HmnStaffingRequirement
	RapApprovalOrd TINYINT NOT NULL,		--orden del requerimiento
	ApprovalPstID INT NOT NULL,				--id del cargo que aprobo
	ApprovalNtpID INT NULL,					-- id de persona que aprobo el requerimiento
	RapApprovalDT DATETIME NULL,		-- fecha y hora de la aprobacion del requerimiento
	RapStatus TINYINT NOT NULL DEFAULT 1,				--estado de aprobación
	RapObservation VARCHAR(250) NULL,		--observacion opcional
    SecStatus TINYINT NOT NULL DEFAULT 1,
    UsrCreateID INT NOT NULL,
    SecCreate DATETIME NOT NULL DEFAULT GETDATE(),
    UsrUpdateID INT NULL,
    SecUpdate DATETIME NULL
);
GO

/*
-- version de sql
SELECT @@VERSION


	ver compatibilidad 
SELECT compatibility_level 
	FROM sys.databases 
	WHERE name = DB_NAME();

--cambiar compatibilidad si la version es 2019: 150 -> 2016: 130
ALTER DATABASE SUNEXPERT_DEMO2
SET COMPATIBILITY_LEVEL = 150;
	
*/
CREATE OR ALTER PROCEDURE dbo.HmnRequirementApproval_I
    @ReqID INT,
    @RapApprovalOrd TINYINT,
    @ApprovalPstID INT,
    @ApprovalNtpID INT = NULL,
    @RapApprovalDT DATETIME = NULL,
    @RapStatus TINYINT = 2,
    @RapObservation VARCHAR(250) = NULL,
    @SecStatus TINYINT = 1,
    @UsrCreateID INT,
    @SecCreate DATETIME = NULL,
    @UsrUpdateID INT = NULL,
    @SecUpdate DATETIME = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @SecCreate IS NULL SET @SecCreate = GETDATE();

    INSERT INTO dbo.HmnRequirementApproval (
        ReqID, RapApprovalOrd, ApprovalPstID, ApprovalNtpID, RapApprovalDT,
        RapStatus, RapObservation, SecStatus, UsrCreateID, SecCreate, UsrUpdateID, SecUpdate
    )
    VALUES (
        @ReqID, @RapApprovalOrd, @ApprovalPstID, @ApprovalNtpID, @RapApprovalDT,
        @RapStatus, @RapObservation, @SecStatus, @UsrCreateID, @SecCreate, @UsrUpdateID, @SecUpdate
    );

    SELECT SCOPE_IDENTITY() AS RapID;
END
GO
CREATE OR ALTER PROCEDURE dbo.HmnRequirementApproval_U
    @RapID INT,
    @ReqID INT,
    @RapApprovalOrd TINYINT,
    @ApprovalPstID INT,
    @ApprovalNtpID INT = NULL,
    @RapApprovalDT DATETIME = NULL,
    @RapStatus TINYINT,
    @RapObservation VARCHAR(250) = NULL,
    @SecStatus TINYINT,
    @UsrCreateID INT,
    @SecCreate DATETIME,
    @UsrUpdateID INT = NULL,
    @SecUpdate DATETIME = NULL
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.HmnRequirementApproval
    SET ReqID = @ReqID,
        RapApprovalOrd = @RapApprovalOrd,
        ApprovalPstID = @ApprovalPstID,
        ApprovalNtpID = @ApprovalNtpID,
        RapApprovalDT = @RapApprovalDT,
        RapStatus = @RapStatus,
        RapObservation = @RapObservation,
        SecStatus = @SecStatus,
        UsrUpdateID = @UsrUpdateID,
        SecUpdate = GETDATE()
    WHERE RapID = @RapID;
END
GO
CREATE OR ALTER PROCEDURE dbo.HmnRequirementApproval_ByReqID
    @ReqID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        ra.RapID,
        ra.ReqID,
        ra.RapApprovalOrd,
        ra.ApprovalPstID,
        ra.ApprovalNtpID,
        ra.RapApprovalDT,
        ra.RapStatus,
        ra.RapObservation,
        ra.SecStatus,
        ra.UsrCreateID,
        ra.SecCreate,
        ra.UsrUpdateID,
        ra.SecUpdate,
        ISNULL(p.PstName, '') AS PstName,
        ISNULL(NTP.NtpPaternalSurname + ' ' + NTP.NtpMaternalSurname + ' ' + NTP.NtpName, ' ') AS PrsName,
        dd.DedDescription AS RapStatusName
    FROM dbo.HmnRequirementApproval ra
    LEFT JOIN dbo.GenPosition p ON p.PstID = ra.ApprovalPstID
	LEFT JOIN dbo.GenNaturalPerson NTP ON ra.ApprovalNtpID = NTP.NtpID
    LEFT JOIN dbo.GenDefinitionDetail dd ON dd.DefID = 1034 AND dd.DedValue = ra.RapStatus
    WHERE ra.ReqID = @ReqID
      AND ra.SecStatus = 1
    ORDER BY ra.RapApprovalOrd ASC;
END
GO
CREATE OR ALTER PROCEDURE dbo.HmnRequirementApproval_Approve
    @RapID INT,
    @UsrID INT,               -- UsrID del usuario autenticado
    @RapStatus TINYINT,       -- 4=APROBADO, 3=RECHAZADO
    @RapObservation VARCHAR(250) = NULL,
    @ReqEstBudget VARCHAR(50) = '',
    @UsrUpdateID INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRANSACTION;

    BEGIN TRY
        DECLARE @ReqIDLocal INT;
        DECLARE @MaxOrd TINYINT;
        DECLARE @CurrentOrd TINYINT;
        DECLARE @StoredNtpID INT;
        DECLARE @UserNtpID INT;
        DECLARE @AleID INT;
        DECLARE @tableAlert VARCHAR(50) = 'SecAlert';

        -- Resolver NtpID del usuario autenticado
        SELECT @UserNtpID = NtpID
        FROM dbo.SecUser
        WHERE UsrID = @UsrID AND SecStatus = 1;

        -- Obtener info del registro de aprobacion
        SELECT @ReqIDLocal = ReqID, @CurrentOrd = RapApprovalOrd, @StoredNtpID = ApprovalNtpID
        FROM dbo.HmnRequirementApproval
        WHERE RapID = @RapID;

        -- Validar que el usuario autenticado sea la persona asignada al nivel
        IF @UserNtpID IS NULL OR @UserNtpID <> @StoredNtpID
        BEGIN
            RAISERROR('El usuario autenticado no corresponde al aprobador asignado a este nivel.', 16, 1);
        END

        -- Actualizar el registro de aprobacion
        UPDATE dbo.HmnRequirementApproval
        SET RapStatus = @RapStatus,
            RapApprovalDT = GETDATE(),
            RapObservation = @RapObservation,
            UsrUpdateID = @UsrUpdateID,
            SecUpdate = GETDATE()
        WHERE RapID = @RapID;

        -- Si se proporciona ReqEstBudget, actualizar la tabla HmnStaffingRequirement
        IF @ReqEstBudget IS NOT NULL AND @ReqEstBudget != ''
        BEGIN
            UPDATE dbo.HmnStaffingRequirement
            SET ReqEstBudget = @ReqEstBudget,
                UsrUpdateID = @UsrUpdateID,
                SecUpdate = GETDATE()
            WHERE ReqID = @ReqIDLocal;
        END

        -- Si RECHAZADO (3): Marcar requerimiento como ANULADO (7)
        IF @RapStatus = 3
        BEGIN
            UPDATE dbo.HmnStaffingRequirement
            SET ReqStatus = 7, -- ANULADO
                UsrUpdateID = @UsrUpdateID,
                SecUpdate = GETDATE()
            WHERE ReqID = @ReqIDLocal;

            -- Notificar al solicitante del rechazo
            DECLARE @ReqCreatorID INT;
            SELECT @ReqCreatorID = UsrCreateID
            FROM dbo.HmnStaffingRequirement
            WHERE ReqID = @ReqIDLocal;

            DECLARE @ReqCreatorPstID INT;
            SELECT @ReqCreatorPstID = AGT.PstID
            FROM dbo.SecUser SU
            INNER JOIN dbo.HmnWorker WKR ON WKR.NtpID = SU.NtpID
    --        INNER JOIN dbo.HmnContract CTR 
				--ON CTR.WkrID = WKR.WkrID AND CTR.CtrStatus = 1 AND CTR.SecStatus = 1
            INNER JOIN dbo.HmnAgreement AGT 
				ON AGT.WkrID = WKR.WkrID AND AGT.AgtStatus = 1 AND AGT.SecStatus = 1
            WHERE SU.UsrID = @ReqCreatorID AND SU.SecStatus = 1;

            IF @ReqCreatorID IS NOT NULL
            BEGIN
				EXEC GenNumeration_Correlative @AleID OUTPUT, @tableAlert
				IF @AleID IS NULL
				BEGIN
					RAISERROR('Error generando correlativo para alerta', 16, 1)
					RETURN
				END
                INSERT INTO dbo.SecAlert (
					AleID,
                    AleName,
                    AleMessage,
                    UsrID,
                    PstID,
                    UsrCreateID,
                    DocEntry,
                    TypeObject,
                    AleColor,
                    AleStatus,
                    SecStatus
                )
                VALUES (
					@AleID,
                    'Solicitud desaprobada',
                    CONCAT('El requerimiento de personal (ReqID: ', @ReqIDLocal, ') ha sido desaprobado.'),
                    @ReqCreatorID,
                    @ReqCreatorPstID,
                    @UsrUpdateID,
                    @ReqIDLocal,
                    5,
                    'error',
                    1,
                    1
                );
            END
        END

        -- Si APROBADO (4): Verificar si es el ultimo nivel
        IF @RapStatus = 4
        BEGIN
            SELECT @MaxOrd = MAX(RapApprovalOrd)
            FROM dbo.HmnRequirementApproval
            WHERE ReqID = @ReqIDLocal AND SecStatus = 1;

            IF @CurrentOrd = @MaxOrd
            BEGIN
                -- Ultimo nivel: marcar requerimiento como APROBADO (5)
                UPDATE dbo.HmnStaffingRequirement
                SET ReqStatus = 5, -- APROBADO
                    UsrUpdateID = @UsrUpdateID,
                    SecUpdate = GETDATE()
                WHERE ReqID = @ReqIDLocal;

                -- Notificar al solicitante que fue aprobado
                DECLARE @ReqCreatorApproved INT;
                SELECT @ReqCreatorApproved = UsrCreateID
                FROM dbo.HmnStaffingRequirement
                WHERE ReqID = @ReqIDLocal;

                DECLARE @ReqCreatorApprovedPstID INT;
                SELECT @ReqCreatorApprovedPstID = AGT.PstID
                FROM dbo.SecUser SU
                INNER JOIN dbo.HmnWorker WKR ON WKR.NtpID = SU.NtpID
			--  INNER JOIN dbo.HmnContract CTR 
					--ON CTR.WkrID = WKR.WkrID AND CTR.CtrStatus = 1 AND CTR.SecStatus = 1
				INNER JOIN dbo.HmnAgreement AGT 
					  ON AGT.WkrID = WKR.WkrID AND AGT.AgtStatus = 1 AND AGT.SecStatus = 1
                WHERE SU.UsrID = @ReqCreatorApproved AND SU.SecStatus = 1;

                IF @ReqCreatorApproved IS NOT NULL
                BEGIN					
					EXEC GenNumeration_Correlative @AleID OUTPUT, @tableAlert
					IF @AleID IS NULL
					BEGIN
						RAISERROR('Error generando correlativo para alerta', 16, 1)
						RETURN
					END
                    INSERT INTO dbo.SecAlert (
						AleID,
                        AleName,
                        AleMessage,
                        UsrID,
                        PstID,
                        UsrCreateID,
                        DocEntry,
                        TypeObject,
                        AleColor,
                        AleStatus,
                        SecStatus
                    )
                    VALUES (
						@AleID,
                        'Solicitud Aprobada',
                        CONCAT('El requerimiento de personal (ReqID: ', @ReqIDLocal, ') ha sido aprobado.'),
                        @ReqCreatorApproved,
                        @ReqCreatorApprovedPstID,
                        @UsrUpdateID,
                        @ReqIDLocal,
                        5,
                        'success',
                        1,
                        1
                    );
                END
            END
            ELSE
            BEGIN
                -- No es ultimo nivel: notificar al siguiente aprobador
                DECLARE @NextNtpID INT;
                SELECT @NextNtpID = ApprovalNtpID
                FROM dbo.HmnRequirementApproval
                WHERE ReqID = @ReqIDLocal AND RapApprovalOrd = (@CurrentOrd + 1) AND SecStatus = 1;

                DECLARE @NextUsrID INT;
                SELECT @NextUsrID = UsrID
                FROM dbo.SecUser
                WHERE NtpID = @NextNtpID AND SecStatus = 1;

                DECLARE @NextPstID INT;
                SELECT @NextPstID = ApprovalPstID
                FROM dbo.HmnRequirementApproval
                WHERE ReqID = @ReqIDLocal AND RapApprovalOrd = (@CurrentOrd + 1) AND SecStatus = 1;

                IF @NextUsrID IS NOT NULL
                BEGIN
					EXEC GenNumeration_Correlative @AleID OUTPUT, @tableAlert
					IF @AleID IS NULL
					BEGIN
						RAISERROR('Error generando correlativo para alerta', 16, 1)
						RETURN
					END
                    INSERT INTO dbo.SecAlert (
						AleID,
                        AleName,
                        AleMessage,
                        UsrID,
                        PstID,
                        UsrCreateID,
                        DocEntry,
                        TypeObject,
                        AleColor,
                        AleStatus,
                        SecStatus
                    )
                    VALUES (
						@AleID,
                        'Aprobación de Requerimientos',
                        CONCAT('Requerimiento de personal (ReqID: ', @ReqIDLocal, ') requiere de aprobación'),
                        @NextUsrID,
                        @NextPstID,
                        @UsrUpdateID,
                        @ReqIDLocal,
                        5,
                        'primary',
                        1,
                        1
                    );
                END
            END
        END

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO
CREATE OR ALTER PROCEDURE dbo.HmnRequirementApproval_P
    @Length INT,
    @Start INT,
    @Column INT,
    @Dir VARCHAR(10),
    @Search VARCHAR(200) = ''
AS
BEGIN
    SET NOCOUNT ON;

    SELECT COUNT(*) AS Total
    FROM dbo.HmnRequirementApproval ra
    WHERE ra.SecStatus = 1
      AND (@Search = '' OR EXISTS (
          SELECT 1 FROM dbo.GenPosition p WHERE p.PstID = ra.ApprovalPstID AND p.PstName LIKE '%' + @Search + '%'
      ));

    SELECT
        ra.RapID,
        ra.ReqID,
        ra.RapApprovalOrd,
        ra.ApprovalPstID,
        ra.ApprovalNtpID,
        ra.RapApprovalDT,
        ra.RapStatus,
        ra.RapObservation,
        ra.SecStatus,
        ra.UsrCreateID,
        ra.SecCreate,
        ra.UsrUpdateID,
        ra.SecUpdate,
        ISNULL(p.PstName, '') AS PstName,
        ISNULL(NTP.NtpPaternalSurname + ' ' + NTP.NtpMaternalSurname + ' ' + NTP.NtpName, ' ') AS PrsName,
        dd.DedDescription AS RapStatusName
    FROM dbo.HmnRequirementApproval ra
    LEFT JOIN dbo.GenPosition p ON p.PstID = ra.ApprovalPstID
	LEFT JOIN dbo.GenNaturalPerson NTP ON ra.ApprovalNtpID = NTP.NtpID
    LEFT JOIN dbo.GenDefinitionDetail dd ON dd.DefID = 1034 AND dd.DedValue = ra.RapStatus
    WHERE ra.SecStatus = 1
      AND (@Search = '' OR p.PstName LIKE '%' + @Search + '%')
    ORDER BY ra.RapID DESC
    OFFSET @Start ROWS
    FETCH NEXT @Length ROWS ONLY;
END
GO
CREATE OR ALTER PROCEDURE dbo.HmnRequirementApproval_L
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        ra.RapID,
        ra.ReqID,
        ra.RapApprovalOrd,
        ra.ApprovalPstID,
        ra.ApprovalNtpID,
        ra.RapApprovalDT,
        ra.RapStatus,
        ra.RapObservation,
        ra.SecStatus,
        ra.UsrCreateID,
        ra.SecCreate,
        ra.UsrUpdateID,
        ra.SecUpdate,
        ISNULL(p.PstName, '') AS PstName,
        ISNULL(NTP.NtpPaternalSurname + ' ' + NTP.NtpMaternalSurname + ' ' + NTP.NtpName, ' ') AS PrsName,
        dd.DedDescription AS RapStatusName
    FROM dbo.HmnRequirementApproval ra
    LEFT JOIN dbo.GenPosition p ON p.PstID = ra.ApprovalPstID
	LEFT JOIN dbo.GenNaturalPerson NTP ON ra.ApprovalNtpID = NTP.NtpID
    LEFT JOIN dbo.GenDefinitionDetail dd ON dd.DefID = 1034 AND dd.DedValue = ra.RapStatus
    WHERE ra.SecStatus = 1
    ORDER BY ra.ReqID, ra.RapApprovalOrd ASC;
END
GO
CREATE OR ALTER PROCEDURE dbo.HmnStaffingRequirement_ByReqID
	@ReqID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        REQ.ReqID,
        REQ.CmpID,
		REQ.ReqEndContract,
        CMP.CmpName,
        CMP.CmpBeginDate,
        CMP.CmpEndDate,
        REQ.TypeRequirement,
        TRQT.DedDescription AS TypeRequirementName,
		REQ.TypeMotiveRequirement,
		MTVE.DedDescription AS TypeMotiveRequirementName,
        REQ.AreID,
        ARE.AreName,
        REQ.ReqPstID,
        PST.PstName,
        PST.PstObjective AS PstDescription,
        REQ.ReqQuantity,
        REQ.ReqEstBudget,
        REQ.ReqStatus,
        REQST.DedDescription AS ReqStatusName,
        REQ.ParentReqID,
        REQ.SecStatus,
        REQ.UsrCreateID,
        USR.UsrName,
        CONCAT(PRS.NtpPaternalSurname,' ' ,PRS.NtpMaternalSurname,' ',PRS.NtpName) AS UsrCreateName,
        REQ.SecCreate,
        REQ.UsrUpdateID,
        REQ.SecUpdate,
		REGLB.DedDescription AS TypeLaborRegimeName,
		PSTBOSS.PstName  AS PstParentName,
		CCE.CceName
    FROM HmnStaffingRequirement REQ
		LEFT JOIN GenCostCenter CCE ON CCE.CceID = REQ.CceID
        LEFT JOIN GenCampaign CMP ON CMP.CmpID = REQ.CmpID
        LEFT JOIN GenDefinitionDetail TRQT ON TRQT.DedValue = REQ.TypeRequirement AND TRQT.DefID = 1032
        LEFT JOIN GenDefinitionDetail MTVE ON MTVE.DedValue = REQ.TypeRequirement AND MTVE.DefID = 1514
        LEFT JOIN GenDefinitionDetail REQST ON REQST.DedValue = REQ.ReqStatus AND REQST.DefID = 1033
        LEFT JOIN GenArea ARE ON ARE.AreID = REQ.AreID
        LEFT JOIN GenPosition PST ON PST.PstID = REQ.ReqPstID
        LEFT JOIN GenPosition PSTBOSS ON PSTBOSS.PstID = PST.PstParentID
        LEFT JOIN GenDefinitionDetail REGLB ON REGLB.DedHelper = PST.LbrID AND REGLB.DefID = 1481
        LEFT JOIN SecUser USR ON USR.UsrID = REQ.UsrCreateID
        LEFT JOIN GenNaturalPerson PRS ON PRS.NtpID = USR.NtpID
    WHERE REQ.ReqID = @ReqID
END
GO
CREATE OR ALTER PROCEDURE dbo.HmnRequirementApproval_SaveBatch
    @ReqID INT,
    @ApprovalsJson NVARCHAR(MAX),
    @UsrCreateID INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRANSACTION;

    BEGIN TRY

        ---------------------------------------------------------
        -- 1️⃣ Validar que todos los puestos tengan contrato activo
        ---------------------------------------------------------
        DECLARE @PstSinTrabajador INT;

		SELECT TOP 1 @PstSinTrabajador = A.ApprovalPstID
		FROM OPENJSON(@ApprovalsJson) j
		OUTER APPLY (
			SELECT TRY_CAST(JSON_VALUE(j.value, '$.ApprovalPstID') AS INT) AS ApprovalPstID
		) A
		--LEFT JOIN HmnContract CTR
		--	ON CTR.PstID = A.ApprovalPstID
		--   AND CTR.CtrStatus = 1
		--   AND CTR.SecStatus = 1
		--	 WHERE CTR.PstID IS NULL;
		  LEFT JOIN HmnAgreement AGT
			ON AGT.PstID = A.ApprovalPstID
		   AND AGT.AgtStatus = 1
		   AND AGT.SecStatus = 1
		WHERE AGT.PstID IS NULL;

		IF @PstSinTrabajador IS NOT NULL
		BEGIN
			DECLARE @PstName VARCHAR(100);
				SELECT @PstName = PstName FROM GenPosition WHERE PstID = @PstSinTrabajador
			DECLARE @Message VARCHAR(250) = CONCAT('El puesto ', @PstName, ' no tiene trabajador activo asignado.');
			RAISERROR(@Message,16,1);
		END

        ---------------------------------------------------------
        -- 1.5️⃣ Obtener NtpID del creador para auto-aprobación
        ---------------------------------------------------------
        DECLARE @CreatorNtpID INT;
        SELECT @CreatorNtpID = NtpID 
        FROM dbo.SecUser 
        WHERE UsrID = @UsrCreateID AND SecStatus = 1;

        ---------------------------------------------------------
        -- 2️⃣ Insertar registros con auto-aprobación del 1er nivel
        ---------------------------------------------------------
        INSERT INTO dbo.HmnRequirementApproval (
            ReqID, RapApprovalOrd, ApprovalPstID, ApprovalNtpID, 
            RapStatus, RapApprovalDT, SecStatus, UsrCreateID, SecCreate
        )
        SELECT
            @ReqID,
            TRY_CAST(JSON_VALUE(j.value, '$.RapApprovalOrd') AS TINYINT) AS Orden,
            TRY_CAST(JSON_VALUE(j.value, '$.ApprovalPstID') AS INT),
            WKR.NtpID,
            -- Si es nivel 1 y el creador = aprobador → APROBADO (4), sino PENDIENTE (2)
            CASE 
                WHEN TRY_CAST(JSON_VALUE(j.value, '$.RapApprovalOrd') AS TINYINT) = 1 
                     AND WKR.NtpID = @CreatorNtpID
                THEN 4  -- AUTO-APROBADO
                ELSE 2  -- PENDIENTE
            END,
            -- Fecha de aprobación solo si auto-aprueba
            CASE 
                WHEN TRY_CAST(JSON_VALUE(j.value, '$.RapApprovalOrd') AS TINYINT) = 1 
                     AND WKR.NtpID = @CreatorNtpID
                THEN GETDATE()
                ELSE NULL
            END,
            1, -- Activo
            @UsrCreateID,
            GETDATE()
        FROM OPENJSON(@ApprovalsJson) AS j
        OUTER APPLY (
            SELECT TRY_CAST(JSON_VALUE(j.value, '$.ApprovalPstID') AS INT) AS PstID
        ) P
        --INNER JOIN HmnContract CTR
        --    ON CTR.PstID = P.PstID AND CTR.CtrStatus = 1 AND CTR.SecStatus = 1
		INNER JOIN HmnAgreement AGT
            ON AGT.PstID = P.PstID AND AGT.AgtStatus = 1 AND AGT.SecStatus = 1
        INNER JOIN HmnWorker WKR
            ON WKR.WkrID = AGT.WkrID;

        ---------------------------------------------------------
        -- 3️⃣ Actualizar estado del requerimiento
        ---------------------------------------------------------
        UPDATE dbo.HmnStaffingRequirement
        SET ReqStatus = 2,
            UsrUpdateID = @UsrCreateID,
            SecUpdate = GETDATE()
        WHERE ReqID = @ReqID;

        ---------------------------------------------------------
        -- 4️⃣ Notificar al primer nivel PENDIENTE (puede ser el 2do si el 1ro se auto-aprobó)
        ---------------------------------------------------------
        DECLARE @FirstPendingNtpID INT;
        DECLARE @FirstPendingPstID INT;
        DECLARE @FirstPendingOrd TINYINT;

        SELECT TOP 1 
            @FirstPendingNtpID = ApprovalNtpID,
            @FirstPendingPstID = ApprovalPstID,
            @FirstPendingOrd = RapApprovalOrd
        FROM dbo.HmnRequirementApproval
        WHERE ReqID = @ReqID 
          AND RapStatus = 2 -- PENDIENTE
          AND SecStatus = 1
        ORDER BY RapApprovalOrd ASC;

        DECLARE @NotifyUsrID INT;
        SELECT @NotifyUsrID = UsrID
        FROM dbo.SecUser
        WHERE NtpID = @FirstPendingNtpID AND SecStatus = 1;

        IF @NotifyUsrID IS NOT NULL
        BEGIN
			DECLARE @AleID INT , @tableAlert VARCHAR(50) = 'SecAlert';
			EXEC GenNumeration_Correlative @AleID OUTPUT, @tableAlert
			IF @AleID IS NULL
			BEGIN
				RAISERROR('Error generando correlativo para alerta', 16, 1)
				RETURN
			END
            INSERT INTO dbo.SecAlert (
				AleID,
                AleName,
                AleMessage,
                UsrID,
                PstID,
                UsrCreateID,
                DocEntry,
                TypeObject,
                AleColor,
                AleStatus,
                SecStatus
            )
            VALUES (
				@AleID,
                'Aprobación de Requerimientos',
                CONCAT('Requerimiento de personal (ReqID: ', @ReqID, ') requiere de aprobación'),
                @NotifyUsrID,
                @FirstPendingPstID,
                @UsrCreateID,
                @ReqID,
                5,
                'primary',
                1,
                1
            );
        END

        COMMIT TRANSACTION;

    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO
CREATE OR ALTER PROCEDURE dbo.HmnRequirementApproval_GetCircuit
    --DECLARE
	@ReqID INT,
    @ReqPstID INT 
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @StartAreaID INT;
    DECLARE @RRHHPstID INT, @ValBudgetPstID INT;

    -- Área del puesto
    SELECT @StartAreaID = AreID
    FROM GenPosition
    WHERE PstID = @ReqPstID;

    -- Obtener PstID adicional desde parámetro
    SELECT @RRHHPstID = CAST(PrmValue AS INT)
    FROM GenParameter
    WHERE PrmName = 'ValidatePstID_RRHH'
      AND SecStatus = 1;

	SELECT @ValBudgetPstID = CAST(PrmValue AS INT)
    FROM GenParameter
    WHERE PrmName = 'ValBudgetPstID_RRHH'
      AND SecStatus = 1;

    ;WITH AreaHierarchy AS (
        SELECT 
            A.AreID,
            A.AreParentID,
            A.TypeArea,
            A.PstResponsibleID,
            0 AS Nivel
        FROM GenArea A
        WHERE A.AreID = @StartAreaID

        UNION ALL
        SELECT 
            P.AreID,
            P.AreParentID,
            P.TypeArea,
            P.PstResponsibleID,
            AH.Nivel + 1
        FROM GenArea P
        INNER JOIN AreaHierarchy AH 
            ON AH.AreParentID = P.AreID
        WHERE AH.TypeArea <> 1
    ),
    CircuitBase AS (
        SELECT
            PstResponsibleID AS ApprovalPstID,
            CASE 
				WHEN TypeArea = 3 THEN 1
                WHEN TypeArea = 2 THEN 2
                WHEN TypeArea = 1 THEN 3
            END AS OrdenBase
        FROM AreaHierarchy
        WHERE TypeArea IN (3,2,1)
          AND PstResponsibleID IS NOT NULL
    ),
    CircuitFinal AS (
        -- Niveles jerárquicos
        SELECT ApprovalPstID, OrdenBase
        FROM CircuitBase

        UNION ALL

        -- RRHH al final
        SELECT @ValBudgetPstID, 3
        WHERE @ValBudgetPstID IS NOT NULL
		AND NOT EXISTS (
			SELECT 1 FROM CircuitBase WHERE ApprovalPstID = @ValBudgetPstID
		)
		UNION ALL

        -- RRHH al final
        SELECT @RRHHPstID, 4
        WHERE @RRHHPstID IS NOT NULL
		AND NOT EXISTS (
			SELECT 1 FROM CircuitBase WHERE ApprovalPstID = @RRHHPstID
		)
    )

    SELECT
        0 AS RapID,
        @ReqID AS ReqID,
        CAST(ROW_NUMBER() OVER (ORDER BY OrdenBase) AS TINYINT) AS RapApprovalOrd,
        CF.ApprovalPstID,
        NTP.NtpID AS ApprovalNtpID,
        NULL AS RapApprovalDT,
        CAST(2 AS TINYINT) AS RapStatus,
        NULL AS RapObservation,
        GP.PstName,
        CONCAT(NTP.NtpPaternalSurname,' ', NTP.NtpMaternalSurname, ' ' , NTP.NtpName) AS NtpName,
        'PENDIENTE' AS RapStatusName,
        CAST(1 AS TINYINT) AS SecStatus,
        0 AS UsrCreateID,
        GETDATE() AS SecCreate,
        NULL AS UsrUpdateID,
        NULL AS SecUpdate
    FROM CircuitFinal CF
    INNER JOIN GenPosition GP 
        ON GP.PstID = CF.ApprovalPstID
	--INNER JOIN HmnContract CTR 
	--	ON CTR.PstID = GP.PstID AND CTR.CtrStatus = 1 AND CTR.SecStatus = 1 
		INNER JOIN HmnAgreement AGT 
		ON AGT.PstID = GP.PstID AND AGT.AgtStatus = 1 AND AGT.SecStatus = 1 
	INNER JOIN HmnWorker WKR 
		ON WKR.WkrID = AGT.WkrID
	INNER JOIN GenNaturalPerson NTP ON NTP.NtpID = WKR.NtpID
    ORDER BY RapApprovalOrd;
END
GO
-- ============================================================
-- 🔧 CONFIGURACIÓN: Crear entrada para Requerimientos de HR
-- ============================================================
-- Ejecutar esto UNA SOLA VEZ para configurar el sistema
-- TypeObject = 5 se usará en SecAlert para requerimientos de HR
-- Si el registro ya existe, no se duplicará

-- Primero, validar si existe y eliminar si es necesario
IF EXISTS (SELECT 1 FROM SecTransaction WHERE TrsID = 5)
BEGIN
    DELETE FROM SecTransaction WHERE TrsID = 5;
END

INSERT INTO SecTransaction (
    TrsID,
    TrsName,
    TrsComponentName,
    TrsTableName,
    TrsMessage,
    TrsStatusDisapproved,
    TrsStatusApproved,
    TrsColor,
    TrsAbbrTable,
    SecStatus,
    UsrCreateID
)
VALUES (
    5,
    'Aprobación de Requerimientos - Personal',
    'staffing-requirement-detail',
    'HmnStaffingRequirement',
    'Requiere de aprobacíon',
    3,
    4,
    'primary',
    'ReqP',
    1,
    1000
);
GO