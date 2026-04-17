
## Documentación del Procedimiento Almacenado `HmnAttendance_GenerateDistributionReport`

### Descripción

El procedimiento almacenado `HmnAttendance_GenerateDistributionReport` genera un reporte detallado de la distribución de horas trabajadas, horas extras, horas nocturnas y compensaciones para uno o varios trabajadores en un rango de fechas determinado. Permite analizar la asistencia, calcular horas normales, extras (25%, 35%, dobles), nocturnas y gestionar compensaciones según la configuración de la empresa.

### Parámetros

| Nombre         | Tipo        | Descripción                                                                                  |
|----------------|-------------|---------------------------------------------------------------------------------------------|
| `@InitDate`    | `DATE`      | Fecha inicial del rango a procesar.                                                         |
| `@EndDate`     | `DATE`      | Fecha final del rango a procesar.                                                           |
| `@WkrID`       | `INT`       | ID del trabajador. Si es 0, procesa todos los trabajadores en el rango.                     |
| `@AreID`       | `INT`       | ID del área. Si es 0, procesa todas las áreas.                                              |
| `@compensation`| `TINYINT`   | 0 = Distribución detallada, 1 = Solo compensación.                                          |
| `@UserID`      | `INT`       | ID del usuario que ejecuta el proceso.                                                      |
| `@DebugMode`   | `BIT`       | 1 para activar mensajes de depuración, 0 para ejecución silenciosa.                         |

### Funcionalidad

1. **Inicialización y Configuración:**  
    Crea tablas temporales para almacenar datos intermedios de cache, detalles de marcaciones, resultados de distribución y errores.

2. **Carga y Normalización de Datos:**  
    - Extrae los registros de asistencia (`HmnScheduleCache`) y detalles de marcaciones.
    - Normaliza los intervalos de trabajo y refrigerio.
    - Aplica reglas de negocio para contingencias (vacaciones, permisos, feriados).

3. **Procesamiento por Trabajador:**  
    - Calcula días trabajados, jornada promedio, séptimo día, déficit y excedentes.
    - Realiza la compensación de horas deficitarias con horas extras (35% y 25%) según corresponda.
    - Calcula horas nocturnas usando un motor de "llenado de baldes" para distribuir correctamente las horas trabajadas y extras en franjas nocturnas.

4. **Actualización de Resultados:**  
    - Actualiza la tabla principal de cache con los resultados calculados.
    - Genera un reporte final con el detalle de horas trabajadas, extras, nocturnas, dobles, permisos y errores detectados en la distribución.

5. **Reporte de Errores:**  
    - Devuelve una tabla con los registros que presentan inconsistencias en las marcaciones (por ejemplo, entradas/salidas inválidas).

### Salida

- Si `@DebugMode = 1`, muestra mensajes de depuración y el detalle completo de la distribución.
- Devuelve una tabla con los errores de marcación encontrados, incluyendo DNI, nombre del trabajador, fecha, hora de entrada/salida y estado de cada marcación.

### Consideraciones

- El procedimiento es idempotente: puede ejecutarse varias veces sobre el mismo rango sin duplicar información.
- Si existen errores de marcación (por ejemplo, estados 'IE' o 'IS'), el trabajador es omitido del cálculo de distribución para ese periodo.
- Utiliza funciones auxiliares como `dbo.CalculateHourDifferenceDecimal` y `dbo.CalculateNightHours` para los cálculos de horas.

### Ejemplo de Ejecución

```sql
EXEC dbo.HmnAttendance_GenerateDistributionReport
     @InitDate = '2025-07-28',
     @EndDate = '2025-08-03',
     @WkrID = 0,         -- Todos los trabajadores
     @AreID = 0,         -- Todas las áreas
     @compensation = 0,  -- Distribución detallada
     @UserID = 1,
     @DebugMode = 1;     -- Activar depuración
```

### Notas

- Asegúrate de que las funciones y tablas auxiliares requeridas existan y estén actualizadas(Documentación de Funciones SQL).
- El procedimiento puede ser intensivo en recursos para rangos de fechas y cantidades de trabajadores grandes.


```sql
USE [SUNEXPERT_DEMO]

-- ================================================================================
-- SCRIPT DE CREACIÓN COMPLETO - consolidado de marcaciones
-- ================================================================================
-- Eliminar tablas existentes en orden correcto (dependencias)
DECLARE @sql NVARCHAR(MAX) = '';

SELECT @sql = @sql + 'ALTER TABLE ' + SCHEMA_NAME(schema_id) + '.' + OBJECT_NAME(parent_object_id) + 
               ' DROP CONSTRAINT ' + name + '; ' + CHAR(13) + CHAR(10)
FROM sys.foreign_keys
WHERE referenced_object_id = OBJECT_ID('dbo.HmnScheduleCache');

IF @sql <> ''
BEGIN
    PRINT 'Eliminando las siguientes restricciones:';
    PRINT @sql;
    EXEC sp_executesql @sql;
    PRINT '✅ Todas las llaves foráneas eliminadas.';
END
ELSE
    PRINT '⚠️ No se encontraron llaves foráneas que apunten a HmnScheduleCache.';
GO

-- Paso 2: Ahora eliminar todas las tablas en orden inverso de dependencia
IF OBJECT_ID('dbo.HmnCacheHistory') IS NOT NULL
BEGIN
    DROP TABLE dbo.HmnCacheHistory;
    PRINT '✅ Tabla HmnCacheHistory eliminada.';
END
GO

IF OBJECT_ID('dbo.HmnScheduleCacheDetail') IS NOT NULL
BEGIN
    DROP TABLE dbo.HmnScheduleCacheDetail;
    PRINT '✅ Tabla HmnScheduleCacheDetail eliminada.';
END
GO
IF OBJECT_ID('dbo.HmnMarkingReconsideration') IS NOT NULL
BEGIN
    DROP TABLE dbo.HmnMarkingReconsideration;
    PRINT '✅ Tabla HmnMarkingReconsideration eliminada.';
END
GO

IF OBJECT_ID('dbo.HmnCacheAdjustment') IS NOT NULL
BEGIN
    DROP TABLE dbo.HmnCacheAdjustment;
    PRINT '✅ Tabla HmnCacheAdjustment eliminada.';
END
GO

-- Paso 3: Intentar eliminar la tabla principal con WITH (FORCE)
-- Esta es una técnica más agresiva para casos resistentes
IF OBJECT_ID('dbo.HmnScheduleCache') IS NOT NULL
BEGIN
    BEGIN TRY
        DROP TABLE dbo.HmnScheduleCache;
        PRINT '✅ Tabla HmnScheduleCache eliminada normalmente.';
    END TRY
    BEGIN CATCH
        -- Si falla el método normal, usar un método más agresivo
        EXEC sp_executesql N'DROP TABLE dbo.HmnScheduleCache WITH (FORCE)';
        PRINT '⚠️ Tabla HmnScheduleCache eliminada forzosamente.';
    END CATCH
END
GO

PRINT '🚀 Entorno de caché limpiado completamente. Ahora puedes ejecutar el script de creación.';
GO

-- =============================================
-- TABLA PRINCIPAL: Cache de Horarios y Cálculos
-- =============================================
CREATE TABLE HmnScheduleCache (
    CacheID INT IDENTITY(1,1) PRIMARY KEY,
    WkrID INT NOT NULL,
    ScheduleDate DATE NOT NULL,
    RangeDay TINYINT NOT NULL,
	--info adicional trabajdor
	PrsDocumentNumber VARCHAR(26) NOT NULL,
	WkrName VARCHAR(100) NOT NULL,
	AreID INT NOT NULL,
	AgtID INT NOT NULL,
    
    -- Información del Horario Aplicado
	CmpID INT NOT NULL,
    SchID INT,
    CceID INT,
    FirstInAttendance DATETIME NULL,
    LastOutAttendance DATETIME NULL,
    HoursRequired DECIMAL(5, 2) NOT NULL DEFAULT 0, -- Horas que debía cumplir según horario
	VctID INT DEFAULT 0,
    -- Horas Trabajadas y Balance
    HoursWorkedGross DECIMAL(5, 2) NOT NULL DEFAULT 0, -- Horas totales de permanencia dentro del trabajo
    HoursLunch DECIMAL(5, 2) NOT NULL DEFAULT 0,       -- Horas de refrigerio descontadas
    HoursBalance DECIMAL(5, 2) NOT NULL DEFAULT 0,     -- Horas netas del día (WorkedGross - Lunch)

    -- Horas de Contingencia (Permisos, Vacaciones, etc.)
    HoursContingency DECIMAL(5, 2) NOT NULL DEFAULT 0,
    AllowanceID INT DEFAULT 0,

    -- Horas de Ajuste Manual
    HoursAdjusted DECIMAL(5, 2) NOT NULL DEFAULT 0,

    -- Horas de Feriado
    HoursHoliday DECIMAL(5, 2) NOT NULL DEFAULT 0,
    HldID INT DEFAULT 0,

    -- Horas Nocturnas (Componentes del HoursBalance)
    HoursNight DECIMAL(5, 2) NOT NULL DEFAULT 0,
	Compensate TINYINT DEFAULT 0,

    -- HORAS EXTRA (Resultado de la distribución semanal)
    HoursExtra DECIMAL(5, 2) NOT NULL DEFAULT 0,          -- Total de extras (contenedor principal)
    HoursExtra25 DECIMAL(5, 2) NOT NULL DEFAULT 0,        -- Componente del 25%
    HoursExtra35 DECIMAL(5, 2) NOT NULL DEFAULT 0,        -- Componente del 35%
    HoursExtraDouble DECIMAL(5, 2) NOT NULL DEFAULT 0,    -- Componente de extras dobles (feriado, 7mo día)
    
    -- Horas Extra Nocturnas (Componentes de las horas extra)
    HoursExtraNight25 DECIMAL(5, 2) NOT NULL DEFAULT 0,
    HoursExtraNight35 DECIMAL(5, 2) NOT NULL DEFAULT 0,
    HoursExtraNightDouble DECIMAL(5, 2) NOT NULL DEFAULT 0,

    -- Metadatos del Cálculo
    CalculationDate DATETIME2 NOT NULL DEFAULT GETDATE(),
    IsDistributionDone BIT NOT NULL DEFAULT 0, -- 1 si se corrió la distribución de extras
    
    -- Configuraciones
    IsNightShift TINYINT NOT NULL DEFAULT 0,
    
    CalculatedBy INT NULL,
    ValidationStatus TINYINT NOT NULL DEFAULT 0,           -- 0=Generado, 1=Calculado, 2=Validado
    ValidatedBy INT NULL,
    LastRecalculated DATETIME2 NULL,
    
    -- Campos Calculados
    YearMonth AS YEAR(ScheduleDate) * 100 + MONTH(ScheduleDate),
    -- WeekNumber AS (dbo.GetWeekFromDate(ScheduleDate)), -- --- CORRECCIÓN: Comentado por si la función no existe aún. Descomentar si es necesario.
    
    -- Campos de Sistema
    SecStatus BIT NOT NULL DEFAULT 1,
    UsrCreateID INT NOT NULL,
    SecCreate DATETIME2 DEFAULT GETDATE(),
    UsrUpdateID INT NULL,
    SecUpdate DATETIME2 NULL,
    
    -- Constraints
    CONSTRAINT UK_HmnScheduleCache_Worker_Date_Range UNIQUE (WkrID, ScheduleDate, RangeDay),
    CONSTRAINT CK_ValidationStatus CHECK (ValidationStatus IN (0,1,2)),
    CONSTRAINT CK_RangeDay CHECK (RangeDay BETWEEN 1 AND 7),
    CONSTRAINT CK_HoursWorkedGross CHECK (HoursWorkedGross >= 0) 
);
GO

-- =============================================
-- ÍNDICES PARA PERFORMANCE
-- =============================================
CREATE INDEX IX_HmnScheduleCache_Worker_Date 
ON HmnScheduleCache (WkrID, ScheduleDate);
GO
CREATE INDEX IX_HmnScheduleCache_Date_Status 
ON HmnScheduleCache (ScheduleDate, ValidationStatus);
GO
CREATE INDEX IX_HmnScheduleCache_YearMonth 
ON HmnScheduleCache (YearMonth);
GO
CREATE INDEX IX_HmnScheduleCache_IsDistributionDone
ON HmnScheduleCache (IsDistributionDone, ScheduleDate);
GO
CREATE INDEX IX_HmnScheduleCache_Validation 
ON HmnScheduleCache (ValidationStatus, ScheduleDate, WkrID);
GO
CREATE INDEX IX_HmnScheduleCache_SchID 
ON HmnScheduleCache (SchID);
GO

--=============================================
--Tabla HmnScheduleCacheDetail
--=============================================
CREATE TABLE dbo.HmnScheduleCacheDetail (
    CacheDetailID BIGINT IDENTITY(1,1) PRIMARY KEY,
    CacheID INT NOT NULL, 
    WkrID INT NOT NULL,
    ScheduleDate DATE NOT NULL,
    
    DetailType VARCHAR(20) NOT NULL, -- 'LABOR', 'REFRIGERIO'
    
    BeginDateTime DATETIME NOT NULL,
	BeginStatus VARCHAR(4) NULL,
    EndDateTime DATETIME NOT NULL,
	EndStatus VARCHAR(4) NULL,
    HoursCalculated DECIMAL(5, 2) NOT NULL DEFAULT 0,
    
    -- IDs de referencia para trazabilidad
    BeginMarkingID INT NULL,
    EndMarkingID INT NULL
);
GO

CREATE INDEX IX_HmnScheduleCacheDetail_CacheID ON dbo.HmnScheduleCacheDetail(CacheID);
GO
CREATE INDEX IX_HmnScheduleCacheDetail_Wkr_Date ON dbo.HmnScheduleCacheDetail(WkrID, ScheduleDate);
GO

PRINT 'Tabla HmnScheduleCacheDetail creada exitosamente.';
GO

-- Tabla de reconsideraciones de marcaciones
CREATE TABLE HmnMarkingReconsideration (
    ReconsiderationID INT IDENTITY PRIMARY KEY,
    CacheDetailID BIGINT NOT NULL,           -- Relación con la marcación original
    MrkScheduleDate DATE NOT NULL,
    MrkOldBeginDateTime DATETIME NULL,          -- Valor anterior
    MrkOldEndDateTime DATETIME NULL,
    MrkNewBeginDateTime DATETIME NULL,          -- Valor solicitado
    MrkNewEndDateTime DATETIME NULL,
    MrkObservation NVARCHAR(500) NOT NULL,      -- Motivo/observación
    MrkRequestedBy INT NOT NULL,                -- Usuario que solicita
    MrkRequestedAt DATETIME2 DEFAULT GETDATE(),
    MrkStatus TINYINT NOT NULL DEFAULT 0, -- 1:APLICADA, 2:REVERTIDA
	SecStatus TINYINT NOT NULL DEFAULT 1,
    MrkApprovedBy INT NULL,
    MrkApprovedAt DATETIME2 NULL
);
-- ================================================================================
-- TABLA DE HISTORIAL: HmnCacheHistory
-- ================================================================================
CREATE TABLE HmnCacheHistory (
    HistoryID INT IDENTITY PRIMARY KEY,
    CacheID INT NOT NULL,
    WkrID INT NOT NULL,
    ScheduleDate DATE NOT NULL,
    RangeDay TINYINT NOT NULL,
    ChangeType VARCHAR(50) NOT NULL,           -- 'MARKING_UPDATED', 'SCHEDULE_CHANGED', 'MANUAL_CALC'
    Observation VARCHAR(500) NOT NULL,
    ChangedBy INT NOT NULL,
    ChangeDate DATETIME2 DEFAULT GETDATE(),
    SecStatus BIT DEFAULT 1,
    
    CONSTRAINT FK_HmnCacheHistory_Cache FOREIGN KEY (CacheID) REFERENCES HmnScheduleCache(CacheID)
);
GO
-- Índices para historial
CREATE INDEX IX_HmnCacheHistory_Cache ON HmnCacheHistory (CacheID);
GO
CREATE INDEX IX_HmnCacheHistory_Worker_Date ON HmnCacheHistory (WkrID, ScheduleDate);
GO
CREATE INDEX IX_HmnCacheHistory_ChangeType ON HmnCacheHistory (ChangeType, ChangeDate);
GO

-- ================================================================================
-- TABLA DE AJUSTES: HmnCacheAdjustments
-- ================================================================================
CREATE TABLE dbo.HmnCacheAdjustment (
    AdjustmentID INT IDENTITY(1,1) PRIMARY KEY,
    WkrID INT NOT NULL,
    AdjustmentDate DATE NOT NULL,
    HoursToAdjust DECIMAL(5, 2) NOT NULL, -- Ej: 1.5 (añade 1h 30m), -0.5 (quita 30m)
    Justification NVARCHAR(500) NOT NULL,
    
    -- Auditoría
    SecStatus BIT NOT NULL DEFAULT 1, -- 1 = Activo, 0 = Anulado
    UsrCreateID INT NOT NULL,
    SecCreate DATETIME2 NOT NULL DEFAULT GETDATE(),
    UsrUpdateID INT NULL,
    SecUpdate DATETIME2 NULL
);
GO

CREATE INDEX IX_HmnCacheAdjustment_Wkr_Date ON dbo.HmnCacheAdjustment(WkrID, AdjustmentDate) WHERE (SecStatus = 1);
GO
-- --- CORRECCIÓN: Se eliminaron índices que apuntaban a columnas inexistentes (CacheID, AdjustmentType)

PRINT 'Tabla HmnCacheAdjustment creada exitosamente.';
GO
--
CREATE OR ALTER PROCEDURE HmnHoursWorked_P
    @length INT,                    -- Tamaño de página
    @Start INT,                     -- Índice inicial
    @Column NVARCHAR(50),           -- Columna para ordenamiento
    @Dir NVARCHAR(4),               -- Dirección del ordenamiento (ASC/DESC)
    @Search NVARCHAR(100),          -- Texto de búsqueda
    @WkrID INT = 0,                 -- Filtro de trabajador
    @CmpID INT = 0,                 -- Filtro de empresa
    @AreID INT = 0,                 -- Filtro de área
    @TypePayroll INT = 0,           -- Tipo de planilla
    @TypeTurn INT = 0,              -- Tipo de turno
    @InitDate DATE = NULL,          -- Fecha inicial
    @EndDate DATE = NULL            -- Fecha final
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Variables para buscar en múltiples campos
    DECLARE @SearchWildcard NVARCHAR(104) = '%' + @Search + '%';
    
		IF OBJECT_ID('tempdb..#RESULT') IS NOT NULL
		BEGIN
			DROP TABLE #RESULT;
			END
	SELECT 
            C.CacheID,
            C.WkrID,
            C.ScheduleDate,
			C.PrsDocumentNumber,
            C.WkrName,
            C.RangeDay,
            C.AreID,
			ARE.AreName,
            ISNULL(C.AllowanceID,0) AS WacID,
            ISNULL(C.HldID, 0) AS HldID,
            
            -- Marcaciones reales (ya redondeadas según la lógica)
            C.FirstInAttendance AS HLAB_SddHourBegin,
            C.LastOutAttendance AS HLAB_SddHourEnd,
            
            -- Horas calculadas
            C.HoursRequired,
            C.HoursWorkedGross AS HoursWorked,
            C.HoursLunch AS HoursBreak,
            C.HoursContingency,
            C.HoursHoliday,
            C.HoursBalance AS H_NETA,
            C.HoursExtra,
			C.HoursExtra25,	
			C.HoursExtra35,	
			C.HoursExtraDouble,
			C.HoursExtraNight25,
			C.HoursExtraNight35,
			C.HoursExtraNightDouble,
			C.HoursNight,
			C.Compensate,
            
            C.SchID AS SdwID,
            
            -- Estado general
            CASE 
                WHEN C.HldID > 0 THEN 'FERIADO'
                WHEN C.AllowanceID >0 AND C.HoursContingency > 0 THEN 
                    CASE 
                        WHEN EXISTS(SELECT 1 FROM HmnVacations WHERE VctID = C.AllowanceID) THEN 'VACACIONES'
                        ELSE 'PERMISO'
                    END
                --WHEN C.FirstInAttendance IS NULL THEN 'FALTA ENTRADA'
                --WHEN C.LastOutAttendance IS NULL THEN 'FALTA SALIDA'
                --WHEN C.FirstInAttendance IS NULL AND C.LastOutAttendance IS NULL THEN 'SIN MARCACIÓN'
                ELSE 'ASISTENCIA'
            END AS StatusDay,

			CASE 
				WHEN C.ValidationStatus = 2 THEN 'Validado'
				WHEN C.ValidationStatus = 1 THEN 'Distribuido'
				ELSE 'Generado'
			END AS StatusGeneral,
			-- Serializar detalles en formato JSON
			(
				SELECT 
					CD.CacheDetailID,
					CD.ScheduleDate,
					CD.DetailType,
					-- Si hay reconsideración activa, toma sus valores, si no, los originales
					ISNULL(RC.MrkNewBeginDateTime, CD.BeginDateTime) AS NewBeginDateTime,
					ISNULL(RC.MrkNewEndDateTime, CD.EndDateTime) AS NewEndDateTime,
					--sacar la reconsideracion
					CD.BeginDateTime,
					CD.EndDateTime,
					IIF(RC.CacheDetailID IS NULL,CD.HoursCalculated,dbo.CalculateHourDifferenceDecimal(RC.MrkNewBeginDateTime,RC.MrkNewEndDateTime)) AS HoursCalculated,
					IIF(RC.CacheDetailID IS NULL, CD.BeginStatus,'E') AS BeginStatus,
					IIF(RC.CacheDetailID IS NULL, CD.EndStatus,'S') AS EndStatus,
					IIF(RC.CacheDetailID IS NULL, 0,1) AS Reconsidered,
					CD.BeginMarkingID,
					CD.EndMarkingID,
					MKRIN.MrkMarking AS MkrIn,
					MKROU.MrkMarking AS MkrOut
				FROM HmnScheduleCacheDetail CD
				LEFT JOIN HmnMarking MKRIN ON MKRIN.MrkID =  BeginMarkingID
				LEFT JOIN HmnMarking MKROU ON MKROU.MrkID =  EndMarkingID
				LEFT JOIN HmnMarkingReconsideration RC
					ON RC.CacheDetailID = CD.CacheDetailID AND RC.SecStatus = 1
				WHERE CD.CacheID = C.CacheID
				ORDER BY BeginDateTime ASC
				FOR JSON PATH
			) AS Details
		INTO #RESULT
		FROM HmnScheduleCache C WITH (NOLOCK)
		INNER JOIN GenArea ARE  WITH (NOLOCK) ON ARE.AreID = C.AreID
		WHERE C.ScheduleDate >= @InitDate AND C.ScheduleDate <= @EndDate
          AND (@WkrID = 0 OR C.WkrID = @WkrID)
          AND (@AreID = 0 OR C.AreID = @AreID)
          AND (@CmpID = 0 OR C.CmpID = @CmpID)
          AND (@TypeTurn = 0 OR C.IsNightShift = @TypeTurn)
          AND (@Search = '' OR 
               C.WkrName LIKE @SearchWildcard OR 
               C.PrsDocumentNumber LIKE @SearchWildcard)
    
    -- Obtener sólo los registros para la página actual
    SELECT COUNT(*) AS RecordTotal
		FROM #RESULT

     
	IF @Length = -1
		SELECT * 
		FROM #RESULT AS P
		ORDER BY  P.WkrName,P.ScheduleDate ASC
	ELSE
    SELECT *
		FROM #RESULT AS P
		ORDER BY  P.WkrName,P.ScheduleDate ASC
		OFFSET @Start ROWS FETCH NEXT @Length ROWS ONLY
END;
GO
CREATE OR ALTER PROCEDURE dbo.HmnCache_SyncDay
	--DECLARE
		@WkrID INT,
        @TargetDate DATE,
        @UsrID INT =0
AS
BEGIN
    SET NOCOUNT ON;
	--SELECT * FROM HmnScheduleCache WHERE WkrID = @WkrID AND ScheduleDate = @TargetDate
    -- ====================================================================================
    -- SECCIÓN DE CONFIGURACIÓN (Lógica de refrigerio por defecto)
    -- ====================================================================================
    DECLARE @LunchThresholdHours DECIMAL(5, 2) = 8.00; -- Umbral para cambiar el descuento
    DECLARE @DefaultLunchShort_Minutes INT = 45;       -- Refrigerio para jornadas < umbral
    DECLARE @DefaultLunchLong_Minutes INT = 60;        -- Refrigerio para jornadas >= umbral

    -- Códigos de marcaciones
    DECLARE @AttendanceIn VARCHAR(2) = '00';      -- Entrada
    DECLARE @AttendanceOut VARCHAR(2) = '01';     -- Salida
    DECLARE @AttendanceSpecial VARCHAR(2) = '02'; -- Especial

    BEGIN TRY
        BEGIN TRANSACTION;

        PRINT '====================================================================================';
        PRINT '🚀 INICIO DE SINCRONIZACIÓN DIARIA';
        PRINT '====================================================================================';
        PRINT '👤 Trabajador ID: ' + CAST(@WkrID AS VARCHAR);
        PRINT '📅 Fecha Objetivo: ' + CONVERT(VARCHAR, @TargetDate, 103);
        PRINT '------------------------------------------------------------------------------------';

        -- ====================================================================================
        -- PASO 1: RECOLECCIÓN DE DATOS FRESCOS
        -- ====================================================================================
        PRINT '📊 PASO 1: Recolección de Datos';
        
        DECLARE @RangeDay TINYINT = dbo.GetAdjustedDayOfWeek(@TargetDate);
        PRINT '  -> Día de la semana (RangeDay): ' + CAST(@RangeDay AS VARCHAR);

        -- 1.1. Contrato, Centro de Costo, Área, Trabajador
        DECLARE @CceID INT, @SchID INT, @IsNightShift TINYINT;
        DECLARE @AgtID INT, @WkrAreaID INT, @WkrAreaName VARCHAR(100), @CmpID INT;
        DECLARE @JobTitle VARCHAR(100), @WkrName VARCHAR(100), @PrsDocumentNumber VARCHAR(26);
                
        SELECT @SchID = SdwID, @IsNightShift = ISNULL(TypeTurno,1) 
        FROM dbo.GetActiveScheduleInfo(@WkrID, @TargetDate);
        PRINT '  -> 📜 Horario Activo: SchID=' + ISNULL(CAST(@SchID AS VARCHAR), 'N/A') + ', EsNocturno=' + ISNULL(CAST(@IsNightShift AS VARCHAR), 'N/A');

        SELECT TOP 1 
            @CceID = AGT.CceID, @PrsDocumentNumber = PRS.PrsDocumentNumber,@CmpID = AGT.CmpID,
            @WkrName = CONCAT(NTP.NtpPaternalSurname,' ',NTP.NtpMaternalSurname, ' ', NTP.NtpName),
            @AgtID = AGT.AgtID, @WkrAreaID = AGT.AreID, @WkrAreaName = ARE.AreAbbreviation,
            @JobTitle = PST.PstAbbreviation
        FROM HmnAgreement AGT
        INNER JOIN GenArea ARE ON AGT.AreID = ARE.AreID
        INNER JOIN HmnWorker WKR ON AGT.WkrID = WKR.WkrID
        INNER JOIN GenNaturalPerson NTP ON WKR.NtpID = NTP.NtpID
        INNER JOIN GenPerson PRS ON PRS.PrsID = NTP.PrsID
        INNER JOIN GenPosition PST ON AGT.PstID = PST.PstID
        WHERE WKR.WkrID = @WkrID AND AGT.SecStatus = 1 AND @TargetDate >= AGT.AgtBeginDate
          AND ((AGT.AgtEndDate = '1900-01-01' AND AGT.AgtTerminationDate IS NULL) OR (AGT.AgtEndDate = '1900-01-01' AND AGT.AgtTerminationDate IS NOT NULL AND @TargetDate <= AGT.AgtTerminationDate) OR (AGT.AgtEndDate != '1900-01-01' AND AGT.AgtTerminationDate IS NULL AND @TargetDate <= AGT.AgtEndDate) OR (AGT.AgtEndDate != '1900-01-01' AND AGT.AgtTerminationDate IS NOT NULL AND @TargetDate <= AGT.AgtTerminationDate))
        ORDER BY AGT.AgtBeginDate DESC;
        PRINT '  -> 📄 Contrato: DNI=' + ISNULL(@PrsDocumentNumber, 'N/A') + ', Nombre=' + ISNULL(@WkrName, 'N/A') + ', Area=' + ISNULL(@WkrAreaName, 'N/A');

        -- 1.2. Ventanas de Horario Programado (ILAB, HLAB, HREF)
        DECLARE @ILAB_Begin DATETIME, @ILAB_End DATETIME, @HLAB_Begin DATETIME, @HLAB_End DATETIME, @HREF_Begin DATETIME, @HREF_End DATETIME;
        DECLARE @HLAB_HoursRequired DECIMAL(5,2) = 0, @HREF_HoursScheduled DECIMAL(5,2) = 0;

        SELECT TOP 1 @ILAB_Begin = CAST(@TargetDate AS DATETIME) + CAST(SddHourBegin AS DATETIME), @ILAB_End = CASE WHEN SddHourBegin > SddHourEnd THEN DATEADD(DAY, 1, CAST(@TargetDate AS DATETIME) + CAST(SddHourEnd AS DATETIME)) ELSE CAST(@TargetDate AS DATETIME) + CAST(SddHourEnd AS DATETIME) END FROM HmnScheduleWorkerDetail WHERE SdwID = @SchID AND SddType = 1 AND SddDate = @RangeDay AND SecStatus = 1;
        PRINT '  -> ⏰ Ventana Marcación (ILAB): ' + ISNULL(FORMAT(@ILAB_Begin, 'dd/MM HH:mm'), 'N/A') + ' a ' + ISNULL(FORMAT(@ILAB_End, 'dd/MM HH:mm'), 'N/A');

        SELECT TOP 1 @HREF_Begin = CAST(@TargetDate AS DATETIME) + CAST(SddHourBegin AS DATETIME), @HREF_End = CASE WHEN SddHourBegin > SddHourEnd THEN DATEADD(DAY, 1, CAST(@TargetDate AS DATETIME) + CAST(SddHourEnd AS DATETIME)) ELSE CAST(@TargetDate AS DATETIME) + CAST(SddHourEnd AS DATETIME) END, @HREF_HoursScheduled = ISNULL(dbo.CalculateHourDifferenceDecimal(SddHourBegin, SddHourEnd), 45) FROM HmnScheduleWorkerDetail WHERE SdwID = @SchID AND SddType = 4 AND SddDate = @RangeDay AND SecStatus = 1;
        PRINT '  -> ☕ Refrigerio Prog. (HREF): ' + ISNULL(FORMAT(@HREF_Begin, 'dd/MM HH:mm'), 'N/A') + ' a ' + ISNULL(FORMAT(@HREF_End, 'dd/MM HH:mm'), 'N/A') + ' (' + ISNULL(CAST(@HREF_HoursScheduled AS VARCHAR), 'N/A') + 'h)';

        SELECT TOP 1 @HLAB_Begin = CAST(@TargetDate AS DATETIME) + CAST(SddHourBegin AS DATETIME), @HLAB_End = CASE WHEN SddHourBegin > SddHourEnd THEN DATEADD(DAY, 1, CAST(@TargetDate AS DATETIME) + CAST(SddHourEnd AS DATETIME)) ELSE CAST(@TargetDate AS DATETIME) + CAST(SddHourEnd AS DATETIME) END, @HLAB_HoursRequired = ISNULL(dbo.CalculateHourDifferenceDecimal(SddHourBegin, SddHourEnd) - @HREF_HoursScheduled, 8) FROM HmnScheduleWorkerDetail WHERE SdwID = @SchID AND SddType = 2 AND SddDate = @RangeDay AND SecStatus = 1;
        PRINT '  -> 💼 Trabajo Prog. (HLAB):   ' + ISNULL(FORMAT(@HLAB_Begin, 'dd/MM HH:mm'), 'N/A') + ' a ' + ISNULL(FORMAT(@HLAB_End, 'dd/MM HH:mm'), 'N/A') + ' (' + ISNULL(CAST(@HLAB_HoursRequired AS VARCHAR), 'N/A') + 'h requeridas)';
        
        -- 1.3. Obtener TODAS las marcaciones del día ordenadas
        IF OBJECT_ID('tempdb..#Markings') IS NOT NULL DROP TABLE #Markings;
        CREATE TABLE #Markings (MrkID INT, MrkMarking DATETIME, MrkIncidence VARCHAR(2), MrkStatusMarking VARCHAR(2), MrkMarkingCalculationTime DECIMAL(8,2), RowNum INT);

        WITH OrderedMarkings AS (SELECT MrkID, dbo.RoundMarkingToNearestMinute(MrkMarking) AS MrkMarking, MrkIncidence, MrkStatusMarking, MrkMarkingCalculationTime, ROW_NUMBER() OVER (ORDER BY MrkMarking) AS RowNum FROM HmnMarking WHERE WkrID = @WkrID AND CAST(MrkOfficialEntry AS DATE) = @TargetDate AND SecStatus = 1 AND MrkStatusMarking NOT IN('IE','IS'))
        INSERT INTO #Markings SELECT MrkID, MrkMarking, MrkIncidence, MrkStatusMarking,MrkMarkingCalculationTime, RowNum FROM OrderedMarkings ORDER BY RowNum;

        PRINT '  -> 📌 Marcaciones encontradas:';
        --SELECT '     -> ' AS ' ', MrkID, FORMAT(MrkMarking, 'dd/MM HH:mm:ss') AS MrkMarking, MrkIncidence, MrkStatusMarking, RowNum FROM #Markings;

        -- 1.4. Encontrar pares de marcaciones (00-01 y 01-00)
        IF OBJECT_ID('tempdb..#MarkingPairs') IS NOT NULL DROP TABLE #MarkingPairs;
        CREATE TABLE #MarkingPairs (StartID INT, StartTime DATETIME,StartStatus VARCHAR(4), EndID INT, EndTime DATETIME,EndStatus VARCHAR(4), PairType VARCHAR(20), DurationMinutes DECIMAL(10,2));

        -- 1.6. Obtener la primera entrada y última salida
        DECLARE @FirstIn DATETIME, @LastOut DATETIME, @BreakStart DATETIME, @BreakEnd DATETIME;
        SELECT 
			@FirstIn = MIN(CASE WHEN MrkIncidence = @AttendanceIn THEN MrkMarking END),
			@LastOut = MAX(CASE WHEN MrkIncidence = @AttendanceOut THEN MrkMarking END) 
		FROM #Markings;
        PRINT '  -> 🚪 Primera Entrada: ' + ISNULL(FORMAT(@FirstIn, 'HH:mm'), 'N/A') + ' | Última Salida: ' + ISNULL(FORMAT(@LastOut, 'HH:mm'), 'N/A');

        IF (@HLAB_HoursRequired > 9.6) BEGIN
            SET @HLAB_HoursRequired = 8;
            SET @HLAB_Begin = dbo.RoundMarkingToNearestMinute(@FirstIn);
            SET @HLAB_End = dbo.RoundMarkingToNearestMinute(@LastOut);
            PRINT '  -> ⚠️ Horas Requeridas > 12. Ajustando HLAB a marcaciones reales: ' + FORMAT(@HLAB_Begin, 'HH:mm') + ' - ' + FORMAT(@HLAB_End, 'HH:mm');
        END

        -- Encontrar pares de trabajo (00-01)
        INSERT INTO #MarkingPairs (StartID, StartTime,StartStatus, EndID, EndTime,EndStatus, PairType, DurationMinutes)
        SELECT m1.MrkID, 
		m1.MrkMarking,
		m1.MrkStatusMarking, 
		m2.MrkID, 
		m2.MrkMarking,
		m2.MrkStatusMarking, 
		'LABOR', CAST(dbo.CalculateHourDifferenceDecimal(CASE WHEN @HLAB_Begin >= m1.MrkMarking THEN @HLAB_Begin ELSE m1.MrkMarking END, CASE WHEN @HLAB_End < m2.MrkMarking THEN @HLAB_End ELSE m2.MrkMarking END) AS DECIMAL(10,2))
        FROM #Markings m1 INNER JOIN #Markings m2 ON m1.RowNum + 1 = m2.RowNum WHERE m1.MrkIncidence = @AttendanceIn AND m2.MrkIncidence = @AttendanceOut;

        -- Encontrar pares de refrigerio (01-00)
        INSERT INTO #MarkingPairs (StartID, StartTime,StartStatus, EndID, EndTime,EndStatus, PairType, DurationMinutes)
        SELECT m1.MrkID, m1.MrkMarking,m1.MrkStatusMarking, m2.MrkID, 
		dbo.RoundMarkingToNearestMinute(DATEADD(SECOND, 
		CASE 
			WHEN dbo.CalculateHourDifferenceDecimal(m1.MrkMarking,m2.MrkMarking) > dbo.CalculateHourDifferenceDecimal(@HREF_Begin ,@HREF_End) 
		THEN dbo.CalculateHourDifferenceDecimal(m1.MrkMarking,m2.MrkMarking) *3600 
		ELSE CAST(dbo.CalculateHourDifferenceDecimal(@HREF_Begin ,@HREF_End)*3600 AS INT) 
		END,
		m1.MrkMarking)), 
		m2.MrkStatusMarking,
		'BREAK', 
		dbo.CalculateHourDifferenceDecimal(
		m1.MrkMarking,
		m2.MrkMarking
		)        
		FROM #Markings m1 INNER JOIN #Markings m2 ON m1.RowNum + 1 = m2.RowNum WHERE m1.MrkIncidence = @AttendanceOut AND m2.MrkIncidence = @AttendanceIn;
        
        PRINT '  -> 🔗 Pares de marcaciones generados:';
        --SELECT '     -> ' AS ' ', StartID, FORMAT(StartTime, 'HH:mm') AS Inicio, EndID, FORMAT(EndTime, 'HH:mm') AS Fin, PairType, DurationMinutes FROM #MarkingPairs;
		--SELECT *FROM #MarkingPairs ORDER BY StartTime
        DECLARE @TotalWorkMinutes DECIMAL(10,2) = 0, @TotalBreakMinutes DECIMAL(10,2) = 0;
        
        SET @HREF_HoursScheduled = dbo.CalculateHourDifferenceDecimal(@BreakStart,@BreakEnd);
        -- 1.7. Calcular minutos trabajados y de refrigerio
        SELECT @TotalWorkMinutes = SUM(DurationMinutes)
		FROM #MarkingPairs;
        PRINT '  -> 💼 Total Minutos LABOR (inicial): ' + ISNULL(CAST(@TotalWorkMinutes AS VARCHAR), '0');

         SET @BreakStart = @HREF_Begin; 
        SET @BreakEnd = @HREF_End;
        SET @HREF_HoursScheduled = ISNULL(dbo.CalculateHourDifferenceDecimal(@HREF_Begin, @HREF_End), 0);
        
        IF EXISTS (SELECT 1 FROM #MarkingPairs WHERE PairType = 'BREAK') 
        BEGIN
            PRINT '  -> ☕ Se encontraron marcaciones de refrigerio explícito.';
            
            -- Primero, sumar la duración de TODOS los descansos marcados
            DECLARE @SumOfMarkedBreaks DECIMAL(10,2);
            SELECT @SumOfMarkedBreaks = ISNULL(SUM(DurationMinutes), 0) 
            FROM #MarkingPairs 
            WHERE PairType = 'BREAK';
            PRINT '     -> Suma de descansos marcados: ' + CAST(@SumOfMarkedBreaks AS VARCHAR) + 'h.';
            PRINT '     -> Descanso programado: ' + CAST(@HREF_HoursScheduled AS VARCHAR) + 'h.';

            -- Comparar la suma con el programado y tomar el mayor
            IF @SumOfMarkedBreaks > @HREF_HoursScheduled
            BEGIN
                SET @TotalBreakMinutes = @SumOfMarkedBreaks;
                PRINT '     -> Decisión: Se toma el tiempo MARCADO (es mayor). Total a descontar: ' + CAST(@TotalBreakMinutes AS VARCHAR) + 'h.';
            END
            ELSE
            BEGIN
                SET @TotalBreakMinutes = @HREF_HoursScheduled;
                PRINT '     -> Decisión: Se toma el tiempo PROGRAMADO (es mayor o igual). Total a descontar: ' + CAST(@TotalBreakMinutes AS VARCHAR) + 'h.';
            END

            -- Para el log, obtener el inicio del primer descanso y el fin del último
            SELECT 
                @BreakStart = MIN(StartTime), 
                @BreakEnd = MAX(EndTime) 
            FROM #MarkingPairs 
            WHERE PairType = 'BREAK';
        END
        ELSE 
        BEGIN
            PRINT '  -> ☕ No hay refrigerio explícito. Calculando implícito/programado... ' +CAST(@TotalBreakMinutes AS VARCHAR);
            IF @HREF_HoursScheduled > 0 
            BEGIN
                SET @TotalBreakMinutes = @HREF_HoursScheduled;
                PRINT '     -> Usando refrigerio PROGRAMADO: ' + CAST(@TotalBreakMinutes AS VARCHAR) + 'h.';
            END
            ELSE IF(@HREF_Begin IS NULL AND @HREF_End IS NULL)
            BEGIN
                DECLARE @TotalWorkHours DECIMAL(5,2) = @TotalWorkMinutes;
                IF @TotalWorkHours >= @LunchThresholdHours AND @TotalWorkMinutes > 8
                    BEGIN
						SET @TotalBreakMinutes = 1;
						PRINT '     -> Usando refrigerio POR DEFECTO(HORAS MAYOR A 8) basado en horas trabajadas: ' + CAST(@TotalBreakMinutes AS VARCHAR) + 'h.';
					END
                ELSE IF @TotalWorkHours >= @LunchThresholdHours AND @TotalWorkMinutes > 4
						BEGIN
							SET @TotalBreakMinutes = @DefaultLunchLong_Minutes / 60.0;
							PRINT '     -> Usando refrigerio POR DEFECTO(HORAS MAYOR A 4) basado en horas trabajadas: ' + CAST(@TotalBreakMinutes AS VARCHAR) + 'h.';
						END
				ELSE
					BEGIN
						 SET @TotalBreakMinutes = 0;
						PRINT '     -> Usando refrigerio POR DEFECTO(HORAS MENOR A 4) basado en horas trabajadas: ' + CAST(@TotalBreakMinutes AS VARCHAR) + 'h.';
					END
				PRINT '     -> Usando refrigerio POR DEFECTO basado en horas trabajadas: ' + CAST(@TotalBreakMinutes AS VARCHAR) + 'h.';
            END
        END

        -- 1.8. Contingencias (Feriado, Vacaciones, Permisos)
        DECLARE @HldID INT, @VctID INT, @WacID INT;
        DECLARE @HoursContingency DECIMAL(5, 2) = 0, @HoursHoliday DECIMAL(5,2) = 0;
        
        SELECT TOP 1 @HldID = HldID FROM HmnHoliday WHERE HldDate = @TargetDate AND SecStatus = 1;
        IF @HldID IS NOT NULL BEGIN
            SET @HoursHoliday = CASE WHEN @HLAB_HoursRequired > 9.6 THEN 8 ELSE @HLAB_HoursRequired END;
            PRINT '  -> 🌴 Contingencia: FERIADO encontrado. Horas: ' + CAST(@HoursHoliday AS VARCHAR);
        END

        SELECT TOP 1 @VctID = HV.VctID FROM HmnVacationsDetail HVD INNER JOIN HmnVacations HV ON HV.VctID = HVD.VctID INNER JOIN HmnWorker WKR ON WKR.NtpID = HV.NtpID WHERE WKR.WkrID = @WkrID AND @TargetDate BETWEEN HVD.VcdDateInit AND HVD.VcdDateEnd AND HVD.SecStatus = 1 AND HV.VctApproved IN (2, 5) AND HVD.VcdStatus = 1 AND HVD.VcdCheck = 2;
        IF @VctID IS NOT NULL BEGIN
            SET @HoursContingency = @HLAB_HoursRequired;
            PRINT '  -> 🌴 Contingencia: VACACIONES encontradas. Horas: ' + CAST(@HoursContingency AS VARCHAR);
        END

        SELECT TOP 1 @WacID = WacID,
		@HoursContingency = CASE 
			WHEN ISNULL(WacTotalHours, 0) > 0 THEN WacTotalHours 
			ELSE IIF(ISNULL(TypeDeduct,1) = 2,0,@HLAB_HoursRequired)
		END
		FROM HmnWorkerAllowance WHERE WkrID = @WkrID AND @TargetDate BETWEEN CAST(WacBeginDate AS DATE) AND CAST(WacEndDate AS DATE) AND SecStatus = 1;
        IF @WacID IS NOT NULL PRINT '  -> 🌴 Contingencia: PERMISO/LICENCIA encontrada. Horas: ' + CAST(@HoursContingency AS VARCHAR);
		--SELECT * FROM HmnWorkerAllowance WHERE WkrID = @WkrID AND @TargetDate BETWEEN CAST(WacBeginDate AS DATE) AND CAST(WacEndDate AS DATE) AND SecStatus = 1;
		--SELECT * FROM GenDefinitionDetail WHERE DefID=1058
		-- 1.9. Ajustes Manuales
        DECLARE @HoursAdjusted DECIMAL(5,2) = 0;
        SELECT @HoursAdjusted = ISNULL(SUM(HoursToAdjust), 0) FROM dbo.HmnCacheAdjustment WHERE WkrID = @WkrID AND AdjustmentDate = @TargetDate AND SecStatus = 1;
        IF @HoursAdjusted <> 0 PRINT '  -> ✍️ Ajuste Manual encontrado: ' + CAST(@HoursAdjusted AS VARCHAR) + 'h.';

        PRINT '------------------------------------------------------------------------------------';
        -- ====================================================================================
        -- PASO 2: CÁLCULO DE HORAS FINALES
        -- ====================================================================================
        PRINT '🧮 PASO 2: Cálculo de Horas Finales';
        
        DECLARE @HoursWorkedGross DECIMAL(5, 2) = 0, @HoursLunch DECIMAL(5, 2) = 0, @HoursBalance DECIMAL(5, 2) = 0;
        
        SET @HoursWorkedGross = ISNULL(ROUND(@TotalWorkMinutes, 2),0);
        SET @HoursLunch = IIF(@HoursWorkedGross > @HoursLunch,ROUND(@TotalBreakMinutes, 2),0);
        PRINT '  -> Horas Brutas (Total Labor): ' + CAST(@HoursWorkedGross AS VARCHAR);
        PRINT '  -> Horas Refrigerio: ' + CAST(@HoursLunch AS VARCHAR);
        
        IF @HoursWorkedGross = 0 AND (@HoursContingency > 0 OR @HoursHoliday > 0) BEGIN
            SET @HoursWorkedGross = CASE WHEN @HoursContingency > 0 THEN @HoursContingency ELSE @HoursHoliday END;
            SET @HoursLunch = 0;
            PRINT '  -> ⚠️ Sin horas trabajadas, usando horas de contingencia. Brutas=' + CAST(@HoursWorkedGross AS VARCHAR) + ', Refrigerio=0';
        END
        
        SET @HoursBalance = IIF(@HoursWorkedGross > @HoursLunch, @HoursWorkedGross - @HoursLunch,@HoursWorkedGross);
        PRINT '  -> ⚖️ Horas Balance (Netas): ' + CAST(@HoursBalance AS VARCHAR);

        PRINT '------------------------------------------------------------------------------------';
        -- ====================================================================================
        -- PASO 3: MERGE EN LA TABLA DE CACHÉ
        -- ====================================================================================
        PRINT '💾 PASO 3: Realizando MERGE en HmnScheduleCache...';
		PRINT '			CONTRATO HECHO @AgtID '
        
		PRINT '			CONTRATO HECHO 2 @AgtID '+ CAST(@AgtID AS VARCHAR)
        DECLARE @OutputTbl TABLE (CacheID INT, ActionTaken VARCHAR(10));

        MERGE INTO dbo.HmnScheduleCache AS Target
        USING (SELECT 1 AS V) AS Source ON (Target.WkrID = @WkrID AND Target.ScheduleDate = @TargetDate)
        WHEN MATCHED AND Target.ValidationStatus <> 2 THEN
            UPDATE SET RangeDay = @RangeDay, SchID = @SchID, CceID = @CceID, AgtID = @AgtID, FirstInAttendance = @HLAB_Begin, LastOutAttendance = @HLAB_End, HoursRequired = @HLAB_HoursRequired, HoursWorkedGross = @HoursWorkedGross, HoursLunch = @HoursLunch, HoursBalance = @HoursBalance, HoursContingency = @HoursContingency, AllowanceID = COALESCE(@WacID,0), HoursAdjusted = @HoursAdjusted, HoursHoliday = @HoursHoliday, HldID = COALESCE(@HldID,0), IsNightShift = @IsNightShift, IsDistributionDone = 0, ValidationStatus = 0, UsrUpdateID = @UsrID, SecUpdate = GETDATE()
        WHEN NOT MATCHED BY TARGET AND (@HoursBalance > 0 OR @HoursContingency > 0) THEN
            INSERT (WkrID, ScheduleDate, RangeDay, SchID, CceID,AgtID, WkrName, AreID, FirstInAttendance, LastOutAttendance, HoursRequired,CmpID, PrsDocumentNumber, HoursWorkedGross, HoursLunch, HoursBalance, HoursContingency, AllowanceID, HoursAdjusted, HoursHoliday, HldID, IsNightShift, SecStatus, UsrCreateID) 
            VALUES (@WkrID, @TargetDate, @RangeDay, @SchID, @CceID,@AgtID, @WkrName, @WkrAreaID, @HLAB_Begin, @HLAB_End, @HLAB_HoursRequired,@CmpID,@PrsDocumentNumber, @HoursWorkedGross, @HoursLunch, @HoursBalance, @HoursContingency, COALESCE(@WacID,0), @HoursAdjusted, @HoursHoliday, @HldID, @IsNightShift, 1, @UsrID)
        OUTPUT inserted.CacheID, $action INTO @OutputTbl;

        -- ====================================================================================
        -- PASO 4: ACTUALIZAR DETALLES E HISTORIAL
        -- ====================================================================================
        DECLARE @CacheID INT, @Action VARCHAR(10);
        SELECT TOP 1 @CacheID = CacheID, @Action = ActionTaken FROM @OutputTbl;
        PRINT '  -> Acción MERGE: ' + ISNULL(@Action, 'NINGUNA') + '. CacheID afectado: ' + ISNULL(CAST(@CacheID AS VARCHAR), 'N/A');

		DECLARE @ChangesReconsideration INT = 0;
		SELECT @ChangesReconsideration = COUNT(MRC.CacheDetailID) FROM HmnMarkingReconsideration MRC
		RIGHT JOIN HmnScheduleCacheDetail SCD ON SCD.CacheDetailID = MRC.CacheDetailID
		WHERE SCD.CacheID = @CacheID AND MRC.MrkStatus = 1
        IF @CacheID IS NOT NULL AND @ChangesReconsideration =0 
		BEGIN
            PRINT '✍️ PASO 4: Actualizando Detalles e Historial para CacheID: ' + CAST(@CacheID AS VARCHAR);
            
            DELETE FROM dbo.HmnScheduleCacheDetail WHERE CacheID = @CacheID;
            PRINT '  -> Detalles anteriores eliminados.';
            INSERT INTO dbo.HmnScheduleCacheDetail (CacheID, WkrID, ScheduleDate, DetailType, BeginDateTime, EndDateTime, HoursCalculated, BeginMarkingID, EndMarkingID, BeginStatus,EndStatus)
            SELECT @CacheID, @WkrID, @TargetDate, 'LABOR', StartTime, EndTime, ROUND(DurationMinutes, 2), StartID, EndID , StartStatus, EndStatus FROM #MarkingPairs WHERE PairType = 'LABOR';
            PRINT '  -> ' + CAST(@@ROWCOUNT AS VARCHAR) + ' registro(s) de LABOR insertado(s).';
            IF @HoursLunch > 0 BEGIN
                IF EXISTS (SELECT 1 FROM #MarkingPairs WHERE PairType IN ('BREAK')) BEGIN
                    INSERT INTO dbo.HmnScheduleCacheDetail (CacheID, WkrID, ScheduleDate, DetailType, BeginDateTime, EndDateTime, HoursCalculated, BeginMarkingID, EndMarkingID, BeginStatus, EndStatus)
                    SELECT TOP 1 @CacheID, @WkrID, @TargetDate, 'REFRIGERIO', StartTime, EndTime, ROUND(DurationMinutes, 2), StartID, EndID, StartStatus, EndStatus FROM #MarkingPairs WHERE PairType IN ('BREAK') ORDER BY DurationMinutes DESC;
                    PRINT '  -> 1 registro de REFRIGERIO (marcado) insertado.';
                END
                ELSE IF @HREF_HoursScheduled > 0 BEGIN
                    INSERT INTO dbo.HmnScheduleCacheDetail (CacheID, WkrID, ScheduleDate, DetailType, BeginDateTime, EndDateTime, HoursCalculated) VALUES (@CacheID, @WkrID, @TargetDate, 'REFRIGERIO', @HREF_Begin, @HREF_End, @HREF_HoursScheduled);
                    PRINT '  -> 1 registro de REFRIGERIO (programado) insertado.';
                END
                ELSE BEGIN
                    INSERT INTO dbo.HmnScheduleCacheDetail (CacheID, WkrID, ScheduleDate, DetailType, BeginDateTime, EndDateTime, HoursCalculated) VALUES (@CacheID, @WkrID, @TargetDate, 'REFRIGERIO', NULL, NULL, @HoursLunch);
                    PRINT '  -> 1 registro de REFRIGERIO (por defecto) insertado.';
                END
            END

            INSERT INTO dbo.HmnCacheHistory (CacheID, WkrID, ScheduleDate, RangeDay, ChangeType, Observation, ChangedBy) VALUES (@CacheID, @WkrID, @TargetDate, @RangeDay, @Action, 'Sincronización diaria con análisis completo de marcaciones.', @UsrID);
            PRINT '  -> Registro de historial creado.';
		END
        COMMIT TRANSACTION;
        
        PRINT '====================================================================================';
        PRINT '📋 PASO 5: RESULTADO FINAL';
        PRINT '====================================================================================';
        --SELECT 
        --    @WkrID AS WkrID, @WkrName AS WkrName, @PrsDocumentNumber AS Documento, @TargetDate AS Fecha,
        --    CASE @RangeDay WHEN 1 THEN 'LU' WHEN 2 THEN 'MA' WHEN 3 THEN 'MI' WHEN 4 THEN 'JU' WHEN 5 THEN 'VI' WHEN 6 THEN 'SA' WHEN 7 THEN 'DO' END AS Dia,
        --    FORMAT(@HLAB_Begin, 'HH:mm:ss') AS 'H.ENTRADA', FORMAT(@FirstIn, 'HH:mm:ss') AS 'ENTRADA',
        --    FORMAT(@HLAB_End, 'HH:mm:ss') AS 'H.SALIDA', FORMAT(@LastOut, 'HH:mm:ss') AS 'SALIDA',
        --    FORMAT(@HoursWorkedGross, 'N2') + 'h' AS 'TBRUTO', FORMAT(@HoursLunch, 'N2') + 'h' AS 'REF',
        --    FORMAT(@HoursBalance, 'N2') + 'h' AS 'HTD', FORMAT(@BreakStart, 'HH:mm:ss') AS 'HI REF',
        --    FORMAT(@BreakEnd, 'HH:mm:ss') AS 'HS REF', FORMAT(@HLAB_HoursRequired, 'N2') + 'h' AS 'HLAB_HoursRequired';
            
        PRINT '✅ Proceso de sincronización diaria completado exitosamente.';

    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        
        PRINT '====================================================================================';
        PRINT '❌ ERROR en HmnCache_SyncDay: ' + ERROR_MESSAGE();
        PRINT '====================================================================================';
        RETURN;
    END CATCH;
END;
GO
--36975 nocturno, 57142 elder,  21897
--USE [SUNEXPERT_DEMO]
CREATE OR ALTER PROCEDURE HmnHoursWorked_updateCache  
--DECLARE 
		@WkrID INT = 23452,
        @DateFrom DATETIME = '2025-02-24',
        @DateTo DATETIME = '2025-03-02',
        @UsrID INT = 0
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @CurrentDate DATE = @DateFrom;

    WHILE @CurrentDate <= @DateTo
		BEGIN
			EXEC HmnCache_SyncDay @WkrID,@CurrentDate,@UsrID
			SET @CurrentDate = DATEADD(DAY, 1, @CurrentDate);
			PRINT '🎉 PROCESO COMPLETADO EXITOSAMENTE - ' + CAST(@CurrentDate AS VARCHAR(26));
		END

    PRINT '🎉 PROCESO COMPLETADO EXITOSAMENTE - TODOS LOS DÍAS PROCESADOS';
END
GO
CREATE OR ALTER PROCEDURE HmnMarking_GetMarkingByWorkerAndDate
    @WkrID INT,
    @StarTime DATETIME,
    @EndDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT DISTINCT MK.*,
        NtpFullName = ISNULL(NTP.NtpPaternalSurname, '') + ' ' + ISNULL(NTP.NtpMaternalSurname, '') + ' ' + ISNULL(NTP.NtpName, ''),
        PRS.PrsDocumentNumber,
        BieEquipmentName = BT.BieEquipment,
        StatusMarkingName = DEF.DedDescription,
        MrkRangeName = dbo.GetDayWeek(MK.MrkDateMarking),
        GA.AreName,
        CAST(MK.MrkMarking AS DATE) AS MrkDate,
        CONVERT(VARCHAR(5), CAST(MK.MrkMarking AS TIME), 108) AS MrkTime,
        (
            SELECT TOP 1 asi.SdwID
            FROM dbo.GetActiveScheduleInfo(MK.WkrID, CAST(MK.MrkMarking AS DATE)) asi
        ) AS SdwID,
        (
            SELECT TOP 1 asi.TypeTurno
            FROM dbo.GetActiveScheduleInfo(MK.WkrID, CAST(MK.MrkMarking AS DATE)) asi
        ) AS TypeTurno
    INTO #RESULT
    FROM HmnMarking MK
    LEFT JOIN HmnWorker WRK ON WRK.WkrID = MK.WkrID
    LEFT JOIN HmnAgreement AGT ON AGT.WkrID = WRK.WkrID AND AGT.AgtStatus = 1
    LEFT JOIN GenArea GA ON GA.AreID = AGT.AreID
    LEFT JOIN GenNaturalPerson AS NTP ON NTP.NtpID = WRK.NtpID
    LEFT JOIN GenPerson AS PRS ON PRS.PrsID = NTp.PrsID
    LEFT JOIN GenDefinitionDetail AS DEF ON MK.MrkStatusMarking = DEF.DedAbbreviation AND DEF.DefID = 1527
    LEFT JOIN GenDefinitionDetail AS DEF1 ON MK.MrkRange = DEF1.DedValue AND DEF1.DefID = 1524
    LEFT JOIN HmnBiometricEquipment AS BT ON BT.BieID = MK.BieID
    WHERE MK.SecStatus = 1
	  AND MK.WkrID = @WkrID
      AND MK.MrkMarking BETWEEN @StarTime AND @EndDate;

    -- Ahora sí, selecciona de la temporal y ordena
    SELECT * FROM #RESULT
    ORDER BY MrkID ASC;
END
GO
CREATE OR ALTER   PROCEDURE [dbo].[HmnHoursWorked_ReconsiderationHistory]
    @CacheDetailID BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
	ReconsiderationID,
	CacheDetailID,
	MrkScheduleDate AS MrkMarkingDate,
	MrkOldBeginDateTime AS MrkPrevEntryTime,
	MrkOldEndDateTime AS MrkPrevExitTime,
	MrkNewBeginDateTime AS MrkNewEntryTime,
	MrkNewEndDateTime AS MrkNewExitTime,
	MrkStatus,
	MrkRequestedBy,
	MrkRequestedAt,
	MrkObservation,
	SecStatus
	FROM HmnMarkingReconsideration 
	WHERE CacheDetailID = @CacheDetailID
	ORDER BY ReconsiderationID DESC
END
GO
CREATE OR ALTER   PROCEDURE [dbo].[HmnHoursWorked_CreateReconsideration]
  @CacheDetailID INT,
  @MrkScheduleDate DATE,
  @MrkOldBeginDateTime DATETIME,
  @MrkOldEndDateTime DATETIME,
  @MrkNewBeginDateTime DATETIME,
  @MrkNewEndDateTime DATETIME,
  @MrkObservation NVARCHAR(500),
  @MrkRequestedBy INT
AS
BEGIN

	UPDATE HmnMarkingReconsideration SET SecStatus = 0 WHERE CacheDetailID = @CacheDetailID AND MrkStatus != 2
	DECLARE @Date DATE,@WkrID INT;
	SELECT @Date = SCD.ScheduleDate,@WkrID = SCH.WkrID FROM HmnScheduleCacheDetail SCD 
	INNER JOIN HmnScheduleCache SCH ON SCH.CacheID = SCH.CacheID
	WHERE SCD.CacheDetailID = @CacheDetailID

	  INSERT INTO HmnMarkingReconsideration (
		CacheDetailID,
		MrkScheduleDate,
		MrkOldBeginDateTime,
		MrkOldEndDateTime,
		MrkNewBeginDateTime,
		MrkNewEndDateTime,
		MrkObservation,
		MrkRequestedBy,
		MrkRequestedAt,
		MrkStatus
	  )
	  VALUES (
		@CacheDetailID,
		@MrkScheduleDate,
		@MrkOldBeginDateTime,
		@MrkOldEndDateTime,
		@MrkNewBeginDateTime,
		@MrkNewEndDateTime,
		@MrkObservation,
		@MrkRequestedBy,
		GETDATE(),
		1 -- 1:APLICADA
	  );

	  EXEC HmnCache_SyncDay @WkrID,@Date,@MrkRequestedBy;
  SELECT SCOPE_IDENTITY() AS ReconsiderationID;
END
GO
--revertir reconsideracion
CREATE OR ALTER   PROCEDURE [dbo].[HmnHoursWorked_RevertReconsideration]
  @ReconsiderationID INT,
  @RequestedBy INT
AS
BEGIN
	IF(EXISTS(SELECT 1 FROM HmnMarkingReconsideration WHERE ReconsiderationID = @ReconsiderationID AND SecStatus = 2))
	BEGIN
	 RAISERROR ('La reconsideración esta validada, no puede revertirse, comuniquese con su jefe',16,1)
	 RETURN;
	END
	UPDATE HmnMarkingReconsideration SET SecStatus = 0 , MrkRequestedBy = @RequestedBy WHERE ReconsiderationID = @ReconsiderationID AND MrkStatus != 2
	DECLARE @Date DATE,@WkrID INT;
	SELECT @Date = SCD.ScheduleDate,@WkrID = SCH.WkrID FROM HmnMarkingReconsideration RC
	INNER JOIN HmnScheduleCacheDetail SCD ON SCD.CacheDetailID = RC.CacheDetailID
	INNER JOIN HmnScheduleCache SCH ON SCH.CacheID = SCH.CacheID
	WHERE RC.ReconsiderationID = @ReconsiderationID

	  EXEC HmnCache_SyncDay @WkrID,@Date,@RequestedBy;
  SELECT SCOPE_IDENTITY() AS ReconsiderationID;
END
--SELECT * FROM GenArea WHERE AreName LIKE '%fresc%'
--congelado 19,54,55
--DECLARE 
--    @DateFrom DATE = '2025-02-24',
--    @DateTo DATE = '2025-03-02',
--    @UsrID INT = 0,
--	@AreID INT = 55;

---- Tabla temporal para los trabajadores activos en el rango
--DECLARE @Trabajadores TABLE (
--    WkrID INT
--);

---- Insertar trabajadores con contratos activos en el rango
--INSERT INTO @Trabajadores (WkrID)
--SELECT DISTINCT WKR.WkrID
--FROM HmnWorkert WKR
--INNER JOIN HmnAgreement AGT ON AGT.WkrID = WKR.WkrID
--WHERE 
--    ISNULL(NULLIF(AGT.AgtTerminationDate, '1900-01-01'), 
--           NULLIF(AGT.AgtEndDate, '1900-01-01')) >= @DateFrom
--    AND AGT.AgtBeginDate <= @DateTo AND AGT.AreID = @AreID AND AGT.SecStatus = 1;

---- Variables de control
--DECLARE @CurrentDate DATE;
--DECLARE @WkrID INT;

---- Cursor para recorrer cada trabajador
--DECLARE Trabajadores_Cursor CURSOR FOR
--SELECT WkrID FROM @Trabajadores;

--OPEN Trabajadores_Cursor;
--FETCH NEXT FROM Trabajadores_Cursor INTO @WkrID;

--WHILE @@FETCH_STATUS = 0
--BEGIN
--    SET @CurrentDate = @DateFrom;

--    WHILE @CurrentDate <= @DateTo
--    BEGIN
--        -- Ejecutar el procedimiento por día
--        EXEC HmnCache_SyncDay @WkrID, @CurrentDate, @UsrID;

--        PRINT '✅ Procesado: ' + CAST(@WkrID AS VARCHAR(10)) + ' | Fecha: ' + CAST(@CurrentDate AS VARCHAR(20));

--        SET @CurrentDate = DATEADD(DAY, 1, @CurrentDate);
--    END

--    FETCH NEXT FROM Trabajadores_Cursor INTO @WkrID;
--END

--CLOSE Trabajadores_Cursor;
--DEALLOCATE Trabajadores_Cursor;

--PRINT '🎉 TODOS LOS TRABAJADORES PROCESADOS EXITOSAMENTE';

GO
ALTER   PROCEDURE [dbo].[HmnAttendance_GenerateDistributionReport]
	@InitDate DATE,          -- Fecha inicial
    @EndDate DATE,           -- Fecha final
    @WkrID INT , -- 0 para todos los trabajadores en el rango
	@AreID INT = 0,
    @compensation TINYINT = 0, -- 0 = Distribución detallada, 1 = compensación
    @UserID INT =0, -- ID del usuario que ejecuta el proceso
    @DebugMode BIT = 0 -- 1 para activar los mensajes de depuración
AS
--DECLARE
--	@InitDate DATE = '2025-07-28',
--    @EndDate DATE = '2025-08-03',
--    @WkrID INT = 57142, -- 0 para todos los trabajadores en el rango
--	@AreID INT = 0,
--    @compensation TINYINT = 0, -- 0 = Distribución detallada, 1 = compensación
--    @UserID INT =0, -- ID del usuario que ejecuta el proceso
--    @DebugMode BIT = 1 ;-- 1 para activar los mensajes de depuración
BEGIN
    SET NOCOUNT ON;

    -- ======================================================================
    -- SECCIÓN DE CONFIGURACIÓN Y CONSTANTES
    -- ======================================================================
    DECLARE @JournalHour      DECIMAL(14, 2) = 48.00,
            @Overtime25Limit  DECIMAL(14, 2) = 2.00,
            @NightStartHour   TIME = '22:00:00',
            @NightEndHour     TIME = '06:00:00';

    IF @DebugMode = 1 PRINT '--- INICIO DEL PROCESO DE DISTRIBUCIÓN V7 (HYBRID) ---';
    IF @DebugMode = 1 PRINT 'Parámetros: Fecha Inicio=' + CONVERT(VARCHAR, @InitDate) + ', Fecha Fin=' + CONVERT(VARCHAR, @EndDate) + ', WkrID=' + CAST(@WkrID AS VARCHAR);

    -- ======================================================================
    -- PASO 1: TABLAS TEMPORALES
    -- ======================================================================
    IF OBJECT_ID('tempdb..#CacheData') IS NOT NULL DROP TABLE #CacheData;
    IF OBJECT_ID('tempdb..#CacheDetail') IS NOT NULL DROP TABLE #CacheDetail;
    IF OBJECT_ID('tempdb..#DistributionResult') IS NOT NULL DROP TABLE #DistributionResult;
    IF OBJECT_ID('tempdb..#WorkerSummary') IS NOT NULL DROP TABLE #WorkerSummary;
    IF OBJECT_ID('tempdb..#TempDistribution') IS NOT NULL DROP TABLE #TempDistribution;
	IF OBJECT_ID('tempdb..#ErrorsDistribution') IS NOT NULL DROP TABLE #ErrorsDistribution;
	CREATE TABLE #ErrorsDistribution (
		WkrID INT,
		PrsDocumentNumber INT,
		WkrName VARCHAR(100),
		ScheduleDate DATE,
		BeginMk DATETIME,
		BeginStatus VARCHAR(4),
		EndMk DATETIME,
		EndStatus VARCHAR(4)
	);
    CREATE TABLE #CacheData (
        CacheID INT, WkrID INT, ScheduleDate DATE, IsNightShift TINYINT, InitWork DATETIME, EndWork DATETIME, HoursWorkedNet DECIMAL(14, 2),
        IsHoliday BIT DEFAULT 0, IsSeventhDay BIT DEFAULT 0, IsVacation BIT DEFAULT 0, IsContingency BIT DEFAULT 0, DailyAvgRequired DECIMAL(14, 2) DEFAULT 0,
        Deficit DECIMAL(14, 2) DEFAULT 0, Surplus DECIMAL(14, 2) DEFAULT 0, Ext25 DECIMAL(14,2) DEFAULT 0, Ext35 DECIMAL(14,2) DEFAULT 0,
        ContingencyID INT DEFAULT 0, HoursContingency DECIMAL(14,2) DEFAULT 0, TypeDeduct BIT DEFAULT 0, ProcessDay BIT DEFAULT 1, PRIMARY KEY (WkrID, ScheduleDate)
    );
    CREATE TABLE #CacheDetail (CacheID INT,CacheDetailID BIGINT, MkrIn DATETIME, MkrOut DATETIME,TimeFloat DECIMAL(14,2), StatusInterval VARCHAR(14));
    CREATE TABLE #DistributionResult (
        WkrID INT, ScheduleDate DATE, TypeSupend VARCHAR(2), HoursAllow DECIMAL(12,2), Horas_Trab DECIMAL(14, 2) DEFAULT 0, Horas_Extras DECIMAL(14, 2) DEFAULT 0,
        H_Extras25 DECIMAL(14, 2) DEFAULT 0, H_Extras35 DECIMAL(14, 2) DEFAULT 0, HExtras_Dobles DECIMAL(14, 2) DEFAULT 0, HTrab_Noct DECIMAL(14, 2) DEFAULT 0,
        HExtras_Noct25 DECIMAL(14, 2) DEFAULT 0, HExtras_Noct35 DECIMAL(14, 2) DEFAULT 0, Descanso_Feriado VARCHAR(2) DEFAULT '00'
    );
    CREATE TABLE #WorkerSummary (WkrID INT PRIMARY KEY, AdjustedAvgHours DECIMAL(14,2));
    CREATE TABLE #TempDistribution (
        ScheduleDate DATE PRIMARY KEY, WkrID INT, HTrab DECIMAL(14,2), FinalExt25 DECIMAL(14,2) DEFAULT 0, FinalExt35 DECIMAL(14,2) DEFAULT 0
    );

    IF @DebugMode = 1 PRINT '[PASO 1] Tablas temporales creadas.';

    -- ======================================================================
    -- PASO 2: POBLAR, NORMALIZAR Y CLASIFICAR DATOS
    -- ======================================================================
	INSERT INTO #CacheData (CacheID, WkrID, ScheduleDate, IsNightShift, InitWork, EndWork, HoursWorkedNet, IsHoliday, IsVacation, IsContingency, ContingencyID, HoursContingency, ProcessDay)
    SELECT C.CacheID, C.WkrID, C.ScheduleDate, C.IsNightShift, C.FirstInAttendance, C.LastOutAttendance, 
		--horas trabajadas
		IIF(C.HoursBalance > C.HoursHoliday,C.HoursBalance,C.HoursHoliday),
		--horas vacaciones
        CASE WHEN C.HldID IS NOT NULL AND C.HldID > 0 THEN 1 ELSE 0 END, CASE WHEN C.VctID IS NOT NULL AND C.VctID > 0 THEN 1 ELSE 0 END,
		--horas contingencia
        CASE WHEN C.AllowanceID IS NOT NULL AND C.AllowanceID > 0 AND C.HoursContingency > 0 THEN 1 ELSE 0 END, ISNULL(C.AllowanceID, 0), ISNULL(C.HoursContingency, 0),
        CASE WHEN C.FirstInAttendance IS NULL AND C.LastOutAttendance IS NULL AND (C.HldID IS NULL OR C.HldID = 0) AND (C.AllowanceID IS NULL OR C.AllowanceID = 0) AND ISNULL(C.HoursContingency, 0) <= 0 THEN 0 ELSE 1 END
    FROM dbo.HmnScheduleCache C WITH (NOLOCK) WHERE C.ScheduleDate BETWEEN @InitDate AND @EndDate AND (@WkrID = 0 OR C.WkrID = @WkrID) AND (@AreID = 0 OR C.AreID = @AreID);
	IF(@DebugMode = 1 ) SELECT '[PASO 2] Insert CacheData' AS CacheData,* FROM #CacheData

    INSERT INTO #CacheDetail(CacheDetailID,CacheID, MkrIn, MkrOut,TimeFloat, StatusInterval)
    SELECT 
	SCD.CacheDetailID,
	SCD.CacheID, 
	ISNULL(RC.MrkNewBeginDateTime, SCD.BeginDateTime),
	ISNULL(RC.MrkNewEndDateTime, SCD.EndDateTime),
	IIF(RC.CacheDetailID IS NULL,SCD.HoursCalculated,dbo.CalculateHourDifferenceDecimal(RC.MrkNewBeginDateTime,RC.MrkNewEndDateTime)) AS HoursCalculated,
	DetailType 
	FROM HmnScheduleCacheDetail SCD 
	INNER JOIN dbo.HmnScheduleCache C WITH (NOLOCK) ON C.CacheID = SCD.CacheID
	LEFT JOIN HmnMarkingReconsideration RC
					ON RC.CacheDetailID = SCD.CacheDetailID AND RC.SecStatus = 1
	WHERE C.ScheduleDate BETWEEN @InitDate AND @EndDate AND (@WkrID = 0 OR C.WkrID = @WkrID) AND (@AreID = 0 OR C.AreID = @AreID);
	IF(@DebugMode = 1) SELECT 'CACHE DETAIL antes de update', * FROM #CacheDetail ORDER BY MkrIn 

;-- Paso 1: detectar CacheIDs con solo 1 fila LABOR (y sin reconsideración)
WITH CacheConUnSoloLabor AS (
	SELECT 
		CD.CacheID,
		COUNT(*) AS LaborCount
	FROM #CacheDetail CD
	WHERE CD.StatusInterval = 'LABOR'
	GROUP BY CD.CacheID
	HAVING COUNT(*) = 1
),
RangosValidos AS (
	SELECT 
		CD.CacheID,
		MIN(CD.MkrIn) AS MinEntrada,
		MAX(CD.MkrOut) AS MaxSalida
	FROM #CacheDetail CD
	WHERE CD.StatusInterval = 'LABOR'
	GROUP BY CD.CacheID
),
RangosAjustados AS (
	SELECT 
		R.CacheID,
		CASE 
			WHEN R.MinEntrada < CD.InitWork THEN CD.InitWork 
			ELSE R.MinEntrada 
		END AS EntradaFinal,
		CASE 
			WHEN R.MaxSalida > CD.EndWork THEN CD.EndWork 
			ELSE R.MaxSalida 
		END AS SalidaFinal
	FROM RangosValidos R
	JOIN #CacheData CD ON R.CacheID = CD.CacheID
	JOIN CacheConUnSoloLabor C1 ON R.CacheID = C1.CacheID
)

UPDATE CD
SET 
	CD.MkrIn = R.EntradaFinal,
	CD.MkrOut = R.SalidaFinal,
	CD.TimeFloat = dbo.CalculateHourDifferenceDecimal(R.EntradaFinal, R.SalidaFinal)
FROM #CacheDetail CD
JOIN RangosAjustados R ON CD.CacheID = R.CacheID
WHERE CD.StatusInterval = 'LABOR'
  AND NOT EXISTS (
		SELECT 1 
		FROM HmnMarkingReconsideration RC 
		WHERE RC.CacheDetailID = CD.CacheDetailID AND RC.SecStatus = 1
  );
  -- Paso 1: calcular entradas y salidas por CacheID (como siempre)
;WITH RangosPorCache AS (
	SELECT 
		CD.CacheID,
		MIN(CD.MkrIn) AS MinEntrada,
		MAX(CD.MkrOut) AS MaxSalida
	FROM #CacheDetail CD
	WHERE CD.StatusInterval = 'LABOR'
	GROUP BY CD.CacheID
),
RangosAjustados AS (
	SELECT 
		R.CacheID,
		CASE 
			WHEN R.MinEntrada < CD.InitWork THEN CD.InitWork 
			ELSE R.MinEntrada 
		END AS EntradaFinal,
		CASE 
			WHEN R.MaxSalida > CD.EndWork THEN CD.EndWork 
			ELSE R.MaxSalida 
		END AS SalidaFinal
	FROM RangosPorCache R
	JOIN #CacheData CD ON CD.CacheID = R.CacheID
)

-- Paso 2: actualizar cada fila LABOR que NO tenga reconsideración activa
UPDATE CD
SET 
	CD.MkrIn = 
		CASE 
			WHEN CD.MkrIn < RA.EntradaFinal THEN RA.EntradaFinal 
			ELSE CD.MkrIn 
		END,
	CD.MkrOut = 
		CASE 
			WHEN CD.MkrOut > RA.SalidaFinal THEN RA.SalidaFinal 
			ELSE CD.MkrOut 
		END,
	CD.TimeFloat = dbo.CalculateHourDifferenceDecimal(
		CASE 
			WHEN CD.MkrIn < RA.EntradaFinal THEN RA.EntradaFinal 
			ELSE CD.MkrIn 
		END,
		CASE 
			WHEN CD.MkrOut > RA.SalidaFinal THEN RA.SalidaFinal 
			ELSE CD.MkrOut 
		END
	)
FROM #CacheDetail CD
JOIN RangosAjustados RA ON CD.CacheID = RA.CacheID
WHERE CD.StatusInterval = 'LABOR'
  AND NOT EXISTS (
		SELECT 1 FROM HmnMarkingReconsideration RC 
		WHERE RC.CacheDetailID = CD.CacheDetailID AND RC.SecStatus = 1
  );




	IF (@DebugMode = 1) SELECT 'CACHE DETAIL despues de update' AS PASO, * FROM #CacheDetail ORDER BY MkrIn ASC

	IF(@DebugMode = 1 ) SELECT '[PASO 2.1] Insert CacheDetail' AS CacheData,* FROM #CacheDetail ORDER BY MkrIn ASC

	
    -- Normalización de Intervalos [PASO 2.2]
    IF OBJECT_ID('tempdb..#NormalizedDetails') IS NOT NULL DROP TABLE #NormalizedDetails;
    CREATE TABLE #NormalizedDetails (CacheID INT, MkrIn DATETIME, MkrOut DATETIME, StatusInterval VARCHAR(14));
    WITH LaborToSplit AS (
        SELECT L.CacheID, L.MkrIn AS LaborStart, L.MkrOut AS LaborEnd, R.MkrIn AS RefrigerioStart, R.MkrOut AS RefrigerioEnd
        FROM #CacheDetail L JOIN #CacheDetail R ON L.CacheID = R.CacheID
        WHERE L.StatusInterval = 'LABOR' AND R.StatusInterval = 'REFRIGERIO' AND R.MkrIn > L.MkrIn AND R.MkrOut < L.MkrOut
          AND (SELECT COUNT(1) FROM #CacheDetail C2 WHERE C2.CacheID = L.CacheID AND C2.StatusInterval = 'LABOR') = 1
    )
    INSERT INTO #NormalizedDetails (CacheID, MkrIn, MkrOut, StatusInterval)
    SELECT CacheID, LaborStart, RefrigerioStart, 'LABOR' FROM LaborToSplit UNION ALL SELECT CacheID, RefrigerioEnd, LaborEnd, 'LABOR' FROM LaborToSplit;
    INSERT INTO #NormalizedDetails (CacheID, MkrIn, MkrOut, StatusInterval)
    SELECT DISTINCT R.CacheID, R.MkrIn, R.MkrOut, R.StatusInterval FROM #CacheDetail R JOIN #NormalizedDetails N ON R.CacheID = N.CacheID WHERE R.StatusInterval = 'REFRIGERIO';
    DELETE FROM #CacheDetail WHERE CacheID IN (SELECT DISTINCT CacheID FROM #NormalizedDetails);
	
	
	INSERT INTO #CacheDetail (CacheID, MkrIn, MkrOut,TimeFloat, StatusInterval) 
	SELECT CacheID, MkrIn, MkrOut,dbo.CalculateHourDifferenceDecimal(MkrIn, MkrOut), StatusInterval FROM #NormalizedDetails;
	
	IF(@DebugMode = 1 ) SELECT * FROM #NormalizedDetails
    DROP TABLE #NormalizedDetails;
    IF @DebugMode = 1 PRINT '[PASO 2.2] Intervalos de LABOR normalizados.';

    -- Lógica de negocio sobre datos
    UPDATE CD SET TypeDeduct = ISNULL(WA.TypeDeduct, 1) FROM #CacheData CD JOIN HmnWorkerAllowance WA ON CD.ContingencyID = WA.WacID WHERE CD.IsContingency = 1;
 --   UPDATE #CacheData 
	--SET HoursWorkedNet = HoursWorkedNet +  HoursContingency 
	--WHERE IsContingency = 1 AND TypeDeduct = 1;
	IF @DebugMode = 1 SELECT '[PASO 2.45] #CacheData actualizado2' AS Debug, * FROM #CacheData

    IF @DebugMode = 1 PRINT '[PASO 2.3] Contingencias y deducciones aplicadas.';

    -- ======================================================================
    -- PASO 3: LÓGICA DE COMPENSACIÓN Y DISTRIBUCIÓN
    -- ======================================================================
    DECLARE @CurrentWkrID INT;
    DECLARE WorkerCursor CURSOR LOCAL FAST_FORWARD FOR SELECT DISTINCT WkrID FROM #CacheData WHERE ProcessDay = 1;
    OPEN WorkerCursor; FETCH NEXT FROM WorkerCursor INTO @CurrentWkrID;

    WHILE @@FETCH_STATUS = 0
    BEGIN
        IF @DebugMode = 1 PRINT '==================================================================================';
        IF @DebugMode = 1 PRINT '[PASO 3] PROCESANDO TRABAJADOR WkrID: ' + CAST(@CurrentWkrID AS VARCHAR);

		INSERT INTO #ErrorsDistribution (
			WkrID, PrsDocumentNumber, WkrName, ScheduleDate,
			BeginMk, EndMk, BeginStatus, EndStatus
		)
		SELECT 
			CHD.WkrID,
			CHD.PrsDocumentNumber,
			CHD.WkrName,
			CHD.ScheduleDate,
			MKIN.MrkMarking,
			MKOUT.MrkMarking,
			SCD.BeginStatus,
			SCD.EndStatus
		FROM HmnScheduleCacheDetail SCD
		INNER JOIN HmnScheduleCache CHD ON CHD.CacheID = SCD.CacheID
		INNER JOIN HmnMarking MKIN ON MKIN.MrkID = SCD.BeginMarkingID
		INNER JOIN HmnMarking MKOUT ON MKOUT.MrkID = SCD.EndMarkingID
		LEFT JOIN HmnMarkingReconsideration RC 
			ON RC.CacheDetailID = SCD.CacheDetailID AND RC.SecStatus = 1
		WHERE (SCD.BeginStatus IN ('IE','IS') OR SCD.EndStatus IN ('IE','IS'))
		  AND CHD.WkrID = @CurrentWkrID
		  AND RC.CacheDetailID IS NULL; 

			IF @DebugMode = 1  SELECT * FROM #ErrorsDistribution
		IF(EXISTS(
			SELECT 1
			FROM #ErrorsDistribution EDT
			WHERE EDT.WkrID = @CurrentWkrID
		))
		BEGIN
			-- Registrar el error
			
        
			IF @DebugMode = 1 PRINT '[ERROR] Trabajador ' + CAST(@CurrentWkrID AS VARCHAR) + ' tiene inconsistencias. Saltando procesamiento.';
			UPDATE C
				SET 
					C.HoursRequired = ISNULL(C.HoursBalance, 0),
					C.HoursExtra = 0,
					C.Compensate = @compensation,
					C.HoursExtra25 = 0,
					C.HoursExtra35 = 0,
					C.HoursExtraDouble = 0,
					C.HoursNight = 0,
					C.HoursExtraNight25 = 0,
					C.HoursExtraNight35 = 0,
					C.HoursExtraNightDouble = 0,
					C.IsDistributionDone = 1,
					C.UsrUpdateID = @UserID,
					C.SecUpdate = GETDATE()
				FROM dbo.HmnScheduleCache C
				JOIN #CacheData D ON C.WkrID = D.WkrID AND C.ScheduleDate = D.ScheduleDate
				WHERE C.ValidationStatus != 2;
			-- ? AVANZAR AL SIGUIENTE TRABAJADOR ANTES DE CONTINUE
			FETCH NEXT FROM WorkerCursor INTO @CurrentWkrID;
			CONTINUE;
		END

        -- Subpaso 3.1: Jornada promedio y séptimo día
        DECLARE @WorkingDays INT = (SELECT COUNT(1) FROM #CacheData WHERE WkrID = @CurrentWkrID AND ProcessDay = 1 AND IsVacation = 0);
        IF @WorkingDays = 7
        BEGIN
            DECLARE @SeventhDayDate DATE = (SELECT MAX(ScheduleDate) FROM #CacheData WHERE WkrID = @CurrentWkrID AND ProcessDay = 1 AND IsVacation = 0);
            UPDATE #CacheData 
				SET IsSeventhDay = 1 
			WHERE WkrID = @CurrentWkrID AND ScheduleDate = @SeventhDayDate;
            IF @DebugMode = 1 PRINT '  [3.1] Séptimo día detectado en fecha: ' + CONVERT(VARCHAR, @SeventhDayDate);
        END
        DECLARE @DaysForAvgCalc INT = (SELECT COUNT(1) FROM #CacheData WHERE WkrID = @CurrentWkrID AND ProcessDay = 1 AND IsVacation = 0 AND IsSeventhDay = 0);
        DECLARE @AvgDailyHours DECIMAL(14, 2) = @JournalHour / NULLIF(@DaysForAvgCalc, 0);
        SET @AvgDailyHours = ISNULL(@AvgDailyHours, 8.00);
        UPDATE #CacheData SET DailyAvgRequired = @AvgDailyHours WHERE WkrID = @CurrentWkrID;
        IF @DebugMode = 1 PRINT '  [3.1] Jornada promedio calculada: ' + CAST(@AvgDailyHours AS VARCHAR) + ' en base a ' + CAST(@DaysForAvgCalc AS VARCHAR) + ' días.';

			--actualizacion de horas netas
	UPDATE CD
	SET HoursWorkedNet = CASE
							WHEN ((SELECT ISNULL(SUM(D.TimeFloat), 0)
								FROM #CacheDetail D
								WHERE D.CacheID = CD.CacheID) = 0 AND IsSeventhDay =1) THEN 0
							ELSE IIF(
								((
								SELECT ISNULL(SUM(D.TimeFloat), 0)
								FROM #CacheDetail D
								WHERE D.CacheID = CD.CacheID
							) - (
								SELECT ISNULL(SUM(dbo.CalculateHourDifferenceDecimal(D.MkrIn,D.MkrOut)), 0)
								FROM #CacheDetail D
								WHERE D.CacheID = CD.CacheID AND D.StatusInterval = 'REFRIGERIO'
							) >= HoursContingency AND CD.InitWork IS NOT NULL)
								,(
									SELECT ISNULL(SUM(D.TimeFloat), 0)
									FROM #CacheDetail D
									WHERE D.CacheID = CD.CacheID
								) - (
									SELECT ISNULL(SUM(dbo.CalculateHourDifferenceDecimal(D.MkrIn,D.MkrOut)), 0)
									FROM #CacheDetail D
									WHERE D.CacheID = CD.CacheID AND D.StatusInterval = 'REFRIGERIO'
								),IIF(CD.IsHoliday = 1,HoursWorkedNet,HoursContingency))
							END
	FROM #CacheData CD;
	IF @DebugMode = 1 PRINT '[PASO 2.4] Horas trabajadas netas actualizadas en #CacheData según detalles LABOR.';
	IF @DebugMode = 1 SELECT '[PASO 2.4] #CacheData actualizado' AS Debug, * FROM #CacheData

        -- Subpaso 3.2: Déficit y excedentes iniciales
        UPDATE #CacheData
        SET Deficit = CASE WHEN HoursWorkedNet < DailyAvgRequired THEN DailyAvgRequired - HoursWorkedNet ELSE 0 END,
            Surplus = CASE WHEN HoursWorkedNet > DailyAvgRequired THEN HoursWorkedNet - DailyAvgRequired ELSE 0 END,
            Ext25 = CASE WHEN (HoursWorkedNet - DailyAvgRequired) > @Overtime25Limit THEN @Overtime25Limit ELSE IIF(HoursWorkedNet - DailyAvgRequired > 0, HoursWorkedNet - DailyAvgRequired, 0) END,
            Ext35 = CASE WHEN (HoursWorkedNet - DailyAvgRequired) - @Overtime25Limit > 0 THEN (HoursWorkedNet - DailyAvgRequired) - @Overtime25Limit ELSE 0 END
        WHERE WkrID = @CurrentWkrID AND ProcessDay = 1 AND IsHoliday = 0 AND IsSeventhDay = 0 AND IsVacation = 0;
        IF @DebugMode = 1 PRINT '  [3.2] Déficit y excedentes iniciales calculados.';
        IF @DebugMode = 1 SELECT 'Datos Pre-Compensación' as 'Debug', * FROM #CacheData WHERE WkrID = @CurrentWkrID ORDER BY ScheduleDate;

        -- Subpaso 3.3: Compensación
        DELETE FROM #TempDistribution;
        INSERT INTO #TempDistribution (ScheduleDate, WkrID, HTrab, FinalExt25, FinalExt35)
        SELECT ScheduleDate, WkrID, 
			IIF(
				HoursWorkedNet > 0,
				IIF(DailyAvgRequired > HoursWorkedNet AND @compensation = 0, HoursWorkedNet, DailyAvgRequired),
				HoursContingency),
			IIF(@compensation = 0,IIF(IsHoliday = 1 ,0,Ext25), 0), 
			IIF(@compensation = 0,IIF(IsHoliday = 1 ,0,Ext35),0)
        FROM #CacheData WHERE WkrID = @CurrentWkrID AND ProcessDay = 1 AND IsSeventhDay = 0 AND IsVacation = 0 AND (IsHoliday = 0 OR (IsHoliday = 1 AND InitWork IS NULL));
		
		IF(@DebugMode = 1) SELECT 'TABLE XD'AS COMPENSATE, * FROM #CacheData

		DECLARE @TotalDeficit DECIMAL(14, 2), @TotalExtras25 DECIMAL(14, 2), @TotalExtras35 DECIMAL(14, 2);
        SELECT 
		@TotalDeficit = SUM(Deficit),
		@TotalExtras25 = SUM(Ext25),
		@TotalExtras35 = SUM(Ext35)
		FROM #CacheData 
		WHERE WkrID = @CurrentWkrID AND ProcessDay = 1 AND IsHoliday = 0 AND IsSeventhDay = 0;

        IF @DebugMode = 1 PRINT '  Déficit total a compensar: ' + CAST(ISNULL(@TotalDeficit, 0) AS VARCHAR);
		IF(@compensation = 0)
		BEGIN
		DECLARE @RemainingDeficit DECIMAL(14,2) = ISNULL(@TotalDeficit, 0);
		DECLARE @RemainingExtras25 DECIMAL(14,2) = ISNULL(@TotalExtras25, 0);
		DECLARE @RemainingExtras35 DECIMAL(14,2) = ISNULL(@TotalExtras35, 0);
        IF @DebugMode = 1 PRINT '  [3.3] INICIO COMPENSACIÓN. Déficit total a cubrir: ' + CAST(ISNULL(@TotalDeficit,0) AS VARCHAR);
        IF @RemainingDeficit > 0
		BEGIN
			IF @DebugMode = 1 PRINT '--- COMPENSANDO CON EXTRAS 35% ---';

			-- Procesamos días con horas 35% (de mayor a menor)
			DECLARE DayCursor35 CURSOR LOCAL FAST_FORWARD FOR 
				SELECT ScheduleDate, Ext35
				FROM #CacheData
				WHERE WkrID = @CurrentWkrID AND ProcessDay = 1 AND IsHoliday = 0 AND IsSeventhDay = 0 AND Ext35 > 0
				ORDER BY Ext35 DESC; -- Días con más horas 35% primero

			DECLARE @CurrentDate35 DATE, @CurrentExt35 DECIMAL(14,2);

			OPEN DayCursor35;
			FETCH NEXT FROM DayCursor35 INTO @CurrentDate35, @CurrentExt35;

			WHILE @@FETCH_STATUS = 0 AND @RemainingDeficit > 0 AND @RemainingExtras35 > 0
			BEGIN
				DECLARE @Compensation35 DECIMAL(14,2) = 
					CASE 
						WHEN @CurrentExt35 >= @RemainingDeficit THEN @RemainingDeficit
						ELSE @CurrentExt35
					END;
				IF @DebugMode = 1 PRINT '	--- DATE ---- X35  ' + CAST(@CurrentDate35 AS VARCHAR);
				-- Actualizamos el déficit y las horas disponibles
				SET @RemainingDeficit = @RemainingDeficit - @Compensation35;
				SET @RemainingExtras35 = @RemainingExtras35 - @Compensation35;
    
				IF @DebugMode = 1 PRINT '	--- DATE ----X35  ' + CAST(@CurrentDate35 AS VARCHAR);

				-- Actualizamos las horas para este día en los resultados
				UPDATE #TempDistribution
				SET 
					FinalExt35 = FinalExt35 - @Compensation35,
					HTrab = HTrab + @Compensation35
				WHERE WkrID = @CurrentWkrID AND ScheduleDate = @CurrentDate35;
    
				IF @DebugMode = 1 
					PRINT '  Día ' + CONVERT(VARCHAR, @CurrentDate35, 103) + 
						  ': Compensadas ' + CAST(@Compensation35 AS VARCHAR) + 
						  ' horas 35%. Déficit restante: ' + CAST(@RemainingDeficit AS VARCHAR);
    
				FETCH NEXT FROM DayCursor35 INTO @CurrentDate35, @CurrentExt35;
			END
			CLOSE DayCursor35;
			DEALLOCATE DayCursor35;
		END

-- ======================================================================
-- PASO 2: SI AÚN HAY DÉFICIT, COMPENSAR CON HORAS 25%
-- ======================================================================
		IF @RemainingDeficit > 0
		BEGIN
			IF @DebugMode = 1 PRINT '--- COMPENSANDO CON EXTRAS 25% ---';
    
			-- Procesamos días con horas 25% (de mayor a menor)
			DECLARE DayCursor25 CURSOR LOCAL FAST_FORWARD FOR 
				SELECT ScheduleDate, Ext25
				FROM #CacheData
				WHERE WkrID = @CurrentWkrID AND ProcessDay = 1 AND IsHoliday = 0 AND IsSeventhDay = 0 AND Ext25 > 0
				ORDER BY Ext25 DESC; -- Días con más horas 25% primero

			DECLARE @CurrentDate25 DATE, @CurrentExt25 DECIMAL(14,2);

			OPEN DayCursor25;
			FETCH NEXT FROM DayCursor25 INTO @CurrentDate25, @CurrentExt25;

			WHILE @@FETCH_STATUS = 0 AND @RemainingDeficit > 0 AND @RemainingExtras25 > 0
			BEGIN
				DECLARE @Compensation25 DECIMAL(14,2) = 
					CASE 
						WHEN @CurrentExt25 >= @RemainingDeficit THEN @RemainingDeficit
						ELSE @CurrentExt25
					END;
        
				-- Actualizamos el déficit y las horas disponibles
				SET @RemainingDeficit = @RemainingDeficit - @Compensation25;
				SET @RemainingExtras25 = @RemainingExtras25 - @Compensation25;
        
				-- Actualizamos las horas para este día en los resultados
				UPDATE #TempDistribution
				SET 
					FinalExt25 = FinalExt25 - @Compensation25,
					HTrab = HTrab + @Compensation25
				WHERE WkrID = @CurrentWkrID AND ScheduleDate = @CurrentDate25;
        
				IF @DebugMode = 1 
					PRINT '  Día ' + CONVERT(VARCHAR, @CurrentDate25, 103) + 
						  ': Compensadas ' + CAST(@Compensation25 AS VARCHAR) + 
						  ' horas 25%. Déficit restante: ' + CAST(@RemainingDeficit AS VARCHAR);
        
				FETCH NEXT FROM DayCursor25 INTO @CurrentDate25, @CurrentExt25;
			END
			CLOSE DayCursor25;
			DEALLOCATE DayCursor25;
		END
        IF @DebugMode = 1 PRINT '  [3.3] FIN COMPENSACIÓN. Déficit final: ' + CAST(ISNULL(@TotalDeficit,0) AS VARCHAR);
        IF @DebugMode = 1 SELECT 'Distribución Post-Compensación' as 'Debug', * FROM #TempDistribution ORDER BY ScheduleDate;
		END
        -- ======================================================================
        -- PASO 4: PROCESAMIENTO DIARIO FINAL
        -- ======================================================================
        DECLARE @CurrentDate DATE;
        DECLARE DayCursor CURSOR LOCAL FAST_FORWARD FOR SELECT ScheduleDate FROM #CacheData WHERE WkrID = @CurrentWkrID AND ProcessDay = 1 ORDER BY ScheduleDate;
        OPEN DayCursor; FETCH NEXT FROM DayCursor INTO @CurrentDate;

        WHILE @@FETCH_STATUS = 0
        BEGIN
            IF @DebugMode = 1 PRINT '-----------------------------------------------------------------';
            IF @DebugMode = 1 PRINT '  [PASO 4] PROCESANDO DÍA: ' + CONVERT(VARCHAR, @CurrentDate, 103);

            DECLARE @H_Trab DECIMAL(14,4)=0, @H_Ext DECIMAL(14,4)=0, @H_E25 DECIMAL(14,4)=0, @H_E35 DECIMAL(14,4)=0, @H_Dobles DECIMAL(14,4)=0,
                    @H_Noct DECIMAL(14,4)=0, @H_Noct_E25 DECIMAL(14,4)=0, @H_Noct_E35 DECIMAL(14,4)=0,
                    @Desc_Fer VARCHAR(2)='00', @TypeSuspend VARCHAR(2)='00', @HoursAllow DECIMAL(14,2)=0 , @IsWorkedMk TINYINT;

            DECLARE @IsHolidayDay BIT, @IsSeventhDayDay BIT, @IsVacationDay BIT, @IsNightShiftDay TINYINT, @HoursWorkedDay DECIMAL(14,2), @InitTurn DATETIME, @EndTurn DATETIME, @ContingencyID INT;
            
			SELECT @IsWorkedMk=IIF(InitWork IS NOT NULL AND EndWork IS NOT NULL,1,0), @IsHolidayDay=IsHoliday, @IsSeventhDayDay=IsSeventhDay, @IsVacationDay=IsVacation, @IsNightShiftDay=IsNightShift, @HoursWorkedDay=HoursWorkedNet, @InitTurn=InitWork, @EndTurn=EndWork, @ContingencyID=ContingencyID, @HoursAllow=HoursContingency
            FROM #CacheData WHERE WkrID = @CurrentWkrID AND ScheduleDate = @CurrentDate;
			IF @DebugMode = 1 SELECT ('PROCESANDO DIA ' + CONVERT(VARCHAR, @CurrentDate, 103)) AS DATA,* FROM #CacheData
            IF @ContingencyID > 0 SELECT @TypeSuspend = CTG.TypeIncident FROM HmnWorkerAllowance CTG WHERE CTG.WacID = @ContingencyID;

            IF (@IsHolidayDay = 1 OR @IsSeventhDayDay = 1) AND @IsWorkedMk =1
            BEGIN
                IF @DebugMode = 1 PRINT '    -> TIPO: DÍA ESPECIAL (Feriado/Descanso). Horas trabajadas: ' + CAST(@HoursWorkedDay AS VARCHAR);
                SET @H_Dobles = @HoursWorkedDay;
                SET @H_Trab = @HoursWorkedDay;
                SET @Desc_Fer = IIF(@IsHolidayDay = 1, '02', '01');
            END
            ELSE IF @IsVacationDay = 1
            BEGIN
                IF @DebugMode = 1 PRINT '    -> TIPO: VACACIONES.';
                SET @H_Trab = 0;
            END
            ELSE -- Jornada Normal
            BEGIN
                SELECT @H_Trab = IIF(@IsWorkedMk = 1,TD.HTrab,CD.HoursWorkedNet), @H_E25 = TD.FinalExt25, @H_E35 = TD.FinalExt35 FROM #TempDistribution TD
				INNER JOIN #CacheData CD ON CD.ScheduleDate = TD.ScheduleDate
				WHERE TD.ScheduleDate = @CurrentDate;

				IF(@DebugMode = 1) SELECT *FROM #TempDistribution TD
				INNER JOIN #CacheData CD ON CD.ScheduleDate = TD.ScheduleDate
				WHERE TD.ScheduleDate = @CurrentDate;
                SET @H_Ext = ISNULL(@H_E25,0) + ISNULL(@H_E35,0);
                IF @DebugMode = 1 PRINT '    -> TIPO: JORNADA NORMAL. Horas post-compensación: HTrab=' + CAST(ISNULL(@H_Trab,0) AS VARCHAR) + ', HE25=' + CAST(ISNULL(@H_E25,0) AS VARCHAR) + ', HE35=' + CAST(ISNULL(@H_E35,0) AS VARCHAR);

                -- *** INICIO DEL MOTOR DE "LLENADO DE BALDES" PARA NOCTURNAS ***
                IF @IsNightShiftDay > 0 AND @compensation = 0 AND @HoursWorkedDay > 0
                BEGIN
                    IF @DebugMode = 1 PRINT '      -> INICIO CÁLCULO NOCTURNO (Llenado de Baldes)';
                    DECLARE @H_Trab_Req_Bucket DECIMAL(14,4) = ISNULL(@H_Trab,0), @H_E25_Req_Bucket DECIMAL(14,4) = ISNULL(@H_E25,0), @H_E35_Req_Bucket DECIMAL(14,4) = ISNULL(@H_E35,0);
                    DECLARE @H_Trab_Acum DECIMAL(14,2)=0, @H_E25_Acum DECIMAL(14,2)=0, @H_E35_Acum DECIMAL(14,2)=0;
                    DECLARE @MkrIn DATETIME, @MkrOut DATETIME;
                    DECLARE IntervalCursor CURSOR LOCAL FAST_FORWARD FOR
                        SELECT MkrIn, MkrOut FROM #CacheDetail WHERE CacheID = (SELECT CacheID FROM #CacheData WHERE ScheduleDate = @CurrentDate) AND StatusInterval = 'LABOR' ORDER BY MkrIn;
                    OPEN IntervalCursor; FETCH NEXT FROM IntervalCursor INTO @MkrIn, @MkrOut;
                    WHILE @@FETCH_STATUS = 0
                    BEGIN
                        DECLARE @IntervalStart DATETIME = @MkrIn, @IntervalEnd DATETIME = @MkrOut;
                        IF @DebugMode = 1 PRINT '        -> Procesando intervalo LABOR: ' + CONVERT(VARCHAR, @IntervalStart, 121) + ' a ' + CONVERT(VARCHAR, @IntervalEnd, 121);
                        
                        WHILE @IntervalStart < @IntervalEnd
                        BEGIN
                            DECLARE @Bucket VARCHAR(10), @HoursToFill DECIMAL(14,2);
                            IF @H_Trab_Acum < @H_Trab_Req_Bucket SET @Bucket = 'TRAB'
                            ELSE IF @H_E25_Acum < @H_E25_Req_Bucket SET @Bucket = 'EXT25'
                            ELSE IF @H_E35_Acum < @H_E35_Req_Bucket SET @Bucket = 'EXT35'
                            ELSE BREAK;

                            IF @Bucket = 'TRAB'  SET @HoursToFill = @H_Trab_Req_Bucket - @H_Trab_Acum;
                            IF @Bucket = 'EXT25' SET @HoursToFill = @H_E25_Req_Bucket - @H_E25_Acum;
                            IF @Bucket = 'EXT35' SET @HoursToFill = @H_E35_Req_Bucket - @H_E35_Acum;

                            DECLARE @RemainingIntervalHours DECIMAL(14,3) = DATEDIFF(SECOND, @IntervalStart, @IntervalEnd) / 3600.0;
                            DECLARE @HoursForThisChunk DECIMAL(14,3) = IIF(@HoursToFill < @RemainingIntervalHours, @HoursToFill, @RemainingIntervalHours);
                            DECLARE @ChunkEnd DATETIME = DATEADD(SECOND, @HoursForThisChunk * 3600, @IntervalStart);
                            DECLARE @NightHoursInChunk DECIMAL(14,3) = dbo.CalculateNightHours(@IntervalStart, @ChunkEnd, @NightStartHour, @NightEndHour);

                            IF @DebugMode = 1 PRINT '          -> Llenando balde ' + @Bucket + ' con ' + CAST(@HoursForThisChunk AS VARCHAR) + ' horas. Horas nocturnas en este trozo: ' + CAST(@NightHoursInChunk AS VARCHAR);

                            IF @Bucket = 'TRAB'  BEGIN SET @H_Trab_Acum += @HoursForThisChunk; SET @H_Noct += @NightHoursInChunk; END
                            ELSE IF @Bucket = 'EXT25' BEGIN SET @H_E25_Acum += @HoursForThisChunk; SET @H_Noct_E25 += @NightHoursInChunk; END
                            ELSE IF @Bucket = 'EXT35' BEGIN SET @H_E35_Acum += @HoursForThisChunk; SET @H_Noct_E35 += @NightHoursInChunk; END

                            SET @IntervalStart = @ChunkEnd;
                        END
                        FETCH NEXT FROM IntervalCursor INTO @MkrIn, @MkrOut;
                    END
                    CLOSE IntervalCursor; DEALLOCATE IntervalCursor;
                    IF @DebugMode = 1 PRINT '      -> FIN CÁLCULO NOCTURNO. Totales Nocturnos: HTrab_N=' + CAST(@H_Noct AS VARCHAR) + ', HE25_N=' + CAST(@H_Noct_E25 AS VARCHAR) + ', HE35_N=' + CAST(@H_Noct_E35 AS VARCHAR);
                    IF @DebugMode = 1 PRINT '      -> FIN CÁLCULO NOCTURNO. Totales Nocturnos: @H_E35_Acum=' + CAST(@H_E35_Acum AS VARCHAR) + ', @H_E25_Acum=' + CAST(@H_E25_Acum AS VARCHAR) + ', HE35_N=' + CAST(@H_Noct_E35 AS VARCHAR);
                END
                -- *** FIN DEL MOTOR DE "LLENADO DE BALDES" ***
            END

            INSERT INTO #DistributionResult VALUES (
                @CurrentWkrID, @CurrentDate, @TypeSuspend, @HoursAllow,
                ROUND(ISNULL(@H_Trab,0),2), ROUND(ISNULL(@H_Ext,0),2), ROUND(ISNULL(@H_E25 -@H_Noct_E25,0),2), ROUND(ISNULL(@H_E35-@H_Noct_E35,0),2), ROUND(ISNULL(@H_Dobles,0),2),
                ROUND(ISNULL(@H_Noct,0),2), ROUND(ISNULL(@H_Noct_E25,0),2), ROUND(ISNULL(@H_Noct_E35,0),2), @Desc_Fer
            );
            IF @DebugMode = 1 PRINT '    -> RESULTADO FINAL DÍA: HTrab=' + CAST(ROUND(ISNULL(@H_Trab,0),2) AS VARCHAR) + ', HExt=' + CAST(ROUND(ISNULL(@H_Ext,0),2) AS VARCHAR) + ', HNoct=' + CAST(ROUND(ISNULL(@H_Noct,0),2) AS VARCHAR);

            FETCH NEXT FROM DayCursor INTO @CurrentDate;
        END
        CLOSE DayCursor; DEALLOCATE DayCursor;

        FETCH NEXT FROM WorkerCursor INTO @CurrentWkrID;
    END
    CLOSE WorkerCursor; DEALLOCATE WorkerCursor;

	    UPDATE C
		SET 
			C.HoursWorkedGross = ISNULL(CASE
								WHEN @compensation = 0 THEN D.Horas_Trab + D.Horas_Extras +C.HoursLunch
								ELSE C.HoursLunch + (SELECT TOP 1 SUM(ISNULL(HoursWorkedNet,0)) FROM #CacheData CDT WHERE CDT.CacheID = C.CacheID)
								END,0),
			C.HoursBalance = ISNULL(CASE
								WHEN @compensation = 0 THEN D.Horas_Trab + D.Horas_Extras
								ELSE (SELECT TOP 1
									CASE 
										WHEN HoursWorkedNet > 0 THEN HoursWorkedNet
										WHEN D.Horas_Trab = 0 AND D.Descanso_Feriado = '01' THEN 0
										ELSE 
										D.Horas_Trab
									END
								FROM #CacheData CDT WHERE CDT.CacheID = C.CacheID)
								END,0),
			C.HoursRequired = ISNULL(IIF(D.Descanso_Feriado = '02',IIF(@Compensation = 0,0,@AvgDailyHours),D.Horas_Trab), 0),
			C.HoursExtra = ISNULL(D.Horas_Extras, 0),
			C.Compensate = @compensation,
			C.HoursExtra25 = CASE
								WHEN @compensation = 0 THEN ISNULL(D.H_Extras25, 0)
								ELSE 0
								END,
			C.HoursExtra35 = CASE
								WHEN @compensation = 0 THEN ISNULL(D.H_Extras35, 0)
								ELSE 0
								END,
			C.HoursExtraDouble = CASE
								WHEN @compensation = 0 THEN ISNULL(IIF(C.IsNightShift = 2,0,D.HExtras_Dobles), 0)
								ELSE 0
								END,
			C.HoursNight = CASE
								WHEN @compensation = 0 THEN  ISNULL(D.HTrab_Noct, 0)
								ELSE 0
								END,
			C.HoursExtraNight25 = CASE
								WHEN @compensation = 0 THEN ISNULL(D.HExtras_Noct25, 0)
								ELSE 0
								END,
			C.HoursExtraNight35 = CASE
								WHEN @compensation = 0 THEN ISNULL(D.HExtras_Noct35, 0)
								ELSE 0
								END,
			C.HoursExtraNightDouble = CASE
								WHEN @compensation = 0 THEN ISNULL(IIF(C.IsNightShift = 2,D.HExtras_Dobles,0), 0)
								ELSE 0
								END,
			C.IsDistributionDone = 1,
			C.UsrUpdateID = @UserID,
			C.SecUpdate = GETDATE()
		FROM dbo.HmnScheduleCache C
		JOIN #DistributionResult D ON C.WkrID = D.WkrID AND C.ScheduleDate = D.ScheduleDate
		WHERE C.ValidationStatus != 2;
     --======================================================================
     --PASO 5: REPORTE FINAL
     --======================================================================
    IF @DebugMode = 1 PRINT '==================================================================================';
    IF @DebugMode = 1 PRINT '[PASO 5] Generando el reporte final...';
    IF @DebugMode = 1 SELECT 'RESULTADO FINAL COMPLETO' as 'Debug', * FROM #DistributionResult ORDER BY ScheduleDate;

    IF @DebugMode = 1 
	SELECT
	'xadasdaxdadadxas',
        Fecha = CONVERT(VARCHAR(10), D.ScheduleDate, 103), DNI = P.PrsDocumentNumber, Nombre = N.NtpPaternalSurname + ' ' + N.NtpMaternalSurname + ' ' + N.NtpName, Area = A.AreName,
        Horas_Trab = D.Horas_Trab, Horas_Extras = D.Horas_Extras, H_Extras25 = D.H_Extras25, H_Extras35 = D.H_Extras35, HExtras_Dobles = D.HExtras_Dobles,
        HTrab_Noct = D.HTrab_Noct, HExtras_Noct25 = D.HExtras_Noct25, HExtras_Noct35 = D.HExtras_Noct35, Descanso_Feriado = D.Descanso_Feriado,
        Tipo_Suspension = D.TypeSupend, H_Permiso = D.HoursAllow
    FROM #DistributionResult D
    JOIN dbo.HmnScheduleCache C ON D.WkrID = C.WkrID AND D.ScheduleDate = C.ScheduleDate
    JOIN dbo.HmnWorker W ON D.WkrID = W.WkrID
    JOIN dbo.GenNaturalPerson N ON W.NtpID = N.NtpID
    JOIN dbo.GenPerson P ON N.PrsID = P.PrsID
    JOIN dbo.GenArea A ON C.AreID = A.AreID
    ORDER BY D.WkrID, D.ScheduleDate;

    DROP TABLE #CacheData, #CacheDetail, #DistributionResult, #WorkerSummary, #TempDistribution;
    IF @DebugMode = 1 PRINT '--- FIN DEL PROCESO ---';
	SELECT 
	PrsDocumentNumber AS DNI
	,WkrName AS Trabajador
	,ScheduleDate AS Dia
	,EndMk AS [Salida]
	,BeginStatus AS [Estado Entrada]
	,BeginMk AS [Entrada]
	,EndStatus AS [Estado Salida]
	FROM #ErrorsDistribution;
END
