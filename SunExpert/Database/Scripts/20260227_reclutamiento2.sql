USE SUNEXPERT_DEMO
GO

-- ============================================================
-- ?? MÓDULO: CONVOCATORIAS Y RECLUTAMIENTO (Profesional + Masivo)
-- Conectado a: HmnStaffingRequirement (requerimientos aprobados)
-- ============================================================

-- ============================================================
-- ?? LIMPIEZA: Quitar Foreign Keys y Tablas Existentes
-- ============================================================

-- Quitar Foreign Keys con TRY-CATCH (ignorar si no existen)
BEGIN TRY ALTER TABLE dbo.HmnCandidateInterviewResponse DROP CONSTRAINT FK_CirCprID; END TRY BEGIN CATCH END CATCH
BEGIN TRY ALTER TABLE dbo.HmnCandidateStageHistory DROP CONSTRAINT FK_CshCprID; END TRY BEGIN CATCH END CATCH
BEGIN TRY ALTER TABLE dbo.HmnCandidateProcess DROP CONSTRAINT FK_CprRprID; END TRY BEGIN CATCH END CATCH
BEGIN TRY ALTER TABLE dbo.HmnCandidateProcess DROP CONSTRAINT FK_CprPrsID; END TRY BEGIN CATCH END CATCH
BEGIN TRY ALTER TABLE dbo.HmnMassiveRecruitment DROP CONSTRAINT FK_MrcCmpID; END TRY BEGIN CATCH END CATCH
BEGIN TRY ALTER TABLE dbo.HmnRecruitmentProcess DROP CONSTRAINT FK_RprReqID; END TRY BEGIN CATCH END CATCH
BEGIN TRY ALTER TABLE dbo.HmnRecruitmentProcess DROP CONSTRAINT FK_RprParent; END TRY BEGIN CATCH END CATCH
IF EXISTS (
    SELECT 1
    FROM sys.foreign_keys
    WHERE name = 'FK_PmaMrcID'
      AND parent_object_id = OBJECT_ID('dbo.HmnPublicRecruitment')
)
BEGIN
    ALTER TABLE dbo.HmnPublicRecruitment DROP CONSTRAINT FK_PmaMrcID;
END
GO

-- Borrar tablas (en orden de dependencias)
DROP TABLE IF EXISTS dbo.HmnCandidateInterviewResponse;
DROP TABLE IF EXISTS dbo.HmnCandidateStageHistory;
DROP TABLE IF EXISTS dbo.HmnCandidateProcess;
DROP TABLE IF EXISTS dbo.HmnPublicRecruitment;
DROP TABLE IF EXISTS dbo.HmnMassiveRecruitment;
DROP TABLE IF EXISTS dbo.HmnRecruitmentProcess;
GO

-- ============================================================
-- ?? CONFIGURACIÓN: Definiciones y Parámetros
-- ============================================================
-- Def 1483: Pasos de Convocatoria Profesional (DedHelper1=Orden, DedAbreviation=Identificador)
GO
/*
IF NOT EXISTS (SELECT 1 FROM GenDefinition WHERE DefID = 1483)
BEGIN
    INSERT INTO GenDefinition (DefID, DefDescription, SecStatus, UsrCreateID)
    VALUES (1483, 'PASOS DE CONVOCATORIA DE PERSONAL', 1, 1000);
END
MERGE INTO GenDefinitionDetail AS target
USING (VALUES 
    (1483, 1, 'Publicación', 'Publication', '1', 1, 1000),
    (1483, 2, 'Filtro RH', 'FilterRH', '2', 1, 1000),
    (1483, 3, 'Preselección CV', 'Preselection', '3', 1, 1000),
    (1483, 4, 'Entrevista Preliminar', 'Interview', '4', 1, 1000),
    (1483, 5, 'Entrevista Jefe Área', 'BossInterview', '5', 1, 1000),
    (1483, 6, 'Evaluación Psicológica', 'PsychoEval', '6', 1, 1000),
    (1483, 7, 'Seleccionado Final', 'Selected', '7', 1, 1000)
) AS source (DefID, DedValue, DedDescription, DedAbreviation, DedHelper1, SecStatus, UsrCreateID)
ON target.DefID = source.DefID AND target.DedValue = source.DedValue
WHEN MATCHED THEN
    UPDATE SET 
        DedDescription = source.DedDescription,
        DedAbbreviation = source.DedAbreviation,
        DedHelper = source.DedHelper1,
        SecStatus = source.SecStatus
WHEN NOT MATCHED THEN
    INSERT (DefID, DedValue, DedDescription, DedAbbreviation, DedHelper, SecStatus, UsrCreateID)
    VALUES (source.DefID, source.DedValue, source.DedDescription, source.DedAbreviation, source.DedHelper1, source.SecStatus, source.UsrCreateID);
GO

-- Def 1521: Fuentes de Reclutamiento
IF NOT EXISTS (SELECT 1 FROM GenDefinition WHERE DefID = 1521)
BEGIN
    INSERT INTO GenDefinition (DefID, DefDescription, SecStatus, UsrCreateID)
    VALUES (1521, 'FUENTES DE RECLUTAMIENTO', 1, 1000);
END

MERGE INTO GenDefinitionDetail AS target
USING (VALUES 
    (1521, 1, 'LinkedIn', NULL, NULL, 1, 1000),
    (1521, 2, 'Computrabajo', NULL, NULL, 1, 1000),
    (1521, 3, 'Bumeran', NULL, NULL, 1, 1000),
    (1521, 4, 'Referido interno', NULL, NULL, 1, 1000),
    (1521, 5, 'Página web empresa', NULL, NULL, 1, 1000),
    (1521, 6, 'Feria laboral', NULL, NULL, 1, 1000),
    (1521, 7, 'Base de datos', NULL, NULL, 1, 1000),
    (1521, 8, 'Otro', NULL, NULL, 1, 1000)
) AS source (DefID, DedValue, DedDescription, DedAbbreviation, DedHelper, SecStatus, UsrCreateID)
ON target.DefID = source.DefID AND target.DedValue = source.DedValue
WHEN MATCHED THEN
    UPDATE SET 
        DedDescription = source.DedDescription,
        SecStatus = source.SecStatus
WHEN NOT MATCHED THEN
    INSERT (DefID, DedValue, DedDescription, SecStatus, UsrCreateID)
    VALUES (source.DefID, source.DedValue, source.DedDescription, source.SecStatus, source.UsrCreateID);
GO

-- Def 1625: Preguntas Preliminares para Entrevista
IF NOT EXISTS (SELECT 1 FROM GenDefinition WHERE DefID = 1625)
BEGIN
    INSERT INTO GenDefinition (DefID, DefDescription, SecStatus, UsrCreateID)
    VALUES (1625, 'PREGUNTAS PRELIMINARES ENTREVISTA', 1, 1000);
END

MERGE INTO GenDefinitionDetail AS target
USING (VALUES 
    (1625, 1, 'RESIDENCIA ACTUAL', 'CurrentResidence', 'text', NULL, '1', 1, 1000),
    (1625, 2, 'DISPONIBILIDAD CAMBIO DE RESIDENCIA', 'ChangeResidence', 'boolean[checkbox]', NULL, NULL, 1, 1000),
    (1625, 3, 'DISPONIBILIDAD', 'Availability', 'text', NULL, '1', 1, 1000),
    (1625, 4, 'TRABAJA ACTUALMENTE', 'Working', 'boolean[checkbox]', NULL, '1', 1, 1000),
    (1625, 5, 'EMPRESAS RESALTANTES DONDE HA LABORADO', 'ProminentCompanies', 'text', NULL, NULL, 1, 1000),
    (1625, 6, 'EXPERIENCIA (años)', 'Experience', 'number', NULL, NULL, 1, 1000),
    (1625, 7, 'CONTACTO DE REFERENCIAS', 'ReferenceContact', 'text', NULL, NULL, 1, 1000),
    (1625, 8, 'PERFIL PROFESIONAL (Grado Alcanzado)', 'ProfessionalProfile', 'text', NULL, NULL, 1, 1000),
    (1625, 9, 'CRITERIOS INDISPENSABLES', 'EssentialCriterion', 'text', NULL, NULL, 1, 1000),
    (1625, 10, 'DESCRIPCIÓN DE EXPERIENCIA', 'ExperienceDescription', 'text', NULL, NULL, 1, 1000),
    (1625, 11, 'SALARIO ACTUAL', 'CurrentSalary', 'number', NULL, '1', 1, 1000),
    (1625, 12, 'PRETENSIÓN SALARIAL', 'SalaryExpectation', 'number', NULL, '1', 1, 1000)
) AS source (DefID, DedValue, DedDescription, DedAbbreviation, DedFormat, DedHelper, DedHelper2, SecStatus, UsrCreateID)
ON target.DefID = source.DefID AND target.DedValue = source.DedValue
WHEN MATCHED THEN
    UPDATE SET 
        DedDescription = source.DedDescription,
        DedFormat = source.DedFormat,
        DedHelper = source.DedHelper,
        DedHelper2 = source.DedHelper2,
        SecStatus = source.SecStatus
WHEN NOT MATCHED THEN
    INSERT (DefID, DedValue, DedDescription, DedAbbreviation, DedFormat, DedHelper, DedHelper2, SecStatus, UsrCreateID)
    VALUES (source.DefID, source.DedValue, source.DedDescription, source.DedAbbreviation, source.DedFormat, source.DedHelper, source.DedHelper2, source.SecStatus, source.UsrCreateID);
GO
*/
GO

/*
-- Parámetro: Niveles jerárquicos para reclutamiento masivo (9 y 10)
IF NOT EXISTS (SELECT 1 FROM GenParameter WHERE PrmName = 'CodeLevelsMasiveRecruitment_RRHH')
BEGIN
    INSERT INTO GenParameter (PrmName, PrmValue, PrmDescription, SecStatus, UsrCreateID)
    VALUES ('CodeLevelsMasiveRecruitment_RRHH', '9,10', 'Niveles jerárquicos permitidos en reclutamiento masivo', 1, 1000);
END
ELSE
BEGIN
    UPDATE GenParameter
    SET PrmValue = '9,10',
        PrmDescription = 'Niveles jerárquicos permitidos en reclutamiento masivo',
        SecStatus = 1,
        UsrUpdateID = 1000,
        SecUpdate = GETDATE()
    WHERE PrmName = 'CodeLevelsMasiveRecruitment_RRHH';
END
GO
*/
-- ============================================================
-- ?? TABLAS PRINCIPALES
-- ============================================================

-- Tabla: Convocatoria Profesional (por Requerimiento)
CREATE TABLE dbo.HmnRecruitmentProcess (
    RprID INT IDENTITY(1,1) PRIMARY KEY,
    ReqID INT NOT NULL,                     -- FK a HmnStaffingRequirement (req aprobado profesional)
    RprStatus TINYINT NOT NULL,             -- Def 1614: 1=Abierto, 2=Cerrado, 0=Baja
    RprCloseDate DATETIME NULL,
    RprCancelReason VARCHAR(250) NULL,
    PstResponsibleID INT NULL,              -- Jefe de área que aprueba
    ParentRprID INT NULL,                   -- Para reapertura
    AllowReopenUntil DATETIME NULL,         -- SecCreate + 30 días
    TemplateJSON NVARCHAR(MAX) NULL,        -- Estructura columnas entrevista preliminar
    SecStatus TINYINT NOT NULL DEFAULT 1,
    UsrCreateID INT NOT NULL,
    SecCreate DATETIME NOT NULL DEFAULT GETDATE(),
    UsrUpdateID INT NULL,
    SecUpdate DATETIME NULL,
    CONSTRAINT FK_RprReqID FOREIGN KEY (ReqID) REFERENCES HmnStaffingRequirement(ReqID),
    CONSTRAINT FK_RprParent FOREIGN KEY (ParentRprID) REFERENCES HmnRecruitmentProcess(RprID)
);
GO

CREATE INDEX IX_RprReqID ON HmnRecruitmentProcess(ReqID);
CREATE INDEX IX_RprStatus ON HmnRecruitmentProcess(RprStatus);
GO

-- Tabla: Convocatoria Masiva (por Campaña)
CREATE TABLE dbo.HmnMassiveRecruitment (
    MrcID INT IDENTITY(1,1) PRIMARY KEY,
    CmpID INT NOT NULL,                     -- FK a GenCampaign
    MrcUUID UNIQUEIDENTIFIER NOT NULL,      -- UUID para link público
    MrcStatus TINYINT NOT NULL,             -- Def 1614: 1=Abierto, 2=Cerrado, 0=Baja
    MrcDescription VARCHAR(250) NULL,       -- Descripción de la convocatoria masiva
    SecStatus TINYINT NOT NULL DEFAULT 1,
    UsrCreateID INT NOT NULL,
    SecCreate DATETIME NOT NULL DEFAULT GETDATE(),
    UsrUpdateID INT NULL,
    SecUpdate DATETIME NULL,
    CONSTRAINT FK_MrcCmpID FOREIGN KEY (CmpID) REFERENCES GenCampaign(CmpID)
);
GO

CREATE INDEX IX_MrcCmpID ON HmnMassiveRecruitment(CmpID);
CREATE INDEX IX_MrcStatus ON HmnMassiveRecruitment(MrcStatus);
CREATE INDEX IX_MrcUUID ON HmnMassiveRecruitment(MrcUUID);
GO

-- Tabla: Candidatos en Convocatoria Profesional
CREATE TABLE dbo.HmnCandidateProcess (
    CprID INT IDENTITY(1,1) PRIMARY KEY,
    RprID INT NOT NULL,                     -- FK a HmnRecruitmentProcess (profesional)
    PrsID INT NOT NULL,                     -- FK a GenPerson (creado via sAddPerson)
    PstID INT NOT NULL,                     -- Puesto particular (profesional: 1 puesto)
    CurrentStageID INT NOT NULL,            -- Etapa actual (Def 1483)
    CprStatus TINYINT NOT NULL,             -- 1=Activo, 2=Rechazado, 3=Seleccionado
    CprStartDate DATETIME NULL,             -- Fecha de inicio para onboarding/bienvenida
    CprSendNotification BIT NOT NULL DEFAULT 0, -- 0=No enviado, 1=Notificación enviada
    SourceID INT NULL,                      -- Def 1521 (fuente reclutamiento)
    SourceDetail VARCHAR(100) NULL,         -- Detalle adicional ("Referido por Juan")
    FileKeyCV VARCHAR(250) NULL,            -- Referencia a GenUploadFiles para CV
    SecStatus TINYINT NOT NULL DEFAULT 1,
    UsrCreateID INT NOT NULL,
    SecCreate DATETIME NOT NULL DEFAULT GETDATE(),
    UsrUpdateID INT NULL,
    SecUpdate DATETIME NULL,
    CONSTRAINT FK_CprRprID FOREIGN KEY (RprID) REFERENCES HmnRecruitmentProcess(RprID),
    CONSTRAINT FK_CprPrsID FOREIGN KEY (PrsID) REFERENCES GenPerson(PrsID)
);
GO

IF COL_LENGTH('dbo.HmnCandidateProcess', 'CprSendNotification') IS NULL
BEGIN
    ALTER TABLE dbo.HmnCandidateProcess
    ADD CprSendNotification BIT NOT NULL CONSTRAINT DF_HmnCandidateProcess_CprSendNotification DEFAULT 0;
END
GO

CREATE INDEX IX_CprRprID ON HmnCandidateProcess(RprID);
CREATE INDEX IX_CprPrsID ON HmnCandidateProcess(PrsID);
CREATE INDEX IX_CprStatus ON HmnCandidateProcess(CprStatus);
GO

-- Tabla: Historial por Etapa del Candidato
CREATE TABLE dbo.HmnCandidateStageHistory (
    CshID INT IDENTITY(1,1) PRIMARY KEY,
    CprID INT NOT NULL,                     -- FK a HmnCandidateProcess
    StageID INT NOT NULL,                   -- Def 1483 (etapa)
    StageName VARCHAR(100) NOT NULL,        -- Nombre de etapa para histórico
    Status TINYINT NOT NULL,                -- 1=Aprobado, 2=Rechazado, 3=En proceso
    Observation VARCHAR(500) NULL,
    UsrActionID INT NOT NULL,               -- Usuario que realiza la acción
    ActionDate DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_CshCprID FOREIGN KEY (CprID) REFERENCES HmnCandidateProcess(CprID)
);
GO

CREATE INDEX IX_CshCprID ON HmnCandidateStageHistory(CprID);
CREATE INDEX IX_CshStageID ON HmnCandidateStageHistory(StageID);
GO

-- Tabla: Respuestas Entrevista Preliminar (solo profesional)
CREATE TABLE dbo.HmnCandidateInterviewResponse (
    CirID INT IDENTITY(1,1) PRIMARY KEY,
    CprID INT NOT NULL,                     -- FK a HmnCandidateProcess
    ColumnName VARCHAR(100) NOT NULL,       -- "Disponibilidad", "TrabajasActualmente", etc
    Value NVARCHAR(MAX) NULL,               -- Respuesta del candidato
    UsrInterviewerID INT NOT NULL,          -- Usuario que realiza la entrevista
    InterviewDate DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_CirCprID FOREIGN KEY (CprID) REFERENCES HmnCandidateProcess(CprID)
);
GO

CREATE INDEX IX_CirCprID ON HmnCandidateInterviewResponse(CprID);
GO

-- ============================================================
-- ?? STORED PROCEDURES - Convocatoria
-- ============================================================

-- SP: Crear convocatoria profesional desde requerimiento aprobado
CREATE OR ALTER PROCEDURE dbo.HmnRecruitmentProcess_I
    @ReqID INT,
	@RprStatus TINYINT = 1,
    @PstResponsibleID INT = NULL,
	@ParentRprID INT = NULL,
	@AllowReopenUntil DATETIME=NULL,
    @TemplateJSON NVARCHAR(MAX) = NULL,
	@RprCloseDate DATETIME = NULL,
    @UsrCreateID INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        -- Validar que el requerimiento esté aprobado y sea profesional (TypeRequirement=1)
        DECLARE @TypeRequirement TINYINT, @ReqStatus TINYINT;
        SELECT @TypeRequirement = TypeRequirement, @ReqStatus = ReqStatus
        FROM HmnStaffingRequirement
        WHERE ReqID = @ReqID AND SecStatus = 1;

        IF @TypeRequirement <> 1
        BEGIN
            RAISERROR('El requerimiento no es de tipo profesional', 16, 1);
            RETURN;
        END

        IF @ReqStatus NOT IN (4, 5)
        BEGIN
            RAISERROR('El requerimiento no está aprobado', 16, 1);
            RETURN;
        END

        -- Validar que no exista convocatoria abierta para este requerimiento
        IF EXISTS (SELECT 1 FROM HmnRecruitmentProcess WHERE ReqID = @ReqID AND RprStatus = 1 AND SecStatus = 1)
        BEGIN
            RAISERROR('Ya existe una convocatoria abierta para este requerimiento', 16, 1);
            RETURN;
        END

        SET @AllowReopenUntil = DATEADD(DAY, 30, GETDATE());

		SELECT @PstResponsibleID = ARE.PstResponsibleID FROM HmnStaffingRequirement REQ
		INNER JOIN GenArea ARE ON ARE.AreID = REQ.AreID
		WHERE ReqID = @ReqID;

        INSERT INTO HmnRecruitmentProcess (
            ReqID, RprStatus, 
            AllowReopenUntil, PstResponsibleID, TemplateJSON,
            SecStatus, UsrCreateID
        )
        VALUES (
            @ReqID, 1, 
            @AllowReopenUntil, @PstResponsibleID, @TemplateJSON,
            1, @UsrCreateID
        );

		UPDATE HmnStaffingRequirement
		SET ReqStatus = 6
		WHERE ReqID = @ReqID

        SELECT SCOPE_IDENTITY() AS RprID;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- SP: Listar convocatorias profesionales (paginado)
CREATE OR ALTER PROCEDURE dbo.HmnRecruitmentProcess_P
    @Length INT = 10,
    @Start INT = 0,
    @Column VARCHAR(32) = '',
    @Dir VARCHAR(4) = 'desc',
    @Search VARCHAR(200) = '',
    @RprStatus INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        RPR.RprID,
        RPR.ReqID,
        RPR.RprStatus,
        RPRS.DedDescription AS RprStatusName,
        RPR.SecCreate AS OpenDate,
        RPR.RprCloseDate,
        ARE.PstResponsibleID,
        PST.PstName AS PstResponsibleName,
        RPR.ParentRprID,
        RPR.AllowReopenUntil,
        REQ.ReqPstID,
        REQPST.PstName AS RequestedPosition,
        REQ.ReqQuantity,
        REQ.AreID,
        ARE.AreName,
        CMP.CmpName,
        -- Contadores
        (SELECT COUNT(*) FROM HmnCandidateProcess WHERE RprID = RPR.RprID AND SecStatus = 1) AS TotalCandidates,
        (SELECT COUNT(*) FROM HmnCandidateProcess WHERE RprID = RPR.RprID AND CprStatus = 2 AND SecStatus = 1) AS SelectedCount,
        RPR.SecStatus,
        RPR.UsrCreateID,
        USR.UsrName,
        RPR.SecCreate,
		REQ.ReqEstBudget
    INTO #RESULT
    FROM HmnRecruitmentProcess RPR
    INNER JOIN HmnStaffingRequirement REQ ON REQ.ReqID = RPR.ReqID AND REQ.TypeRequirement = 1
    LEFT JOIN GenPosition REQPST ON REQPST.PstID = REQ.ReqPstID
    LEFT JOIN GenArea ARE ON ARE.AreID = REQ.AreID
    LEFT JOIN GenCampaign CMP ON CMP.CmpID = REQ.CmpID
    LEFT JOIN GenPosition PST ON PST.PstID = ARE.PstResponsibleID
    LEFT JOIN GenDefinitionDetail RPRS ON RPRS.DedValue = RPR.RprStatus AND RPRS.DefID = 1614
    LEFT JOIN SecUser USR ON USR.UsrID = RPR.UsrCreateID
    WHERE RPR.SecStatus = 1
      AND (@RprStatus IS NULL OR RPR.RprStatus = @RprStatus)
      AND (@Search = '' OR REQPST.PstName LIKE '%' + @Search + '%' OR ARE.AreName LIKE '%' + @Search + '%');

    SELECT RecordTotal = COUNT(1) FROM #RESULT;
	
    SELECT * FROM #RESULT
    ORDER BY RprID DESC
    OFFSET @Start ROWS FETCH NEXT @Length ROWS ONLY;
END
GO

-- SP: Obtener detalle de convocatoria profesional por ID
CREATE OR ALTER PROCEDURE dbo.HmnRecruitmentProcess_ByID 
    @RprID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        RPR.*,
        RPRS.DedDescription AS RprStatusName,
        PST.PstName AS ResponsibleName,
        REQ.ReqPstID,
        REQPST.PstName AS RequestedPosition,
        REQ.ReqQuantity,
        REQ.AreID,
        ARE.AreName,
        CMP.CmpName,
        CMP.CmpBeginDate,
        CMP.CmpEndDate,
        (SELECT COUNT(*) FROM HmnCandidateProcess WHERE RprID = RPR.RprID AND SecStatus = 1) AS TotalCandidates,
        (SELECT COUNT(*) FROM HmnCandidateProcess WHERE RprID = RPR.RprID AND CprStatus = 2 AND SecStatus = 1) AS SelectedCount
    FROM HmnRecruitmentProcess RPR
    INNER JOIN HmnStaffingRequirement REQ ON REQ.ReqID = RPR.ReqID AND REQ.TypeRequirement = 1
    LEFT JOIN GenPosition REQPST ON REQPST.PstID = REQ.ReqPstID
    LEFT JOIN GenArea ARE ON ARE.AreID = REQ.AreID
    LEFT JOIN GenCampaign CMP ON CMP.CmpID = REQ.CmpID
    LEFT JOIN GenPosition PST ON PST.PstID = RPR.PstResponsibleID
    LEFT JOIN GenDefinitionDetail RPRS ON RPRS.DedValue = RPR.RprStatus AND RPRS.DefID = 1614
    WHERE RPR.RprID = @RprID;
END
GO

-- SP: Actualizar convocatoria profesional
CREATE OR ALTER PROCEDURE dbo.HmnRecruitmentProcess_U
    @RprID INT,
    @PstResponsibleID INT = NULL,
    @TemplateJSON NVARCHAR(MAX) = NULL,
    @RprStatus TINYINT = NULL,
    @RprCancelReason VARCHAR(250) = NULL,
    @UsrUpdateID INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        UPDATE HmnRecruitmentProcess
        SET PstResponsibleID = ISNULL(@PstResponsibleID, PstResponsibleID),
            TemplateJSON = ISNULL(@TemplateJSON, TemplateJSON),
            RprStatus = ISNULL(@RprStatus, RprStatus),
            RprCancelReason = @RprCancelReason,
            RprCloseDate = CASE WHEN @RprStatus IN (0, 2) THEN GETDATE() ELSE RprCloseDate END,
            UsrUpdateID = @UsrUpdateID,
            SecUpdate = GETDATE()
        WHERE RprID = @RprID;

        SELECT @RprID AS RprID;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- ============================================================
-- ?? STORED PROCEDURES - Candidatos
-- ============================================================
-- SP: Registrar candidato en convocatoria profesional
CREATE OR ALTER PROCEDURE dbo.HmnCandidateProcess_I
    @RprID INT,
    @PrsID INT,
    @PstID INT,
	@CurrentStageID INT = NULL,
	@CprStatus TINYINT = NULL,
    @SourceID INT = NULL,
    @FileKeyCV VARCHAR(250) = NULL,
    @SourceDetail VARCHAR(100) = NULL,
	@SecStatus TINYINT = 1,
    @UsrCreateID INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        -- Validar convocatoria abierta (profesional)
        DECLARE @ReqStatus INT;
        SELECT @ReqStatus = RPR.RprStatus
        FROM HmnRecruitmentProcess RPR
        WHERE RPR.RprID = @RprID AND RPR.SecStatus = 1;

        IF @ReqStatus <> 1
        BEGIN
            RAISERROR('La convocatoria no está abierta', 16, 1);
            RETURN;
        END
		SELECT @PstID = PstID FROM GenPosition 
                WHERE PstID = (
								SELECT REQ.ReqPstID FROM HmnRecruitmentProcess RPR
								INNER JOIN HmnStaffingRequirement REQ ON REQ.ReqID = RPR.ReqID
								WHERE RPR.RprID = @RprID
								);
        -- Validar que no exista duplicado: mismo candidato en mismo puesto
        IF EXISTS (
            SELECT 1 FROM HmnCandidateProcess 
            WHERE RprID = @RprID AND PrsID = @PrsID AND PstID = @PstID AND SecStatus = 1
        )
        BEGIN
            RAISERROR('El candidato ya está registrado en este cargo', 16, 1);
            RETURN;
        END

        -- Registrar en etapa 2 (Filtro RH)
        INSERT INTO HmnCandidateProcess (
            RprID, PrsID, PstID, CurrentStageID, CprStatus, 
            SourceID, SourceDetail, FileKeyCV, SecStatus, UsrCreateID
        )
        VALUES (
            @RprID, @PrsID, @PstID, 2, 1,
            @SourceID, @SourceDetail, @FileKeyCV, 1, @UsrCreateID
        );

        DECLARE @CprID INT = SCOPE_IDENTITY();

        -- Registrar en historial
        INSERT INTO HmnCandidateStageHistory (CprID, StageID, StageName, Status, UsrActionID)
        VALUES (@CprID, 2, 'Filtro RH', 3, @UsrCreateID);

        SELECT @CprID AS CprID;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- SP: Actualizar estado de candidato
CREATE OR ALTER PROCEDURE dbo.HmnCandidateProcess_UpdateStatus
    @CprID INT,
    @CprStatus TINYINT,
    @Observation VARCHAR(500) = NULL,
    @UsrUpdateID INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        -- Validar permisos si está en etapa BossInterview (5)
        DECLARE @CurrentStageID INT, @RprID INT, @PstResponsibleID INT;
        SELECT @CurrentStageID = CurrentStageID, @RprID = RprID 
        FROM HmnCandidateProcess WHERE CprID = @CprID;
        
        SELECT @PstResponsibleID = PstResponsibleID 
        FROM HmnRecruitmentProcess WHERE RprID = @RprID;

		DECLARE @PstResponsibleUser INT;

		SELECT @PstResponsibleUser = CTR.PstID FROM SecUser USR 
			INNER JOIN HmnWorker WKR ON WKR.NtpID = USR.NtpID
			INNER JOIN HmnContract CTR ON CTR.WkrID = WKR.WkrID  
			WHERE USR.UsrID = @UsrUpdateID

        IF @CurrentStageID = 5 AND @PstResponsibleUser != @PstResponsibleID
        BEGIN
            RAISERROR('Solo el jefe de área responsable puede aprobar/rechazar en esta etapa', 16, 1);
            RETURN;
        END

        UPDATE HmnCandidateProcess
        SET CprStatus = @CprStatus,
            UsrUpdateID = @UsrUpdateID,
            SecUpdate = GETDATE()
        WHERE CprID = @CprID;

        -- Registrar en historial
        DECLARE @StageName VARCHAR(100);
        SELECT @StageName = DedDescription FROM GenDefinitionDetail WHERE DefID = 1483 AND DedValue = @CurrentStageID;

        INSERT INTO HmnCandidateStageHistory (CprID, StageID, StageName, Status, Observation, UsrActionID)
        VALUES (@CprID, @CurrentStageID, @StageName, @CprStatus, @Observation, @UsrUpdateID);

        -- =====================================================
        -- NOTIFICACIONES: Cuando el jefe rechaza un candidato
        -- =====================================================
        IF @CprStatus = 0 AND @CurrentStageID = 5 -- Rechazado desde etapa BossInterview
        BEGIN
            -- Obtener información del candidato y convocatoria
            DECLARE @CandidateName VARCHAR(200), @PstName VARCHAR(100);
            DECLARE @CreatorUsrID INT, @CreatorPstID INT, @PrsID INT;
            
            SELECT @PrsID = PrsID FROM HmnCandidateProcess WHERE CprID = @CprID;
            
            SELECT @CandidateName = CONCAT(NTP.NtpPaternalSurname, ' ', NTP.NtpMaternalSurname, ' ', NTP.NtpName)
            FROM GenPerson PRS
            INNER JOIN GenNaturalPerson NTP ON NTP.PrsID = PRS.PrsID
            WHERE PRS.PrsID = @PrsID;
            
            -- Obtener creador de la convocatoria
            SELECT @CreatorUsrID = UsrCreateID
            FROM HmnRecruitmentProcess WHERE RprID = @RprID;
            
            -- Obtener cargo del creador
            SELECT @CreatorPstID = CTR.PstID
            FROM dbo.SecUser SU
            INNER JOIN dbo.HmnWorker WKR ON WKR.NtpID = SU.NtpID
            INNER JOIN dbo.HmnContract CTR ON CTR.WkrID = WKR.WkrID AND CTR.CtrStatus = 1 AND CTR.SecStatus = 1
            WHERE SU.UsrID = @CreatorUsrID AND SU.SecStatus = 1;

            -- Obtener nombre del puesto
            SELECT @PstName = PstName FROM GenPosition 
            WHERE PstID = (SELECT PstID FROM HmnCandidateProcess WHERE CprID = @CprID);

            IF @CreatorUsrID IS NOT NULL
            BEGIN
                DECLARE @AleID INT;
                DECLARE @tableAlert VARCHAR(50) = 'SecAlert';
                
                EXEC GenNumeration_Correlative @AleID OUTPUT, @tableAlert;
                IF @AleID IS NULL
                BEGIN
                    RAISERROR('Error generando correlativo para alerta', 16, 1);
                    RETURN;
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
                    'Candidato Rechazado',
                    CONCAT('El jefe de área ha rechazado al candidato ', @CandidateName, ' para el puesto de ', @PstName),
                    @CreatorUsrID,
                    @CreatorPstID,
                    @UsrUpdateID,
                    @CprID,
                    6, -- TypeObject para convocatorias
                    'error',
                    1,
                    1
                );
            END
        END

        SELECT @CprID AS CprID;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- SP: Avanzar candidato a siguiente etapa
CREATE OR ALTER PROCEDURE dbo.HmnCandidateProcess_AdvanceStage
    @CprID INT,
    @NextStageID INT,
    @Observation VARCHAR(500) = NULL,
    @UsrUpdateID INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        -- Validar permisos si está en etapa BossInterview (5) o si va hacia etapa BossInterview
        DECLARE @CurrentStageID INT, @RprID INT, @PstResponsibleID INT;
        SELECT @CurrentStageID = CurrentStageID, @RprID = RprID 
        FROM HmnCandidateProcess WHERE CprID = @CprID;
        
        SELECT @PstResponsibleID = PstResponsibleID 
        FROM HmnRecruitmentProcess WHERE RprID = @RprID;
		DECLARE @PstResponsibleUser INT;

		SELECT @PstResponsibleUser = CTR.PstID FROM SecUser USR 
			INNER JOIN HmnWorker WKR ON WKR.NtpID = USR.NtpID
			INNER JOIN HmnContract CTR ON CTR.WkrID = WKR.WkrID  
			WHERE USR.UsrID = @UsrUpdateID
        -- Si está en etapa 5 (BossInterview) o si va a etapa 6 (PsychoEval) desde etapa 5
        -- Solo el jefe puede aprobar/devolver
        IF (@CurrentStageID = 5 OR (@CurrentStageID = 5 AND @NextStageID = 6)) 
           AND  @PstResponsibleUser!= @PstResponsibleID
        BEGIN
            RAISERROR('Solo el jefe de área responsable puede avanzar desde esta etapa', 16, 1);
            RETURN;
        END

        UPDATE HmnCandidateProcess
        SET CurrentStageID = @NextStageID,
            UsrUpdateID = @UsrUpdateID,
            SecUpdate = GETDATE()
        WHERE CprID = @CprID;

        -- Registrar en historial
        DECLARE @StageName VARCHAR(100);
        SELECT @StageName = DedDescription FROM GenDefinitionDetail WHERE DefID = 1483 AND DedValue = @NextStageID;

        INSERT INTO HmnCandidateStageHistory (CprID, StageID, StageName, Status, Observation, UsrActionID)
        VALUES (@CprID, @NextStageID, @StageName, 3, @Observation, @UsrUpdateID); -- Status 3 = En proceso

        -- =====================================================
        -- NOTIFICACIONES
        -- =====================================================
        
        -- 1️⃣ NOTIFICAR AL JEFE: Cuando avanza de etapa 4 (Interview) a 5 (BossInterview)
        -- Significa que el candidato respondió las preguntas preliminares
        IF @CurrentStageID = 4 AND @NextStageID = 5
        BEGIN
            -- Obtener información del candidato
            DECLARE @CandidateName VARCHAR(200), @PrsID INT;
            SELECT @PrsID = PrsID FROM HmnCandidateProcess WHERE CprID = @CprID;
            
            SELECT @CandidateName = CONCAT(NTP.NtpPaternalSurname, ' ', NTP.NtpMaternalSurname, ' ', NTP.NtpName)
            FROM GenPerson PRS
            INNER JOIN GenNaturalPerson NTP ON NTP.PrsID = PRS.PrsID
            WHERE PRS.PrsID = @PrsID;

            -- Obtener el UsrID del jefe responsable desde su cargo
            DECLARE @BossUsrID INT;
            SELECT @BossUsrID = SU.UsrID
            FROM dbo.HmnContract CTR
            INNER JOIN dbo.HmnWorker WKR ON WKR.WkrID = CTR.WkrID
            INNER JOIN dbo.SecUser SU ON SU.NtpID = WKR.NtpID
            WHERE CTR.PstID = @PstResponsibleID 
              AND CTR.CtrStatus = 1 
              AND CTR.SecStatus = 1
              AND SU.SecStatus = 1;

            IF @BossUsrID IS NOT NULL
            BEGIN
                DECLARE @AleID1 INT;
                DECLARE @tableAlert1 VARCHAR(50) = 'SecAlert';
                
                EXEC GenNumeration_Correlative @AleID1 OUTPUT, @tableAlert1;
                IF @AleID1 IS NULL
                BEGIN
                    RAISERROR('Error generando correlativo para alerta', 16, 1);
                    RETURN;
                END

                -- Obtener nombre del puesto
                DECLARE @PstName1 VARCHAR(100);
                SELECT @PstName1 = PstName FROM GenPosition 
                WHERE PstID = (SELECT PstID FROM HmnCandidateProcess WHERE CprID = @CprID);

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
                    @AleID1,
                    'Candidato para Evaluación',
                    CONCAT('El candidato ', @CandidateName, ' ha completado las preguntas preliminares para el puesto de ', @PstName1, ' y requiere tu evaluación'),
                    @BossUsrID,
                    @PstResponsibleID,
                    @UsrUpdateID,
                    @RprID,
                    6, -- TypeObject para aprobación de candidatos
                    'primary',
                    1,
                    1
                );
            END
        END

        -- 2️⃣ NOTIFICAR AL CREADOR: Cuando el jefe acepta (avanza de etapa 5 a 6)
        IF @CurrentStageID = 5 AND @NextStageID = 6
        BEGIN
            -- Obtener información del candidato
            DECLARE @CandidateName2 VARCHAR(200), @PrsID2 INT;
            SELECT @PrsID2 = PrsID FROM HmnCandidateProcess WHERE CprID = @CprID;
            
            SELECT @CandidateName2 = CONCAT(NTP.NtpPaternalSurname, ' ', NTP.NtpMaternalSurname, ' ', NTP.NtpName)
            FROM GenPerson PRS
            INNER JOIN GenNaturalPerson NTP ON NTP.PrsID = PRS.PrsID
            WHERE PRS.PrsID = @PrsID2;

            -- Obtener creador de la convocatoria
            DECLARE @CreatorUsrID INT, @CreatorPstID INT;
            SELECT @CreatorUsrID = UsrCreateID
            FROM HmnRecruitmentProcess WHERE RprID = @RprID;
            
            -- Obtener cargo del creador
            SELECT @CreatorPstID = CTR.PstID
            FROM dbo.SecUser SU
            INNER JOIN dbo.HmnWorker WKR ON WKR.NtpID = SU.NtpID
            INNER JOIN dbo.HmnContract CTR ON CTR.WkrID = WKR.WkrID AND CTR.CtrStatus = 1 AND CTR.SecStatus = 1
            WHERE SU.UsrID = @CreatorUsrID AND SU.SecStatus = 1;

            IF @CreatorUsrID IS NOT NULL
            BEGIN
                DECLARE @AleID2 INT;
                DECLARE @tableAlert2 VARCHAR(50) = 'SecAlert';
                
                EXEC GenNumeration_Correlative @AleID2 OUTPUT, @tableAlert2;
                IF @AleID2 IS NULL
                BEGIN
                    RAISERROR('Error generando correlativo para alerta', 16, 1);
                    RETURN;
                END

                -- Obtener nombre del puesto
                DECLARE @PstName2 VARCHAR(100);
                SELECT @PstName2 = PstName FROM GenPosition 
                WHERE PstID = (SELECT PstID FROM HmnCandidateProcess WHERE CprID = @CprID);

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
                    @AleID2,
                    'Candidato Aceptado por Jefe',
                    CONCAT('El jefe de área ha aceptado al candidato ', @CandidateName2, ' para el puesto de ', @PstName2),
                    @CreatorUsrID,
                    @CreatorPstID,
                    @UsrUpdateID,
                    @CprID,
                    5, -- TypeObject para convocatorias
                    'success',
                    1,
                    1
                );
            END
        END

        SELECT @CprID AS CprID;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- SP: Listar candidatos por convocatoria
CREATE OR ALTER PROCEDURE dbo.HmnCandidateProcess_ByRprID
    @RprID INT,
    @CurrentStageID INT = NULL,
    @CprStatus INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        CPR.*,
        PRS.PrsDocumentNumber,
        NTP.NtpName,
        NTP.NtpPaternalSurname,
        NTP.NtpMaternalSurname,
        CONCAT(NTP.NtpPaternalSurname, ' ', NTP.NtpMaternalSurname, ' ', NTP.NtpName) AS FullName,
        NTP.NtpBirthDate,
        NTP.TypeSex,
        PST.PstName AS PositionName,
        STAGE.DedDescription AS CurrentStageName,
        STATUS.DedDescription AS CprStatusName,
        SOURCE.DedDescription AS SourceName,
		CASE 
			WHEN CHARINDEX('@', EMAIL.PemEmail) > 0 
			THEN CONCAT(SUBSTRING(EMAIL.PemEmail, 1, CHARINDEX('@', EMAIL.PemEmail) - 1),ISNULL(DOM.DedDescription,'@gmail.com'))
			ELSE CONCAT(EMAIL.PemEmail,ISNULL(DOM.DedDescription,'@gmail.com')) -- Si no hay @, te da el valor original y no truena
		END AS PemEmail,
        PHONE.PpnNumberPhone
    FROM HmnCandidateProcess CPR
    INNER JOIN GenPerson PRS ON PRS.PrsID = CPR.PrsID
    LEFT JOIN GenNaturalPerson NTP ON NTP.PrsID = PRS.PrsID
    LEFT JOIN GenPosition PST ON PST.PstID = CPR.PstID
    LEFT JOIN GenDefinitionDetail STAGE ON STAGE.DefID = 1483 AND STAGE.DedValue = CPR.CurrentStageID
    LEFT JOIN GenDefinitionDetail STATUS ON STATUS.DefID = 1054 AND STATUS.DedValue = CPR.CprStatus
    LEFT JOIN GenDefinitionDetail SOURCE ON SOURCE.DefID = 1521 AND SOURCE.DedValue = CPR.SourceID
    LEFT JOIN GenPersonEmail EMAIL ON EMAIL.PrsID = PRS.PrsID AND EMAIL.PemIsDefault = 1
	LEFT JOIN GenDefinitionDetail DOM ON EMAIL.TypeDomainEmail = DOM.DedValue AND DOM.DefID = 1518
    LEFT JOIN GenPersonTelephone PHONE ON PHONE.PrsID = PRS.PrsID AND PHONE.PpnIsDefault = 1
    WHERE CPR.RprID = @RprID
      AND CPR.SecStatus = 1
      AND (@CurrentStageID IS NULL OR CPR.CurrentStageID = @CurrentStageID)
      AND (@CprStatus IS NULL OR CPR.CprStatus = @CprStatus)
    ORDER BY CPR.SecCreate DESC;
END
GO

-- SP: Guardar fecha de inicio para candidato seleccionado final
CREATE OR ALTER PROCEDURE dbo.HmnCandidateProcess_SetStartDate
    @CprID INT,
    @CprStartDate DATETIME,
    @UsrUpdateID INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF NOT EXISTS (
            SELECT 1
            FROM HmnCandidateProcess
            WHERE CprID = @CprID
              AND SecStatus = 1
        )
        BEGIN
            RAISERROR('El candidato no existe o está inactivo', 16, 1);
            RETURN;
        END

        UPDATE HmnCandidateProcess
        SET CprStartDate = @CprStartDate,
            UsrUpdateID = @UsrUpdateID,
            SecUpdate = GETDATE()
        WHERE CprID = @CprID
          AND SecStatus = 1;

        SELECT @CprID AS CprID --, @CprStartDate AS CprStartDate;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- SP: Obtener datos para documento/correo de bienvenida
CREATE OR ALTER PROCEDURE dbo.HmnCandidateProcess_WelcomeData
    @CprID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        CPR.CprID,
        CPR.RprID,
        CPR.PrsID,
        CPR.PstID,
        CPR.CurrentStageID,
        CPR.CprStatus,
        CPR.CprStartDate,
        CPR.CprSendNotification,
        CONCAT(NTP.NtpPaternalSurname, ' ', NTP.NtpMaternalSurname, ' ', NTP.NtpName) AS FullName,
        NTP.NtpName,
		PST.PstName AS PositionName,
        EMAIL.PemEmail,
        REQ.ReqID,
        REQ.AreID,
        ARE.AreName,
        RPR.UsrCreateID AS RecruitmentOwnerUsrID
    FROM HmnCandidateProcess CPR
    INNER JOIN HmnRecruitmentProcess RPR ON RPR.RprID = CPR.RprID
    INNER JOIN HmnStaffingRequirement REQ ON REQ.ReqID = RPR.ReqID
    LEFT JOIN GenArea ARE ON ARE.AreID = REQ.AreID
    INNER JOIN GenPerson PRS ON PRS.PrsID = CPR.PrsID
    LEFT JOIN GenNaturalPerson NTP ON NTP.PrsID = PRS.PrsID
    LEFT JOIN GenPosition PST ON PST.PstID = CPR.PstID
    LEFT JOIN GenPersonEmail EMAIL ON EMAIL.PrsID = PRS.PrsID AND EMAIL.PemIsDefault = 1
    WHERE CPR.CprID = @CprID
      AND CPR.SecStatus = 1;
END
GO

CREATE OR ALTER PROCEDURE dbo.HmnCandidateProcess_SetNotificationSent
    @CprID INT,
    @CprSendNotification BIT,
    @UsrUpdateID INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF NOT EXISTS (
            SELECT 1
            FROM HmnCandidateProcess
            WHERE CprID = @CprID
              AND SecStatus = 1
        )
        BEGIN
            RAISERROR('El candidato no existe o está inactivo', 16, 1);
            RETURN;
        END

        UPDATE HmnCandidateProcess
        SET CprSendNotification = @CprSendNotification,
            UsrUpdateID = @UsrUpdateID,
            SecUpdate = GETDATE()
        WHERE CprID = @CprID
          AND SecStatus = 1;

        SELECT @CprID AS CprID--, @CprSendNotification AS CprSendNotification;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- SP: Obtener cargos disponibles para masivo (niveles 9-10 de requerimientos aprobados)
CREATE OR ALTER PROCEDURE dbo.HmnMassiveRecruitment_GetAvailablePositions
    @CmpID INT
AS
BEGIN
    SET NOCOUNT ON;

    -- Obtener CmpID y validar convocatoria masiva abierta
    DECLARE @MrcStatus TINYINT;
    SELECT @CmpID = CmpID, @MrcStatus = MrcStatus
    FROM HmnMassiveRecruitment
    WHERE CmpID = @CmpID AND SecStatus = 1;

    IF @CmpID IS NULL OR @MrcStatus <> 1
    BEGIN
        RAISERROR('La convocatoria masiva no está abierta', 16, 1);
        RETURN;
    END

    -- Obtener niveles permitidos desde parámetro
    DECLARE @Levels VARCHAR(50);
    SELECT @Levels = PrmValue FROM GenParameter WHERE PrmName = 'CodeLevelsMasiveRecruitment_RRHH';
	
    -- Retornar cargos de requerimientos masivos aprobados de esta campaña
    SELECT DISTINCT
        PST.PstID,
        PST.PstName,
        PST.HlvID,
        HLV.HlvName,
        --COUNT(*) OVER (PARTITION BY PST.PstID) AS TotalVacancies
        REQ.ReqQuantity AS TotalVacancies
    FROM HmnStaffingRequirement REQ
    INNER JOIN GenPosition PST ON PST.PstID = REQ.ReqPstID
    INNER JOIN HmnHierarchicalLevel HLV ON HLV.HlvID = PST.HlvID
    WHERE REQ.CmpID = @CmpID
      AND REQ.TypeRequirement = 2
      AND REQ.SecStatus = 1
      AND REQ.ReqStatus IN (4, 5)
      AND HLV.HlvCode IN (SELECT TRIM(value) FROM STRING_SPLIT(@Levels, ','))
    ORDER BY PST.PstName;
END
GO

-- ============================================================
-- ?? STORED PROCEDURES - Entrevista Preliminar
-- ============================================================

-- SP: Guardar respuestas de entrevista preliminar
CREATE OR ALTER PROCEDURE dbo.HmnCandidateInterviewResponse_Save
    @CprID INT,
    @ResponsesJSON NVARCHAR(MAX), -- [{"ColumnName":"Disponibilidad","Value":"Inmediata"}]
    @UsrInterviewerID INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        -- Eliminar respuestas previas
        DELETE FROM HmnCandidateInterviewResponse WHERE CprID = @CprID;

        -- Insertar nuevas respuestas
        INSERT INTO HmnCandidateInterviewResponse (CprID, ColumnName, Value, UsrInterviewerID)
        SELECT 
            @CprID,
            JSON_VALUE(value, '$.ColumnName'),
            JSON_VALUE(value, '$.Value'),
            @UsrInterviewerID
        FROM OPENJSON(@ResponsesJSON);

        SELECT @CprID AS CprID;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- SP: Obtener respuestas de entrevista
CREATE OR ALTER PROCEDURE dbo.HmnCandidateInterviewResponse_ByCprID
    @CprID INT
AS
BEGIN
    SET NOCOUNT ON;
	DECLARE @DefQuestionPre INT;
    SELECT @DefQuestionPre = CAST(PrmValue AS INT) FROM GenParameter WHERE PrmName = 'QuestionsPreliminar_RRHH';
    SELECT
        CIR.CirID,
        CIR.CprID,
        GDD1.DedDescription AS ColumnName,
        -- ✅ Si es tipo def, obtener el nombre de la definición; si no, mostrar el valor original
        ISNULL(GDD2.DedDescription, CIR.Value) AS Value,
        CIR.UsrInterviewerID,
        USR.UsrName AS InterviewerName,
        CIR.InterviewDate,
        -- ✅ Campos adicionales para debugging/control
        GDD1.DedDescription AS QuestionDescription,
        GDD1.DedFormat AS QuestionFormat
    FROM HmnCandidateInterviewResponse CIR
    LEFT JOIN SecUser USR ON USR.UsrID = CIR.UsrInterviewerID
    -- ✅ JOIN con preguntas (DefID 1625) para obtener el formato y helper
    LEFT JOIN GenDefinitionDetail GDD1 
        ON GDD1.DefID = @DefQuestionPre 
        AND TRY_CAST(GDD1.DedValue AS VARCHAR(100)) = CIR.ColumnName
    -- ✅ JOIN con valores de definición (si la pregunta es tipo 'def')
    LEFT JOIN GenDefinitionDetail GDD2 
        ON GDD2.DefID = TRY_CAST(GDD1.DedHelper AS INT)
        AND TRY_CAST(GDD2.DedValue AS VARCHAR(100)) = CIR.Value
        AND GDD1.DedFormat = 'def'
    WHERE CIR.CprID = @CprID
    ORDER BY CIR.InterviewDate DESC;
END
GO

-- SP: Obtener preguntas preliminares configuradas para una convocatoria
CREATE OR ALTER PROCEDURE dbo.HmnCandidateProcess_GetInterviewQuestions
    @RprID INT
AS
BEGIN
    SET NOCOUNT ON;
    
	DECLARE @DefQuestionPre INT;
    SELECT @DefQuestionPre = CAST(PrmValue AS INT) FROM GenParameter WHERE PrmName = 'QuestionsPreliminar_RRHH';
    DECLARE @TemplateJSON NVARCHAR(MAX);
    DECLARE @Clean NVARCHAR(MAX);
    
    SELECT @TemplateJSON = TemplateJSON
    FROM HmnRecruitmentProcess
    WHERE RprID = @RprID;
    
    IF @TemplateJSON IS NULL
    BEGIN
        SELECT *
        FROM GenDefinitionDetail
        WHERE DefID = @DefQuestionPre
        ORDER BY DedValue;
        RETURN;
    END

    -- quitar comillas externas
    SET @Clean = SUBSTRING(@TemplateJSON, 3, LEN(@TemplateJSON) - 4);

    SELECT GDD.*
    FROM GenDefinitionDetail GDD
    WHERE GDD.DefID = @DefQuestionPre
    AND GDD.DedValue IN (
        SELECT TRY_CAST(value AS INT)
        FROM STRING_SPLIT(@Clean, ',')
        WHERE TRY_CAST(value AS INT) IS NOT NULL
    )
    ORDER BY GDD.DedValue;

END
GO

-- ============================================================
-- ?? STORED PROCEDURES - Aprobaciones de Candidatos (Etapa 5)
-- ============================================================

-- SP: Obtener candidatos en etapa 5 (BossInterview) con sus respuestas para aprobación
CREATE OR ALTER PROCEDURE dbo.HmnCandidateProcess_BossApprovalList
    @RprID INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @DefQuestionPre INT,
            @TemplateJSON NVARCHAR(MAX),
            @cols NVARCHAR(MAX),
            @sql NVARCHAR(MAX);

    -- Obtener definición de preguntas
    SELECT @DefQuestionPre = CAST(PrmValue AS INT)
    FROM GenParameter
    WHERE PrmName = 'QuestionsPreliminar_RRHH';

    -- Obtener JSON
    SELECT @TemplateJSON = TemplateJSON
    FROM HmnRecruitmentProcess
    WHERE RprID = @RprID;

    -- Si viene como string JSON → convertirlo bien
    IF ISJSON(@TemplateJSON) = 0 
	BEGIN 
		SET @TemplateJSON = REPLACE(@TemplateJSON,'"','');
	END 

    ---------------------------------------------------------
    -- Obtener columnas dinámicas
    ---------------------------------------------------------
    SELECT @cols = STRING_AGG(QUOTENAME(GDD.DedAbbreviation), ',')
    FROM GenDefinitionDetail GDD
    WHERE GDD.DefID = @DefQuestionPre;

	DECLARE @colsSelect NVARCHAR(MAX);

	SELECT @colsSelect = STRING_AGG(
		'ISNULL(' + QUOTENAME(GDD.DedAbbreviation) + ', ''NO APLICA'') AS ' 
		+ QUOTENAME(GDD.DedAbbreviation)
	, ',')
	FROM GenDefinitionDetail GDD
	WHERE GDD.DefID = @DefQuestionPre;

    ---------------------------------------------------------
    -- SQL dinámico
    ---------------------------------------------------------
    SET @sql = '
    SELECT 
        ROW_NUMBER() OVER (ORDER BY CPR.CprID) AS N,
        PRS.PrsDocumentNumber AS PrsDocumentNumber,
        CONCAT(NTP.NtpPaternalSurname, '' '',
               NTP.NtpMaternalSurname, '' '',
               NTP.NtpName) AS CandidateName,
        CAST(DATEDIFF(YEAR, NTP.NtpBirthDate, GETDATE()) AS TINYINT) AS Age,
        ' + @colsSelect + '
    FROM
    (
        SELECT
            CPR.CprID,
            PRS.PrsDocumentNumber,
            NTP.NtpPaternalSurname,
            NTP.NtpMaternalSurname,
            NTP.NtpName,
            NTP.NtpBirthDate,
            GDD1.DedAbbreviation AS Question,
            ISNULL(GDD2.DedDescription, CIR.Value) AS Answer
        FROM HmnCandidateProcess CPR
        INNER JOIN GenPerson PRS ON PRS.PrsID = CPR.PrsID
        LEFT JOIN GenNaturalPerson NTP ON NTP.PrsID = PRS.PrsID
        LEFT JOIN HmnCandidateInterviewResponse CIR ON CIR.CprID = CPR.CprID
        LEFT JOIN GenDefinitionDetail GDD1
            ON GDD1.DefID = ' + CAST(@DefQuestionPre AS VARCHAR) + '
            AND TRY_CAST(GDD1.DedValue AS VARCHAR(100)) = CIR.ColumnName
        LEFT JOIN GenDefinitionDetail GDD2
            ON GDD2.DefID = TRY_CAST(GDD1.DedHelper AS INT)
            AND TRY_CAST(GDD2.DedValue AS VARCHAR(100)) = CIR.Value
            AND GDD1.DedFormat = ''def''
        WHERE CPR.RprID = ' + CAST(@RprID AS VARCHAR) + '
        AND CPR.CurrentStageID = 5
        AND CPR.SecStatus = 1
    ) AS SourceTable
    PIVOT
    (
        MAX(Answer)
        FOR Question IN (' + @cols + ')
    ) AS PivotTable
    INNER JOIN HmnCandidateProcess CPR ON CPR.CprID = PivotTable.CprID
    INNER JOIN GenPerson PRS ON PRS.PrsID = CPR.PrsID
    LEFT JOIN GenNaturalPerson NTP ON NTP.PrsID = PRS.PrsID
    ORDER BY CPR.CprID;
    ';

    EXEC sp_executesql @sql;
END
GO

-- ============================================================
-- ?? STORED PROCEDURES - Convocatorias Masivas
-- ============================================================

-- SP: Crear convocatoria masiva para campaña (validar que exista req masivo aprobado)
CREATE OR ALTER PROCEDURE dbo.HmnMassiveRecruitment_I
    @CmpID INT,
	@MrcUUID UNIQUEIDENTIFIER = NULL,
	@MrcStatus TINYINT = NULL,
    @MrcDescription VARCHAR(250) = NULL,
    @UsrCreateID INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        -- Validar que exista al menos un requerimiento masivo aprobado en la campaña
        IF NOT EXISTS (
            SELECT 1 FROM HmnStaffingRequirement
            WHERE CmpID = @CmpID 
              AND TypeRequirement = 2 
              AND ReqStatus IN (4, 5)
              AND SecStatus = 1
        )
        BEGIN
            RAISERROR('No hay requerimientos masivos aprobados en esta campaña', 16, 1);
            RETURN;
        END

        -- Validar que no exista otra convocatoria masiva abierta para esta campaña
        IF EXISTS (
            SELECT 1 FROM HmnMassiveRecruitment 
            WHERE CmpID = @CmpID AND MrcStatus = 1 AND SecStatus = 1
        )
        BEGIN
            RAISERROR('Ya existe una convocatoria masiva abierta para esta campaña', 16, 1);
            RETURN;
        END

        --DECLARE @NewMrcUUID UNIQUEIDENTIFIER = NEWID();
		--SET @MrcUUID = @NewMrcUUID;

        INSERT INTO HmnMassiveRecruitment (
            CmpID, MrcUUID, MrcStatus, MrcDescription,
            SecStatus, UsrCreateID
        )
        VALUES (
            @CmpID, @MrcUUID, 1, @MrcDescription,
            1, @UsrCreateID
        );

        SELECT SCOPE_IDENTITY() AS MrcID, @MrcUUID AS MrcUUID;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- SP: Obtener convocatoria masiva por UUID (para link público)
CREATE OR ALTER PROCEDURE dbo.HmnMassiveRecruitment_ByUUID 
    @MrcUUID UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        MRC.MrcID,
        MRC.CmpID,
        CAST(MRC.MrcUUID AS VARCHAR(MAX)) AS MrcUUID ,
        MRC.MrcStatus,
        MRC.MrcDescription,
        CMP.CmpName,
        CMP.CmpBeginDate,
        CMP.CmpEndDate,
        -- Validar que está dentro de vigencia
        CAST(CASE WHEN CMP.CmpEndDate >= CAST(GETDATE() AS DATE) THEN 1 ELSE 0 END AS BIT) AS IsActive
    FROM HmnMassiveRecruitment MRC
    INNER JOIN GenCampaign CMP ON CMP.CmpID = MRC.CmpID
    WHERE MRC.MrcUUID = @MrcUUID 
      AND MRC.SecStatus = 1;
END
GO

CREATE OR ALTER PROCEDURE dbo.HmnMassiveRecruitment_P
    @Length  INT          = 10,
    @Start   INT          = 0,
    @Column  VARCHAR(32)  = '',
    @Dir     VARCHAR(4)   = 'desc',
    @Search  VARCHAR(200) = ''
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        MRC.MrcID,
        MRC.CmpID,
        CAST(MRC.MrcUUID AS VARCHAR(MAX)) AS MrcUUID,
        MRC.MrcStatus,
        MRC.MrcDescription,
        MRC.UsrCreateID,
        MRC.SecCreate,
        MRC.UsrUpdateID,
        MRC.SecUpdate,
        CMP.CmpName,
        CMP.CmpEndDate,
        CAST(CASE WHEN CMP.CmpEndDate >= CAST(GETDATE() AS DATE) THEN 1 ELSE 0 END AS BIT) AS IsActive,
        CASE MRC.MrcStatus
            WHEN 1 THEN 'Abierta'
            WHEN 2 THEN 'Cerrada'
            ELSE 'Desconocida'
        END AS MrcStatusName
    INTO #RESULT
    FROM dbo.HmnMassiveRecruitment MRC
    INNER JOIN dbo.GenCampaign CMP ON CMP.CmpID = MRC.CmpID
    WHERE MRC.SecStatus = 1
      AND (
          @Search = ''
          OR CMP.CmpName LIKE '%' + @Search + '%'
          OR MRC.MrcDescription LIKE '%' + @Search + '%'
          OR CAST(MRC.MrcUUID AS VARCHAR(MAX)) LIKE '%' + @Search + '%'
      );

    SELECT RecordTotal = COUNT(1) FROM #RESULT;

    SELECT * FROM #RESULT
    ORDER BY MrcID DESC
    OFFSET @Start ROWS FETCH NEXT @Length ROWS ONLY;
END
GO

CREATE OR ALTER PROCEDURE dbo.HmnCandidateProcess_BossApprovalListByResponsible
    --DECLARE
	@PstResponsibleID INT = NULL,
    @IsAdmin BIT = 0
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @DefQuestionPre INT,
            @cols NVARCHAR(MAX),
            @sql NVARCHAR(MAX);

    SELECT @DefQuestionPre = CAST(PrmValue AS INT)
    FROM GenParameter
    WHERE PrmName = 'QuestionsPreliminar_RRHH';

    SELECT @cols = STRING_AGG(QUOTENAME(GDD.DedAbbreviation), ',')
    FROM GenDefinitionDetail GDD
    WHERE GDD.DefID = @DefQuestionPre;

    DECLARE @colsSelect NVARCHAR(MAX);

    SELECT @colsSelect = STRING_AGG(
        'ISNULL(' + QUOTENAME(GDD.DedAbbreviation) + ', ''NO APLICA'') AS '
        + QUOTENAME(GDD.DedAbbreviation)
    , ',')
    FROM GenDefinitionDetail GDD
    WHERE GDD.DefID = @DefQuestionPre;

    SET @sql = '
		SELECT 
			PivotTable.CprID,
			CPR.RprID,
			CPR.FileKeyCV,
			APPLYPST.PstName AS AppliedPosition,
			ARE.AreName AS AreaName,
			-- Determinamos el responsable final (RPR o Area)
			ISNULL(RPR.PstResponsibleID, ARE.PstResponsibleID) AS PstResponsibleID,
			RESPPST.PstName AS ResponsiblePosition,
			PRS.PrsDocumentNumber AS PrsDocumentNumber,
			CONCAT(NTP.NtpPaternalSurname, '' '', NTP.NtpMaternalSurname, '' '', NTP.NtpName) AS CandidateName,
			CAST(DATEDIFF(YEAR, NTP.NtpBirthDate, GETDATE()) AS TINYINT) AS Age,
			' + @colsSelect + '
		FROM 
		(
			SELECT 
				CPR.CprID,
				GDD1.DedAbbreviation AS Question,
				ISNULL(GDD2.DedDescription, CIR.Value) AS Answer
			FROM HmnCandidateProcess CPR
			INNER JOIN HmnRecruitmentProcess RPR ON RPR.RprID = CPR.RprID
			INNER JOIN HmnStaffingRequirement REQ ON REQ.ReqID = RPR.ReqID
			LEFT JOIN GenArea ARE ON ARE.AreID = REQ.AreID
			LEFT JOIN HmnCandidateInterviewResponse CIR ON CIR.CprID = CPR.CprID
			LEFT JOIN GenDefinitionDetail GDD1 
				ON GDD1.DefID = ' + CAST(@DefQuestionPre AS VARCHAR) + ' 
				AND TRY_CAST(GDD1.DedValue AS VARCHAR(100)) = CIR.ColumnName
			LEFT JOIN GenDefinitionDetail GDD2 
				ON GDD2.DefID = TRY_CAST(GDD1.DedHelper AS INT) 
				AND TRY_CAST(GDD2.DedValue AS VARCHAR(100)) = CIR.Value 
				AND GDD1.DedFormat = ''def''
			WHERE CPR.CurrentStageID = 5 
			  AND CPR.CprStatus = 1 
			  AND CPR.SecStatus = 1
			  AND (
				  @IsAdmin = 1 
				  OR ISNULL(RPR.PstResponsibleID, ARE.PstResponsibleID) = @PstResponsibleID
			  )
		) AS SourceTable
		PIVOT 
		(
			MAX(Answer)
			FOR Question IN (' + @cols + ')
		) AS PivotTable
		INNER JOIN HmnCandidateProcess CPR ON CPR.CprID = PivotTable.CprID
		INNER JOIN HmnRecruitmentProcess RPR ON RPR.RprID = CPR.RprID
		INNER JOIN HmnStaffingRequirement REQ ON REQ.ReqID = RPR.ReqID
		LEFT JOIN GenArea ARE ON ARE.AreID = REQ.AreID
		LEFT JOIN GenPosition APPLYPST ON APPLYPST.PstID = CPR.PstID
		-- El nombre del puesto responsable basado en la misma lógica
		LEFT JOIN GenPosition RESPPST ON RESPPST.PstID = ISNULL(RPR.PstResponsibleID, ARE.PstResponsibleID)
		INNER JOIN GenPerson PRS ON PRS.PrsID = CPR.PrsID
		LEFT JOIN GenNaturalPerson NTP ON NTP.PrsID = PRS.PrsID
		ORDER BY CPR.CprID DESC;
		';

    EXEC sp_executesql
        @sql,
        N'@PstResponsibleID INT, @IsAdmin BIT',
        @PstResponsibleID = @PstResponsibleID,
        @IsAdmin = @IsAdmin;
END
GO
-- ============================================================
-- 🔧 CONFIGURACIÓN: Crear entrada para Aprobaciones de Candidatos
-- ============================================================
-- TypeObject = 6 se usará en SecAlert para aprobaciones de candidatos en etapa 5

-- Primero, validar si existe y eliminar si es necesario
IF EXISTS (SELECT 1 FROM SecTransaction WHERE TrsID = 6)
BEGIN
    DELETE FROM SecTransaction WHERE TrsID = 6;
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
    6,
    'Aprobación de Candidatos - Entrevista Jefe',
    'HMN_BOSS_APPROVAL',
    'HmnRecruitmentProcess',
    'Requiere aprobación del jefe',
    2,
    3,
    'success',
    'RprB',
    1,
    1000
);
GO
DROP TABLE IF EXISTS HmnPublicRecruitment
-- ============================================================
-- TABLA AISLADA: POSTULANTES MASIVOS PUBLICOS (sin GenPerson)
-- ============================================================
IF OBJECT_ID('dbo.HmnPublicRecruitment', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.HmnPublicRecruitment (
        PmaID INT IDENTITY(1,1) PRIMARY KEY,
        MrcID INT NOT NULL,
        PrsDocumentNumber VARCHAR(8) NOT NULL,
        NtpName VARCHAR(100) NOT NULL,
        NtpPaternalSurname VARCHAR(60) NOT NULL,
        NtpMaternalSurname VARCHAR(60) NOT NULL,
        NtpBirthDate DATE NOT NULL,
        TypeSex TINYINT NOT NULL,
        PpnNumberPhone VARCHAR(20) NOT NULL,
        PemEmail VARCHAR(120) NOT NULL,
        PadAddress VARCHAR(250) NOT NULL,
        PositionIDsJSON NVARCHAR(MAX) NOT NULL,
        PmaStatus TINYINT NOT NULL DEFAULT 1,
		SendContactQuantity INT NOT NULL DEFAULT 0,
        SecStatus TINYINT NOT NULL DEFAULT 1,
        UsrCreateID INT NOT NULL,
        SecCreate DATETIME NOT NULL DEFAULT GETDATE(),
        UsrUpdateID INT NULL,
        SecUpdate DATETIME NULL,
        CONSTRAINT FK_PmaMrcID FOREIGN KEY (MrcID) REFERENCES dbo.HmnMassiveRecruitment(MrcID)
    );
END
GO

IF NOT EXISTS (
    SELECT 1
    FROM sys.indexes
    WHERE name = 'UX_HmnPublicRecruitment_MrcID_Document'
      AND object_id = OBJECT_ID('dbo.HmnPublicRecruitment')
)
BEGIN
    CREATE UNIQUE INDEX UX_HmnPublicRecruitment_MrcID_Document
        ON dbo.HmnPublicRecruitment(MrcID, PrsDocumentNumber);
END
GO

IF NOT EXISTS (
    SELECT 1
    FROM sys.indexes
    WHERE name = 'IX_HmnPublicRecruitment_MrcID'
      AND object_id = OBJECT_ID('dbo.HmnPublicRecruitment')
)
BEGIN
    CREATE INDEX IX_HmnPublicRecruitment_MrcID
        ON dbo.HmnPublicRecruitment(MrcID);
END
GO

IF NOT EXISTS (
    SELECT 1
    FROM sys.indexes
    WHERE name = 'IX_HmnPublicRecruitment_Document'
      AND object_id = OBJECT_ID('dbo.HmnPublicRecruitment')
)
BEGIN
    CREATE INDEX IX_HmnPublicRecruitment_Document
        ON dbo.HmnPublicRecruitment(PrsDocumentNumber);
END
GO

-- ============================================================
-- ?? FIN DEL SCRIPT
-- ============================================================

-- ============================================================
-- STORED PROCEDURES: HmnPublicRecruitment
-- ============================================================

-- SP: Insert (EF MapToStoredProcedures lo llama con los params de la entidad)
CREATE OR ALTER PROCEDURE dbo.HmnPublicRecruitment_I
    @MrcID               INT,
    @PrsDocumentNumber   VARCHAR(8),
    @NtpName             VARCHAR(100),
    @NtpPaternalSurname  VARCHAR(60),
    @NtpMaternalSurname  VARCHAR(60),
    @NtpBirthDate        DATE,
    @TypeSex             TINYINT,
    @PpnNumberPhone      VARCHAR(20),
    @PemEmail            VARCHAR(120),
    @PadAddress          VARCHAR(250),
    @PositionIDsJSON     NVARCHAR(MAX),
    @PmaStatus           TINYINT,
    @SecStatus           TINYINT,
    @UsrCreateID         INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        -- Validar convocatoria masiva abierta
        IF NOT EXISTS (
            SELECT 1 FROM dbo.HmnMassiveRecruitment
            WHERE MrcID = @MrcID AND MrcStatus = 1 AND SecStatus = 1
        )
        BEGIN
            RAISERROR('La convocatoria masiva no está abierta o no existe.', 16, 1);
            RETURN;
        END

        -- Validar duplicado: mismo DNI en misma convocatoria
        IF EXISTS (
            SELECT 1 FROM dbo.HmnPublicRecruitment
            WHERE MrcID = @MrcID AND PrsDocumentNumber = @PrsDocumentNumber AND SecStatus = 1
        )
        BEGIN
            RAISERROR('Ya existe una postulación registrada con este DNI para esta campaña.', 16, 1);
            RETURN;
        END

        INSERT INTO dbo.HmnPublicRecruitment (
            MrcID, PrsDocumentNumber, NtpName, NtpPaternalSurname, NtpMaternalSurname,
            NtpBirthDate, TypeSex, PpnNumberPhone, PemEmail, PadAddress,
            PositionIDsJSON, PmaStatus, SecStatus, UsrCreateID
        )
        VALUES (
            @MrcID, @PrsDocumentNumber, @NtpName, @NtpPaternalSurname, @NtpMaternalSurname,
            @NtpBirthDate, @TypeSex, @PpnNumberPhone, @PemEmail, @PadAddress,
            @PositionIDsJSON, @PmaStatus, @SecStatus, @UsrCreateID
        );

        SELECT SCOPE_IDENTITY() AS PmaID;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- SP: Update (EF MapToStoredProcedures - actualiza estado y auditoria)
CREATE OR ALTER PROCEDURE dbo.HmnPublicRecruitment_U
    @PmaID               INT,
    @MrcID               INT,
    @PrsDocumentNumber   VARCHAR(8),
    @NtpName             VARCHAR(100),
    @NtpPaternalSurname  VARCHAR(60),
    @NtpMaternalSurname  VARCHAR(60),
    @NtpBirthDate        DATE,
    @TypeSex             TINYINT,
    @PpnNumberPhone      VARCHAR(20),
    @PemEmail            VARCHAR(120),
    @PadAddress          VARCHAR(250),
    @PositionIDsJSON     NVARCHAR(MAX),
    @PmaStatus           TINYINT,
    @SecStatus           TINYINT,
    @UsrCreateID         INT,
    @SecCreate           DATETIME,
    @UsrUpdateID         INT,
    @SecUpdate           DATETIME
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        UPDATE dbo.HmnPublicRecruitment
        SET
            MrcID               = @MrcID,
            PrsDocumentNumber   = @PrsDocumentNumber,
            NtpName             = @NtpName,
            NtpPaternalSurname  = @NtpPaternalSurname,
            NtpMaternalSurname  = @NtpMaternalSurname,
            NtpBirthDate        = @NtpBirthDate,
            TypeSex             = @TypeSex,
            PpnNumberPhone      = @PpnNumberPhone,
            PemEmail            = @PemEmail,
            PadAddress          = @PadAddress,
            PositionIDsJSON     = @PositionIDsJSON,
            PmaStatus           = @PmaStatus,
            SecStatus           = @SecStatus,
            UsrUpdateID         = @UsrUpdateID,
            SecUpdate           = GETDATE()
        WHERE PmaID = @PmaID;

        SELECT @PmaID AS PmaID;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- SP: Paginación (siguiendo el patrón #RESULT / RecordTotal / SELECT *)
CREATE OR ALTER PROCEDURE dbo.HmnPublicRecruitment_P
    @Length  INT          = 10,
    @Start   INT          = 0,
    @Column  VARCHAR(32)  = '',
    @Dir     VARCHAR(4)   = 'desc',
    @Search  VARCHAR(200) = '',
    @MrcID   INT          = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        PMA.PmaID,
        PMA.MrcID,
        MRC.MrcDescription,
        CMP.CmpName,
        PMA.PrsDocumentNumber,
        PMA.NtpName,
        PMA.NtpPaternalSurname,
        PMA.NtpMaternalSurname,
        CONCAT(PMA.NtpPaternalSurname, ' ', PMA.NtpMaternalSurname, ' ', PMA.NtpName) AS FullName,
        PMA.NtpBirthDate,
        PMA.TypeSex,
        PMA.PpnNumberPhone,
        PMA.PemEmail,
        PMA.PadAddress,
        PMA.PositionIDsJSON,
        -- TRUCO AQUÍ: Cruzamos el JSON con GenPosition y concatenamos con comas
        (
            SELECT STRING_AGG(GP.PstName, ', ')
            FROM OPENJSON(PMA.PositionIDsJSON) WITH (PstID INT '$') J
            INNER JOIN dbo.GenPosition GP ON GP.PstID = J.PstID
        ) AS AppliedPositions,
        PMA.PmaStatus,
        PMA.SecStatus,
        PMA.UsrCreateID,
        PMA.SecCreate,
        PMA.UsrUpdateID,
        PMA.SecUpdate
    INTO #RESULT
    FROM dbo.HmnPublicRecruitment PMA
    INNER JOIN dbo.HmnMassiveRecruitment MRC ON MRC.MrcID = PMA.MrcID
    INNER JOIN GenCampaign CMP ON CMP.CmpID = MRC.CmpID
    WHERE PMA.SecStatus = 1
      AND (@MrcID IS NULL OR PMA.MrcID = @MrcID)
      AND (
          @Search = ''
          OR PMA.PrsDocumentNumber LIKE '%' + @Search + '%'
          OR PMA.NtpPaternalSurname LIKE '%' + @Search + '%'
          OR PMA.NtpName LIKE '%' + @Search + '%'
          OR PMA.PemEmail LIKE '%' + @Search + '%'
      );

    SELECT RecordTotal = COUNT(1) FROM #RESULT;

    SELECT * FROM #RESULT
    ORDER BY PmaID DESC
    OFFSET @Start ROWS FETCH NEXT @Length ROWS ONLY;
END
GO

-- SP: Lista completa (sin paginar, para combos / reportes)
CREATE OR ALTER PROCEDURE dbo.HmnPublicRecruitment_L
    @MrcID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        PMA.PmaID,
        PMA.MrcID,
        MRC.MrcDescription,
        CMP.CmpName,
        PMA.PrsDocumentNumber,
        PMA.NtpName,
        PMA.NtpPaternalSurname,
        PMA.NtpMaternalSurname,
        CONCAT(PMA.NtpPaternalSurname, ' ', PMA.NtpMaternalSurname, ' ', PMA.NtpName) AS FullName,
        PMA.NtpBirthDate,
        PMA.TypeSex,
        PMA.PpnNumberPhone,
        PMA.PemEmail,
        PMA.PadAddress,
        PMA.PositionIDsJSON,
        PMA.PmaStatus,
        PMA.SecStatus,
        PMA.UsrCreateID,
        PMA.SecCreate
    FROM dbo.HmnPublicRecruitment PMA
    INNER JOIN dbo.HmnMassiveRecruitment MRC ON MRC.MrcID = PMA.MrcID
    INNER JOIN GenCampaign CMP ON CMP.CmpID = MRC.CmpID
    WHERE PMA.SecStatus = 1
      AND (@MrcID IS NULL OR PMA.MrcID = @MrcID)
    ORDER BY PMA.PmaID DESC;
END
GO

DROP TABLE IF EXISTS  HmnPublicRecruitmentContactEvent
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
    @SentAt            DATETIME = NULL,
    @SecStatus         TINYINT = 1,
    @UsrCreateID       INT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.HmnPublicRecruitmentContactEvent
    (
        PmaID, MrcID, Channel, Provider, TemplateName, MessageProviderID,
        SendStatus, ErrorCode, ErrorMessage, SentAt,
        SecStatus, UsrCreateID
    )
    VALUES
    (
        @PmaID, @MrcID, @Channel, @Provider, @TemplateName, @MessageProviderID,
        @SendStatus, @ErrorCode, @ErrorMessage, ISNULL(@SentAt, GETDATE()),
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
CREATE OR ALTER PROCEDURE dbo.HmnCandidateProcess_ExportInterviewByRequirement
	@ReqID INT
AS
BEGIN
SET NOCOUNT ON;
DECLARE
    @DefQuestionPre INT,
    @RprID INT,
    @TemplateJSON NVARCHAR(MAX),
    @cols NVARCHAR(MAX),
    @colsSelect NVARCHAR(MAX),
    @sql NVARCHAR(MAX);

SELECT @DefQuestionPre = TRY_CAST(PrmValue AS INT)
FROM GenParameter
WHERE PrmName = 'QuestionsPreliminar_RRHH';

IF @DefQuestionPre IS NULL
BEGIN
    RAISERROR('No se encontró el parámetro QuestionsPreliminar_RRHH', 16, 1);
    RETURN;
END

SELECT TOP 1
    @RprID = RPR.RprID,
    @TemplateJSON = RPR.TemplateJSON
FROM HmnRecruitmentProcess RPR
WHERE RPR.ReqID = @ReqID
  AND RPR.SecStatus = 1
ORDER BY RPR.RprID DESC;

IF @RprID IS NULL
BEGIN
    RAISERROR('No existe convocatoria para el requerimiento enviado', 16, 1);
    RETURN;
END

IF @TemplateJSON IS NULL OR LTRIM(RTRIM(@TemplateJSON)) = ''
BEGIN
    SET @TemplateJSON = '[]';
END

IF ISJSON(@TemplateJSON) = 0
BEGIN
    SET @TemplateJSON = REPLACE(@TemplateJSON, '"', '');
END

DECLARE @Questions TABLE (DedValue INT PRIMARY KEY);

INSERT INTO @Questions (DedValue)
SELECT DISTINCT TRY_CAST([value] AS INT)
FROM OPENJSON(@TemplateJSON)
WHERE TRY_CAST([value] AS INT) IS NOT NULL;

IF NOT EXISTS (SELECT 1 FROM @Questions)
BEGIN
    INSERT INTO @Questions (DedValue)
    SELECT GDD.DedValue
    FROM GenDefinitionDetail GDD
    WHERE GDD.DefID = @DefQuestionPre
      AND GDD.SecStatus = 1;
END

SELECT @cols = STRING_AGG(QUOTENAME(GDD.DedAbbreviation), ',')
FROM GenDefinitionDetail GDD
INNER JOIN @Questions Q ON Q.DedValue = GDD.DedValue
WHERE GDD.DefID = @DefQuestionPre
  AND GDD.SecStatus = 1;

SELECT @colsSelect = STRING_AGG(
    'ISNULL(' + QUOTENAME(GDD.DedAbbreviation) + ', ''NO APLICA'') AS ' + QUOTENAME(GDD.DedAbbreviation)
, ',')
FROM GenDefinitionDetail GDD
INNER JOIN @Questions Q ON Q.DedValue = GDD.DedValue
WHERE GDD.DefID = @DefQuestionPre
  AND GDD.SecStatus = 1;

IF @cols IS NULL OR @colsSelect IS NULL
BEGIN
    RAISERROR('No se encontraron preguntas configuradas para exportar', 16, 1);
    RETURN;
END

SET @sql = '
SELECT
    ROW_NUMBER() OVER (ORDER BY CPR.CprID) AS N,
    CPR.CprID,
    CPR.RprID,
    RPR.ReqID,
    PRS.PrsDocumentNumber AS PrsDocumentNumber,
    CONCAT(ISNULL(NTP.NtpPaternalSurname, ''''), '' '', ISNULL(NTP.NtpMaternalSurname, ''''), '' '', ISNULL(NTP.NtpName, '''')) AS CandidateName,
    CAST(DATEDIFF(YEAR, NTP.NtpBirthDate, GETDATE()) AS TINYINT) AS Age,
    STAGE.DedDescription AS CurrentStageName,
    STATUS.DedDescription AS CprStatusName,
    ' + @colsSelect + '
FROM
(
    SELECT
        CPR.CprID,
        GDD1.DedAbbreviation AS Question,
        ISNULL(GDD2.DedDescription, CIR.Value) AS Answer
    FROM HmnCandidateProcess CPR
    LEFT JOIN HmnCandidateInterviewResponse CIR ON CIR.CprID = CPR.CprID
    LEFT JOIN GenDefinitionDetail GDD1
        ON GDD1.DefID = ' + CAST(@DefQuestionPre AS VARCHAR(20)) + '
       AND TRY_CAST(GDD1.DedValue AS VARCHAR(100)) = CIR.ColumnName
    LEFT JOIN GenDefinitionDetail GDD2
        ON GDD2.DefID = TRY_CAST(GDD1.DedHelper AS INT)
       AND TRY_CAST(GDD2.DedValue AS VARCHAR(100)) = CIR.Value
       AND GDD1.DedFormat = ''def''
    WHERE CPR.RprID = ' + CAST(@RprID AS VARCHAR(20)) + '
      AND CPR.SecStatus = 1
) AS SourceTable
PIVOT
(
    MAX(Answer)
    FOR Question IN (' + @cols + ')
) AS PivotTable
INNER JOIN HmnCandidateProcess CPR ON CPR.CprID = PivotTable.CprID
INNER JOIN HmnRecruitmentProcess RPR ON RPR.RprID = CPR.RprID
INNER JOIN GenPerson PRS ON PRS.PrsID = CPR.PrsID
LEFT JOIN GenNaturalPerson NTP ON NTP.PrsID = PRS.PrsID
LEFT JOIN GenDefinitionDetail STAGE ON STAGE.DefID = 1483 AND STAGE.DedValue = CPR.CurrentStageID
LEFT JOIN GenDefinitionDetail STATUS ON STATUS.DefID = 1054 AND STATUS.DedValue = CPR.CprStatus
ORDER BY CPR.CprID;
';

EXEC sp_executesql @sql;
END
GO
PRINT 'Script HmnRecruitmentProcess_Scripts.sql - MÓDULO PROFESIONAL Y MASIVO ejecutado correctamente';
GO
