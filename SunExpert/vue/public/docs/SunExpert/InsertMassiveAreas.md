
**El siguiente código es parte del proceso de carga masiva de áreas en el sistema SunExpert. Asegúrate de que la estructura de la base de datos y las tablas estén correctamente configuradas antes de ejecutar este procedimiento almacenado.**
<!-- el siguiente codigo solo es para demo -->
### recomendacion
El siguiente codigo no debe ejecutarse en producción
```sql
USE [SUNEXPERT_DEMO]

DROP TABLE GenArea

CREATE TABLE [dbo].[GenArea](
	[AreID] [int] NOT NULL,
	[AreName] [varchar](64) NOT NULL,
	[AreAcronym] [varchar](4) NULL,
	[AreAbbreviation] [varchar](64) NOT NULL,
	[TypeArea] [tinyint] NOT NULL,
	[PstManagerID] [int] NULL,
	[PstBossID] [int] NULL,
	[AreParentID] [int] NULL,
	[AreStatus] [tinyint] NOT NULL,
	[SecStatus] [tinyint] NOT NULL,
	[UsrCreateID] [int] NOT NULL,
	[SecCreate] [datetime] NOT NULL,
	[UsrUpdateID] [int] NULL,
	[SecUpdate] [datetime] NULL,
	[IdScire] [varchar](8) NULL,
 CONSTRAINT [PK_GenArea2] PRIMARY KEY CLUSTERED 
(
	[AreID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[GenArea] ADD  CONSTRAINT [DF_GenArea_TypeArea]  DEFAULT ((3)) FOR [TypeArea]
GO

ALTER TABLE [dbo].[GenArea] ADD  CONSTRAINT [DF_GenArea2_AreStatus]  DEFAULT ((1)) FOR [AreStatus]
GO

ALTER TABLE [dbo].[GenArea] ADD  CONSTRAINT [DF_GenArea2_SecStatus]  DEFAULT ((1)) FOR [SecStatus]
GO

ALTER TABLE [dbo].[GenArea] ADD  CONSTRAINT [DF_GenArea2_SecCreate]  DEFAULT (getdate()) FOR [SecCreate]
GO

EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'1 departamento 2 area 3 subarea' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GenArea', @level2type=N'COLUMN',@level2name=N'TypeArea'
GO

EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'1 activo 2 baja' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'GenArea', @level2type=N'COLUMN',@level2name=N'AreStatus'
GO

INSERT INTO GenArea
SELECT *
FROM [SUNEXPERT].dbo.GenArea;
GO
```
<!-- leyenda -->
# Proceso de Carga Masiva de Áreas
## ¿Para qué sirve?
Permite registrar o actualizar muchas áreas de la empresa de una sola vez, usando un archivo Excel
. Así ahorras tiempo y evitas ingresar los datos uno por uno.
## ¿Cómo funciona el proceso?
1. **Preparar el archivo Excel**
    - Descarga la plantilla o usa un archivo con las siguientes columnas:
      - IDScire
      - Area
      - NombreAbrev
      - Abreviatura
      - Gerencia
      - Jefatura
      - AreaJefe
    - Llena cada fila con los datos de las áreas que deseas registrar o actualizar.
2. **Subir el archivo**
    - Ingresa al sistema y ve a la sección de “Áreas”.
    - Haz clic en el botón de “Registro Masivo” (ícono de varios círculos con un +).
    - Selecciona tu archivo Excel y espera a que se procese.
3. **Validación y resultados**
    - El sistema revisa cada fila del archivo:
      - Si el área ya existe, la actualiza.
      - Si hay algún dato repetido (por ejemplo, nombre, abreviatura o acrónimo ya registrados), el sistema lo detecta y lo muestra como error.
      - Si todo está correcto, la fila se registra.
    - Al finalizar, si hubo errores, se mostrará una tabla con los detalles para que puedas corregirlos y volver a intentar.
## ¿Qué hacer si hay errores?
- Descarga el reporte de errores desde la ventana de resultados.
- Corrige los datos en tu archivo Excel (por ejemplo, cambia nombres duplicados o corrige abreviaturas).
- Vuelve a subir el archivo.
## Recomendaciones
- Usa siempre la plantilla oficial para evitar errores de formato.

```sql
USE [SUNEXPERT_DEMO]
GO
/****** Object:  StoredProcedure [dbo].[GenArea_SaveMassive]    Script Date: 12/08/2025 08:55:59 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
ALTER   PROC [dbo].[GenArea_SaveMassive] 
--DECLARE
    @AreID           INT = 0,
    @AreName         VARCHAR(128) ,
    @AreAbbreviation VARCHAR(128) ,
    @ManagerName     VARCHAR(128) = NULL ,
    @AreAcronym      VARCHAR(6) ,
    @AreParentName   VARCHAR(128) = NULL ,
    @IdScire         VARCHAR(8)   = NULL,
    @BossName        VARCHAR(128) = NULL,
    @SecStatus       TINYINT      = 1,
    @UsrCreateID     INT          = 1000
AS
BEGIN
    SET NOCOUNT ON;
	SET @AreName = UPPER(@AreName)
	SET @AreAbbreviation = UPPER(@AreAbbreviation)
	SET @AreAcronym = UPPER(@AreAcronym)
	IF OBJECT_ID('tempdb..#Errores') IS NOT NULL DROP TABLE #Errores;
    -- Tabla temporal de errores
    CREATE TABLE #Errores (
		AreID INT,
        AreName VARCHAR(128),
        ErrorMsg VARCHAR(256)
    );

    DECLARE @PstManagerID INT, @PstBossID INT, @AreParentID INT;

    -- Obtener IDs de posiciones
    SELECT @PstManagerID = PstID
    FROM GenPosition
    WHERE PstName = @ManagerName
      AND SecStatus = 1
      AND PstStatus = 1;

    SELECT @PstBossID = PstID
    FROM GenPosition
    WHERE PstName = @BossName
      AND SecStatus = 1
      AND PstStatus = 1;

    -- Obtener ID de área padre
    SELECT @AreParentID = AreID
    FROM GenArea
    WHERE SecStatus = 1
      AND AreName = @AreParentName;

	SELECT @AreID = AreID FROM GenArea ARE
        WHERE  AreName = @AreName AND TypeArea = 3 AND SecStatus = 1
    -- Actualizar
	
	PRINT CAST(@AreID AS VARCHAR)
    IF (@AreID > 0)
    BEGIN
		-- Validar AreAcronym único
		IF EXISTS (
			SELECT 1 
			FROM GenArea 
			WHERE 
			AreAcronym = @AreAcronym 
			  AND TypeArea = 3 
			  AND SecStatus = 1
			  AND AreID <> @AreID
		)
		BEGIN
			--PRINT 'El acrónimo del área ya se encuentra registrado'
			INSERT INTO #Errores (AreID, AreName, ErrorMsg)
			VALUES (@AreID, @AreName, 'El acrónimo del área ya se encuentra registrado');
			GOTO FIN;
		END

		IF EXISTS (
			SELECT 1 
			FROM GenArea 
			WHERE AreAbbreviation = @AreAbbreviation 
			  AND TypeArea = 3 
			  AND SecStatus = 1
			  AND AreID <> @AreID
		)
		BEGIN
			--PRINT 'La abreviación del área ya se encuentra registrada'
			INSERT INTO #Errores (AreID, AreName, ErrorMsg)
			VALUES (@AreID, @AreName, 'La abreviación del área ya se encuentra registrada');
			GOTO FIN;
		END
        UPDATE ARE
        SET AreName        = @AreName,
            AreAbbreviation= @AreAbbreviation,
            AreAcronym     = @AreAcronym,
            PstManagerID   = @PstManagerID,
            PstBossID      = @PstBossID,
            AreParentID    = @AreParentID,
            SecStatus      = @SecStatus,
            UsrUpdateID    = @UsrCreateID,
            SecUpdate      = GETDATE(),
            IdScire        = @IdScire
        FROM GenArea ARE
        WHERE  AreName = @AreName AND TypeArea = 3 AND SecStatus = 1;
    END
    ELSE
    BEGIN
        DECLARE @table VARCHAR(100) = 'GenArea';

        EXEC GenNumeration_Correlative @AreID OUTPUT, @table;
        IF (@AreID IS NULL)
        BEGIN
            INSERT INTO #Errores (AreID, AreName, ErrorMsg)
            VALUES (@areID,@AreName, 'Ocurrió un error con el correlativo de área');
			GOTO FIN;
        END
        ELSE IF EXISTS (SELECT 1 FROM GenArea WHERE AreName = @AreName AND TypeArea = 3 AND SecStatus = 1)
        BEGIN
            INSERT INTO #Errores (AreID, AreName, ErrorMsg)
            VALUES (@areID,@AreName, 'El nombre de área ya se encuentra registrada');
			GOTO FIN;
        END
		ELSE IF EXISTS (SELECT 1 FROM GenArea WHERE AreAbbreviation = @AreAbbreviation AND TypeArea = 3 AND SecStatus = 1)
        BEGIN
            INSERT INTO #Errores (AreID, AreName, ErrorMsg)
            VALUES (@areID,@AreName, 'La abreviación del área ya se encuentra registrada');
			GOTO FIN;
        END
		ELSE IF EXISTS (SELECT 1 FROM GenArea WHERE IdScire = @IdScire AND TypeArea = 3 AND SecStatus = 1)
        BEGIN
            INSERT INTO #Errores (AreID, AreName, ErrorMsg)
            VALUES (@areID,@AreName, 'El IdScire del área ya se encuentra registrada');
			GOTO FIN;
        END
        ELSE
        BEGIN
		 EXEC GenNumeration_Correlative 
				@AreID OUTPUT
			  , @table
			IF @AreID IS NULL
				RETURN
			INSERT INTO GenArea
				   ( AreID
				   , AreName
				   , AreAcronym
				   , AreAbbreviation
				   , PstManagerID
				   , PstBossID
				   , AreParentID
				   , AreStatus
				   , SecStatus
				   , UsrCreateID
				   , SecCreate
				   )
			VALUES
				   ( @AreID
				   , @AreName
				   , @AreAcronym
				   , @AreAbbreviation
				   , @PstManagerID
				   , @PstBossID
				   , @AreParentID
				   , 1
				   , 1
				   , @UsrCreateID
				   , GETDATE()
				   )
        END
    END
	UPDATE GenArea
	SET SecStatus = 0
	WHERE TypeArea <> 3
	  AND SecStatus = 1
	  --AND AreName = @AreName
    -- Devolver errores (si hay)
	FIN:
    SELECT * FROM #Errores;
END
```