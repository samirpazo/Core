# Documentación de Funciones SQL

Este documento proporciona una descripción detallada de las funciones SQL utilizadas en la base de datos.

## Índice de Funciones

- [dbo.GetActiveScheduleInfo](#dbogetactivescheduleinfo)
- [dbo.GetScheduleTypeID](#dbogetscheduletypeid)
- [dbo.GetScheduleTypeAbbreviation](#dbogetscheduletypeabbreviation)
- [dbo.GetAdjustedDayOfWeek](#dbogetadjusteddayofweek)
- [dbo.GetScheduleDetailTypeValue](#dbogetscheduledetailtypevalue)
- [dbo.fn_GetScireMailByDni](#dbofn_getsciremailbydni)
- [dbo.GetChildRecursivePosition](#dbogetchildrecursiveposition)
- [dbo.GetPositionFromArea](#dbogetpositionfromarea)
- [dbo.GetParentRecursivePosition](#dbogetparentrecursiveposition)

---

## dbo.GetActiveScheduleInfo

Obtiene el SdsID (ID de definición de horario) y SdwID (ID de horario del trabajador) del horario activo para un trabajador específico en una fecha y hora determinadas.

**Parámetros:**

- `@WkrID INT`: Identificador único del trabajador.
- `@CurrentDatetime DATETIME`: Fecha y hora actual para la cual se busca el horario activo.

**Retorna:**

`TABLE` con las siguientes columnas:

- `SdsID INT`: ID de la definición de horario.
- `SdwID INT`: ID del horario asignado al trabajador.

**Ejemplo de Uso:**

```sql
SELECT * FROM dbo.GetActiveScheduleInfo(123, GETDATE());
```

**Código:**

```sql
IF OBJECT_ID('dbo.GetActiveScheduleInfo') IS NOT NULL
    DROP FUNCTION dbo.GetActiveScheduleInfo;
GO
CREATE FUNCTION dbo.GetActiveScheduleInfo
(
    @WkrID INT,
    @CurrentDatetime DATETIME
)
RETURNS TABLE
AS
RETURN
(
    SELECT TOP 1
        Sds.SdsID,
        Sdw.SdwID
    FROM
        HmnScheduleDefinition AS Sds
    INNER JOIN
        HmnScheduleWorker AS Sdw ON Sds.SdsID = Sdw.SdsID
    WHERE
        Sdw.WkrID = @WkrID
        AND @CurrentDatetime BETWEEN Sdw.StartDate AND ISNULL(Sdw.EndDate, '9999-12-31') -- fecha referencial para horarios sin fin
        AND Sds.IsActive = 1
    ORDER BY
        Sdw.StartDate DESC
);
```

## dbo.GetScheduleTypeID

Obtiene el ID del tipo de horario correspondiente a un tipo de horario específico.
**Parámetros:**

- `@SdsID INT`: ID de la definición de horario.
  **Retorna:**
  `INT` con el ID del tipo de horario.
  **Ejemplo de Uso:**

```sql
SELECT dbo.GetScheduleTypeID(1);
```

**Código:**

```sql
IF OBJECT_ID('dbo.GetScheduleTypeID') IS NOT NULL
    DROP FUNCTION dbo.GetScheduleTypeID;
GO
CREATE FUNCTION dbo.GetScheduleTypeID
(
    @SdsID INT
)
RETURNS TINYINT
AS
BEGIN
	--Función para obtener el tipo de horario (SdsTypeSchedule)
    DECLARE @TypeScheduleID TINYINT;
    SELECT TOP 1 @TypeScheduleID = SdsTypeSchedule
    FROM HmnSchedules
    WHERE SdsID = @SdsID;
    RETURN @TypeScheduleID;
END;
GO
```

## dbo.GetScheduleTypeAbbreviation

Obtiene la abreviatura del tipo de horario correspondiente a un ID de definición de horario específico.
**Parámetros:**

- `@TypeScheduleID TINYINT`: ID del tipo de horario.
  **Retorna:**
  `VARCHAR(20)` con la abreviatura del tipo de horario.
  **Ejemplo de Uso:**

```sql
SELECT dbo.GetScheduleTypeAbbreviation(1);
```

**Código:**

```sql

IF OBJECT_ID('dbo.GetScheduleTypeAbbreviation') IS NOT NULL
    DROP FUNCTION dbo.GetScheduleTypeAbbreviation;
GO
CREATE FUNCTION dbo.GetScheduleTypeAbbreviation
(
    @TypeScheduleID TINYINT
)
RETURNS VARCHAR(20)
AS
BEGIN
	--Función para obtener la abreviatura del tipo de horario:
    DECLARE @TypeScheduleAbrev VARCHAR(20);
    -- Asumiendo DefID = 1526 para la abreviatura del tipo de horario general(fijos y variables)
    SELECT TOP 1 @TypeScheduleAbrev = DedAbbreviation
    FROM GenDefinitionDetail
    WHERE DefID = 1526 AND DedValue = CAST(@TypeScheduleID AS VARCHAR(255)); -- DedValue suele ser VARCHAR
    RETURN @TypeScheduleAbrev;
END;
GO
```

## dbo.GetAdjustedDayOfWeek

Obtiene el valor del dia conocido como "RANGO" ajustado según el día de la semana
suponiendo que el lunes es el primer día de la semana.
**Parámetros:**

- `@CurrentDatetime DATETIME`: Dia y hora actual para calcular el día de la semana.
  **Retorna:**
  `TINYINT` con el valor del día de la semana ajustado (1 para lunes, 2 para martes, etc.).
  **Ejemplo de Uso:**

```sql
SELECT dbo.GetAdjustedDayOfWeek(GETDATE());
```

**Código:**

```sql
IF OBJECT_ID('dbo.GetAdjustedDayOfWeek') IS NOT NULL
    DROP FUNCTION dbo.GetAdjustedDayOfWeek;
GO
CREATE FUNCTION dbo.GetAdjustedDayOfWeek
(
    @CurrentDatetime DATETIME
)
RETURNS TINYINT
AS
BEGIN
	--Función para ajustar el día de la semana (Lunes=1, Domingo=7):
    DECLARE @DayOfWeek TINYINT;
    SET @DayOfWeek = DATEPART(WEEKDAY, @CurrentDatetime);
    -- Ajustar para que Lunes = 1, Domingo = 7
    SET @DayOfWeek = CASE
                        WHEN @DayOfWeek = 1 THEN 7  -- Domingo
                        ELSE @DayOfWeek - 1
                     END;
    RETURN @DayOfWeek;
END;
GO
```

## dbo.GetScheduleDetailTypeValue

Función para obtener el DedValue (valor numérico) de un tipo de detalle de horario por su abreviatura.
**Parámetros:**

- `@Abbreviation VARCHAR(20) -- Ej: 'ILAB', 'HLAB', 'IREF'`: Abreviatura del tipo de detalle de horario.
  **Retorna:**
  `TINYINT` con el valor numérico asociado al tipo de detalle de horario.
  **Ejemplo de Uso:**

```sql
SELECT dbo.GetScheduleDetailTypeValue('ILAB');
```

**Código:**

```sql
IF OBJECT_ID('dbo.GetScheduleDetailTypeValue') IS NOT NULL
    DROP FUNCTION dbo.GetScheduleDetailTypeValue;
GO
CREATE FUNCTION dbo.GetScheduleDetailTypeValue
(
    @Abbreviation VARCHAR(20) -- Ej: 'ILAB', 'HLAB', 'IREF'
)
RETURNS TINYINT -- Asumiendo que DedValue para DefID=1525 (tipos de detalle de horario) es TINYINT
AS
BEGIN
	--Función para obtener el DedValue (valor numérico) de un tipo de detalle de horario por su abreviatura:
    DECLARE @DedValue TINYINT;
    -- Asumiendo DefID = 1525 para los tipos de detalle de horario
    SELECT TOP 1 @DedValue = TRY_CAST(DedValue AS TINYINT)
    FROM GenDefinitionDetail
    WHERE DefID = 1525 AND DedAbbreviation = @Abbreviation;
    RETURN @DedValue;
END;
GO
```

## dbo.fn_GetScireMailByDni

Obtiene el correo electrónico asociado a un DNI específico.(conexión a la base de datos Scire)
**Parámetros:**

- `@Dni VARCHAR(15)`: Número de documento de identidad.
  **Retorna:**
  `VARCHAR(255)` con el correo electrónico asociado al DNI.
  **Ejemplo de Uso:**

```sql
SELECT dbo.fn_GetScireMailByDni('12345678');
```

**Código:**

```sql
IF OBJECT_ID('dbo.fn_GetScireMailByDni') IS NOT NULL
    DROP FUNCTION dbo.fn_GetScireMailByDni;
GO
CREATE FUNCTION dbo.fn_GetScireMailByDni
(
    @dni VARCHAR(15)
)
RETURNS VARCHAR(200)
AS
BEGIN
    DECLARE @Email VARCHAR(200)

    SELECT TOP 1 @Email = EMAIL
    FROM [SERRRHHTB02].SCIRERH.DBO.Personal
    WHERE Nro_Doc = @dni
    ORDER BY EMAIL ASC

    RETURN @Email
END;
GO
```

## dbo.GetChildRecursivePosition

Obtiene todas las posiciones hijas de una posición específica de forma recursiva.
**Parámetros:**

- `@PositionID INT`: ID de la posición padre.
  **Retorna:**
  `TABLE` con las siguientes columnas:
  - `PstID INT`: ID de la posición hija.
  - `PstName VARCHAR(255)`: Nombre de la posición hija.
  - `etc...`: Otras columnas relevantes de la posición.
    **Ejemplo de Uso:**

```sql
SELECT * FROM dbo.GetChildRecursivePosition(1);
```

**Código:**

```sql
IF OBJECT_ID('dbo.GetChildRecursivePosition') IS NOT NULL
    DROP FUNCTION dbo.GetChildRecursivePosition;
GO
CREATE FUNCTION dbo.GetChildRecursivePosition
(
    @PstID INT,
	@Levels TINYINT
)
RETURNS TABLE
AS
RETURN
(
    WITH RecursivePositions AS (
    -- Ancla: El puesto inicial (Nivel 0 de recursión)
    SELECT
        P.PstID,
        P.PstParentID,
        P.PstName,
        P.PstAbbreviation,
        CAST(P.TypeOrgLevel AS TINYINT) AS TypeOrgLevel,
        CAST(P.PstIsPermanent AS TINYINT) AS PstIsPermanent,
        ARE.AreID,
        ARE.AreName,
        CAST(0 AS TINYINT) AS OrgJump,
        CAST(0 AS TINYINT) AS OrgIsAsistent,
        CAST(P.SecStatus AS TINYINT) AS SecStatus,
        0 AS LevelCalculated, -- Tu columna original
        0 AS RecursionLevel   -- Nuevo: Nivel de recursión, 0 para el ancla
    FROM GenPosition P
    INNER JOIN GenArea ARE ON P.AreID = ARE.AreID
    WHERE P.PstID = @PstID
      AND P.SecStatus = 1

    UNION ALL

    -- Parte recursiva: Puestos hijos
    SELECT
        P.PstID,
        P.PstParentID,
        P.PstName,
        P.PstAbbreviation,
        CAST(CASE
            WHEN P.TypeOrgLevel = 0 THEN RP.TypeOrgLevel + 1
            ELSE P.TypeOrgLevel
        END AS TINYINT),
        CAST(P.PstIsPermanent AS TINYINT),
        ARE.AreID,
        ARE.AreName,
        CAST(0 AS TINYINT),
        CAST(0 AS TINYINT),
        CAST(P.SecStatus AS TINYINT),
        CASE WHEN P.TypeOrgLevel = 0 THEN 1 ELSE 0 END, -- Tu columna original
        RP.RecursionLevel + 1 -- Nuevo: Incrementar el nivel de recursión
    FROM GenPosition P
    INNER JOIN RecursivePositions RP ON P.PstParentID = RP.PstID
    INNER JOIN GenArea ARE ON P.AreID = ARE.AreID
    WHERE P.SecStatus = 1
	)
	SELECT
		ROW_NUMBER() OVER (ORDER BY TypeOrgLevel, PstName) AS OrgID,
		PstID,
		PstName,
		'' AS Workers,
		AreID,
		AreName,
		TypeOrgLevel,
		PstIsPermanent,
		PstParentID,
		OrgIsAsistent,
		OrgJump,
		SecStatus,
		RecursionLevel -- Puedes incluirlo para verificar
	FROM RecursivePositions
	WHERE RecursionLevel <= 3
);
GO
```
## dbo.GetPositionFromArea
Obtiene todos los PstID de las posiciones asociadas a un área específica.
**Parámetros:**
- `@AreaID INT`: ID del área para la cual se desean obtener las posiciones.
  **Retorna:**
  `TABLE` con las siguientes columnas:
  - `PstID INT`: ID de la posición.
    **Ejemplo de Uso:**

```sql
SELECT * FROM dbo.GetPositionFromArea(1);
```
**Código:**

```sql
IF OBJECT_ID('dbo.GetPositionFromArea') IS NOT NULL
    DROP FUNCTION dbo.GetPositionFromArea;
GO
CREATE FUNCTION dbo.GetPositionFromArea
(
    @AreID INT
)
RETURNS TABLE
AS
RETURN
(
	SELECT * FROM GenPosition WHERE AreID = @AreID
);
GO
```
## dbo.GetParentRecursivePosition
Obtiene todas las posiciones padres de una posición específica de forma recursiva.
**Parámetros:**
- `@PositionID INT`: ID de la posición hija.
  **Retorna:**
  `TABLE` con las siguientes columnas:
  - `PstID INT`: ID de la posición padre.
    **Ejemplo de Uso:**

```sql
SELECT * FROM dbo.GetParentRecursivePosition(1);
```
**Código:**

```sql
IF OBJECT_ID('dbo.GetParentRecursivePosition') IS NOT NULL
    DROP FUNCTION dbo.GetParentRecursivePosition;
GO
CREATE FUNCTION dbo.GetParentRecursivePosition
(
    @PstID INT
)
RETURNS @Result TABLE (PstID INT)
AS
BEGIN
    WITH ParentHierarchy AS (
        SELECT PstID, PstParentID
        FROM GenPosition
        WHERE PstID = @PstID

        UNION ALL

        SELECT GP.PstID, GP.PstParentID
        FROM GenPosition GP
        INNER JOIN ParentHierarchy PH ON GP.PstID = PH.PstParentID
    )
    INSERT INTO @Result (PstID)
    SELECT PstID FROM ParentHierarchy;

    RETURN;
END
GO
```