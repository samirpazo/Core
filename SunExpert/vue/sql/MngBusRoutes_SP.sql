/* Tabla (asumida existente)
CREATE TABLE MngBusRoute(
 RotID INT IDENTITY PRIMARY KEY,
 RotBusID INT NOT NULL,
 RotAlias NVARCHAR(50),
 RotStartDate DATE NULL,
 RotEndDate DATE NULL,
 SecStatus INT DEFAULT 1,
 UsrCreateID INT NULL,
 SecCreate DATETIME NULL,
 UsrUpdateID INT NULL,
 SecUpdate DATETIME NULL
);
CREATE TABLE MngBusRouteStop(
 BrsID INT IDENTITY PRIMARY KEY,
 RotID INT NOT NULL,
 StpID INT NOT NULL,
 BrsStopOrder INT NOT NULL,
 BrsEstimatedTime TIME NULL,
 SecStatus INT DEFAULT 1,
 UsrCreateID INT NULL,
 SecCreate DATETIME NULL,
 UsrUpdateID INT NULL,
 SecUpdate DATETIME NULL
);
*/

-------------------------------------------------------
-- Paginación de Rutas por Bus
-------------------------------------------------------
CREATE OR ALTER PROC dbo.MngBusRoutes_P
	  @Start INT
	, @Length INT
	, @Column NVARCHAR(64) = N'RotID'
	, @Dir VARCHAR(4) = 'DESC'
	, @Search NVARCHAR(64) = N''
	, @BscID INT = 0
AS
BEGIN
	SET NOCOUNT ON;
	SET @Dir = UPPER(@Dir);
	IF(@Dir NOT IN('ASC','DESC')) SET @Dir='DESC';

	DECLARE @OrderCol NVARCHAR(64);
	IF(@Column IN(N'RotID',N'RotAlias',N'RotStartDate',N'RotEndDate')) SET @OrderCol=@Column ELSE SET @OrderCol=N'RotID';

	SELECT RotID, RotBusID, RotAlias, RotStartDate, RotEndDate, SecStatus
	INTO #R
	FROM MngBusRoute
	WHERE SecStatus=1
	  AND (@BscID=0 OR RotBusID=@BscID)
	  AND (@Search='' OR RotAlias LIKE '%'+@Search+'%');

	SELECT RecordTotal = COUNT(1) FROM #R;

	DECLARE @sql NVARCHAR(MAX)=N'
		SELECT * FROM #R
		ORDER BY '+QUOTENAME(@OrderCol)+' '+@Dir+'
		OFFSET @Start ROWS FETCH NEXT @Length ROWS ONLY;';
	EXEC sp_executesql @sql, N'@Start INT,@Length INT', @Start=@Start,@Length=@Length;

	DROP TABLE #R;
END
GO

-------------------------------------------------------
-- Crear Ruta
-------------------------------------------------------
CREATE OR ALTER PROC dbo.MngBusRoutes_Create
	@RotBusID INT,
	@RotAlias NVARCHAR(50),
	@RotStartDate DATE = NULL,
	@RotEndDate DATE = NULL,
	@UsrCreateID INT = NULL
AS
BEGIN
	SET NOCOUNT ON;
	INSERT INTO MngBusRoute (RotBusID,RotAlias,RotStartDate,RotEndDate,SecStatus,UsrCreateID,SecCreate)
	VALUES (@RotBusID,@RotAlias,@RotStartDate,@RotEndDate,1,@UsrCreateID,GETDATE());
	SELECT RotID=SCOPE_IDENTITY();
END
GO

-------------------------------------------------------
-- Update Ruta
-------------------------------------------------------
CREATE OR ALTER PROC dbo.MngBusRoutes_Update
	@RotID INT,
	@RotBusID INT,
	@RotAlias NVARCHAR(50),
	@RotStartDate DATE = NULL,
	@RotEndDate DATE = NULL,
	@UsrUpdateID INT = NULL
AS
BEGIN
	SET NOCOUNT ON;
	UPDATE MngBusRoute
	SET RotBusID=@RotBusID,
		RotAlias=@RotAlias,
		RotStartDate=@RotStartDate,
		RotEndDate=@RotEndDate,
		UsrUpdateID=@UsrUpdateID,
		SecUpdate=GETDATE()
	WHERE RotID=@RotID AND SecStatus=1;
	SELECT @@ROWCOUNT RowsAffected;
END
GO

-------------------------------------------------------
-- Delete (lógico) Ruta
-------------------------------------------------------
CREATE OR ALTER PROC dbo.MngBusRoutes_Delete
	@RotID INT,
	@UsrUpdateID INT = NULL
AS
BEGIN
	SET NOCOUNT ON;
	UPDATE MngBusRoute
	SET SecStatus=0, UsrUpdateID=@UsrUpdateID, SecUpdate=GETDATE()
	WHERE RotID=@RotID AND SecStatus=1;
	SELECT @@ROWCOUNT RowsAffected;
END
GO

-------------------------------------------------------
-- Listar Stops por Ruta
-------------------------------------------------------
CREATE OR ALTER PROC dbo.MngBusRouteStops_List
	@RotID INT
AS
BEGIN
	SET NOCOUNT ON;
	SELECT RS.BrsID, RS.RotID, RS.StpID, RS.BrsStopOrder, RS.BrsEstimatedTime,
		   S.StpName
	FROM MngBusRouteStop RS
	INNER JOIN MngBusStop S ON RS.StpID = S.StpID
	WHERE RS.RotID=@RotID AND RS.SecStatus=1
	ORDER BY RS.BrsStopOrder;
END
GO

-------------------------------------------------------
-- Agregar Stop
-------------------------------------------------------
CREATE OR ALTER PROC dbo.MngBusRouteStops_Add
	@RotID INT,
	@StpID INT,
	@BrsStopOrder INT,
	@BrsEstimatedTime TIME = NULL,
	@UsrCreateID INT = NULL
AS
BEGIN
	SET NOCOUNT ON;
	INSERT INTO MngBusRouteStop (RotID,StpID,BrsStopOrder,BrsEstimatedTime,SecStatus,UsrCreateID,SecCreate)
	VALUES (@RotID,@StpID,@BrsStopOrder,@BrsEstimatedTime,1,@UsrCreateID,GETDATE());
	SELECT BrsID=SCOPE_IDENTITY();
END
GO

-------------------------------------------------------
-- Update Stop
-------------------------------------------------------
CREATE OR ALTER PROC dbo.MngBusRouteStops_Update
	@BrsID INT,
	@RotID INT,
	@StpID INT,
	@BrsStopOrder INT,
	@BrsEstimatedTime TIME = NULL,
	@UsrUpdateID INT = NULL
AS
BEGIN
	SET NOCOUNT ON;
	UPDATE MngBusRouteStop
	SET StpID=@StpID,
		BrsStopOrder=@BrsStopOrder,
		BrsEstimatedTime=@BrsEstimatedTime,
		UsrUpdateID=@UsrUpdateID,
		SecUpdate=GETDATE()
	WHERE BrsID=@BrsID AND RotID=@RotID AND SecStatus=1;
	SELECT @@ROWCOUNT RowsAffected;
END
GO

-------------------------------------------------------
-- Delete (lógico) Stop
-------------------------------------------------------
CREATE OR ALTER PROC dbo.MngBusRouteStops_Delete
	@BrsID INT,
	@UsrUpdateID INT = NULL
AS
BEGIN
	SET NOCOUNT ON;
	UPDATE MngBusRouteStop
	SET SecStatus=0, UsrUpdateID=@UsrUpdateID, SecUpdate=GETDATE()
	WHERE BrsID=@BrsID AND SecStatus=1;
	SELECT @@ROWCOUNT RowsAffected;
END
GO

-------------------------------------------------------
-- Reordenar (recibe tabla TVP simulada por JSON en capa app) -> aquí simple loop
-- Ejemplo: se puede usar tabla tipo si deseas optimizar
-------------------------------------------------------

-- Primero eliminar el procedimiento almacenado que usa el tipo
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[MngBusRouteStops_Reorder]') AND type in (N'P'))
DROP PROCEDURE [dbo].[MngBusRouteStops_Reorder]
GO

-- Luego eliminar el tipo si existe
IF EXISTS (SELECT * FROM sys.types WHERE name = 'RouteStopOrderType' AND schema_id = SCHEMA_ID('dbo'))
DROP TYPE [dbo].[RouteStopOrderType]
GO

-- Crear el tipo de tabla
CREATE TYPE dbo.RouteStopOrderType AS TABLE(
    BrsID INT,
    BrsStopOrder INT
);
GO

-- Procedimiento almacenado para reordenar paradas
CREATE PROCEDURE dbo.MngBusRouteStops_Reorder
    @RotID INT,
    @Temp RouteStopOrderType 
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE RS
    SET BrsStopOrder = T.BrsStopOrder
    FROM MngBusRouteStop RS
    INNER JOIN @Temp T ON RS.BrsID = T.BrsID
    WHERE RS.RotID=@RotID AND RS.SecStatus=1;
    SELECT 1 OK;
END
GO

-------------------------------------------------------
-- Actualizar solo hora
-------------------------------------------------------
CREATE OR ALTER PROC dbo.MngBusRouteStops_UpdateTime
	@BrsID INT,
	@BrsEstimatedTime TIME = NULL,
	@UsrUpdateID INT = NULL
AS
BEGIN
	SET NOCOUNT ON;
	UPDATE MngBusRouteStop
	SET BrsEstimatedTime=@BrsEstimatedTime,
		UsrUpdateID=@UsrUpdateID,
		SecUpdate=GETDATE()
	WHERE BrsID=@BrsID AND SecStatus=1;
	SELECT @@ROWCOUNT RowsAffected;
END
GO

-------------------------------------------------------
-- Bulk Upsert (simple: si BrsID=0 inserta, sino update)
-- Esto se maneja normalmente en capa app; aquí patrón row-by-row.
-------------------------------------------------------
CREATE OR ALTER PROC dbo.MngBusRouteStops_BulkUpsert
	@RotID INT,
	@UsrUpdateID INT = NULL
AS
BEGIN
	-- Este SP se implementaría con TVP en producción.
	-- Placeholder: manejar desde código con Add / Update individuales.
	SELECT 0 AS ImplementedPlaceholder;
END
GO
