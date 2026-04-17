-- ============================================================
-- Stored Procedures para GenPersonTelephone y GenPersonEmail
-- ============================================================

-- SP: Insertar teléfono de persona
CREATE OR ALTER PROCEDURE dbo.GenPersonTelephone_I
    @PrsID INT,
    @TypePhone TINYINT = NULL,
    @PpnNumberPhone VARCHAR(20),
    @PpnIsDefault TINYINT = NULL,
    @SecStatus TINYINT,
    @UsrCreateID INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @error  NVARCHAR(MAX)
              , @action VARCHAR(1)    = 'I'
              , @table  VARCHAR(100)  = 'GenPersonTelephone'
              , @PpnID  INT

        -- Ejecucion de sp, para traer el ultimo index registrado e insertarlo en tabla
        EXEC GenNumeration_Correlative 
            @PpnID OUTPUT
          , @table
        IF @PpnID IS NULL
            RETURN
		IF @PpnIsDefault = 1
        BEGIN
            UPDATE GenPersonTelephone
            SET PpnIsDefault = 0
            WHERE PrsID = @PrsID AND SecStatus = 1;
        END
        INSERT INTO dbo.GenPersonTelephone
               ( PpnID
               , PrsID
               , TYpePhone
               , PpnNumberPhone
               , SecStatus
               , UsrCreateID
               , UsrUpdateID
               , SecCreate
               , SecUpdate
               , PpnIsDefault
               )
        VALUES
               ( @PpnID
               , @PrsID
               , @TypePhone
               , @PpnNumberPhone
               , 1
               , @UsrCreateID
               , NULL
               , GETDATE()
               , NULL
               , @PpnIsDefault
               );

        COMMIT TRANSACTION;
        SELECT @PpnID AS PpnID;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

-- SP: Actualizar teléfono de persona
CREATE OR ALTER PROCEDURE dbo.GenPersonTelephone_U
    @PpnID INT,
    @PrsID INT,
    @TypePhone TINYINT = NULL,
    @PpnNumberPhone VARCHAR(20),
    @PpnIsDefault TINYINT = NULL,
    @SecStatus TINYINT,
    @UsrCreateID INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @error  NVARCHAR(MAX)
              , @action VARCHAR(1)    = 'U'
              , @table  VARCHAR(100)  = 'GenPersonTelephone'

        -- Si es default, quitar default de los demás teléfonos de esta persona (excepto el actual)
        IF @PpnIsDefault = 1
        BEGIN
            UPDATE GenPersonTelephone
            SET PpnIsDefault = 0
            WHERE PrsID = @PrsID AND PpnID <> @PpnID AND SecStatus = 1;
        END

        UPDATE ppn
          SET 
            ppn.PpnIsDefault = @PpnIsDefault
          , ppn.PpnNumberPhone = @PpnNumberPhone
          , ppn.TypePhone = @TypePhone
          , ppn.SecStatus = @SecStatus
          , ppn.UsrUpdateID = @UsrCreateID
          , ppn.SecUpdate = GETDATE()
        FROM dbo.GenPersonTelephone ppn
        WHERE ppn.PpnID = @PpnID;

        COMMIT TRANSACTION;
        SELECT @PpnID AS PpnID;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

-- SP: Insertar email de persona
CREATE OR ALTER PROCEDURE dbo.GenPersonEmail_I
    @PrsID INT,
    @PemEmail VARCHAR(100),
    @TypeDomainEmail TINYINT = NULL,
    @PemIsDefault TINYINT = NULL,
    @SecStatus TINYINT,
    @UsrCreateID INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @error  NVARCHAR(MAX)
              , @action VARCHAR(1)    = 'I'
              , @table  VARCHAR(100)  = 'GenPersonEmail'
              , @PemID  INT

        -- Ejecucion de sp, para traer el ultimo index registrado e insertarlo en tabla
        EXEC GenNumeration_Correlative 
            @PemID OUTPUT
          , @table
        IF @PemID IS NULL
            RETURN

		IF @PemIsDefault = 1
        BEGIN
            UPDATE GenPersonEmail
            SET PemIsDefault = 0
            WHERE PrsID = @PrsID AND SecStatus = 1;
        END


        INSERT INTO dbo.GenPersonEmail
               ( PemID
               , PrsID
               , PemEmail
               , SecStatus
               , UsrCreateID
               , UsrUpdateID
               , SecCreate
               , SecUpdate
               , PemIsDefault
			   , TypeDomainEmail
               )
        VALUES
               ( @PemID
               , @PrsID
               , @PemEmail
               , 1
               , @UsrCreateID
               , NULL
               , GETDATE()
               , NULL
               , @PemIsDefault
			   , @TypeDomainEmail
               );


        COMMIT TRANSACTION;
        SELECT @PemID AS PemID;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

-- SP: Actualizar email de persona
CREATE OR ALTER PROCEDURE dbo.GenPersonEmail_U
    @PemID INT,
    @PrsID INT,
    @PemEmail VARCHAR(100),
    @TypeDomainEmail TINYINT = NULL,
    @PemIsDefault TINYINT = NULL,
    @SecStatus TINYINT,
    @UsrCreateID INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @error  NVARCHAR(MAX)
              , @action VARCHAR(1)    = 'U'
              , @table  VARCHAR(100)  = 'GenPersonEmail'

		IF @PemIsDefault = 1
        BEGIN
            UPDATE GenPersonEmail
            SET PemIsDefault = 0
            WHERE PrsID = @PrsID AND PemID <> @PemID AND SecStatus = 1;
        END

        UPDATE pem
          SET 
            pem.PemEmail		= @PemEmail
          , pem.PemIsDefault	= @PemIsDefault
          , pem.SecStatus		= @SecStatus
          , pem.UsrUpdateID		= @UsrCreateID
          , pem.SecUpdate		= GETDATE()
		  , pem.TypeDomainEmail = @TypeDomainEmail
        FROM dbo.GenPersonEmail pem
        WHERE pem.PemID = @PemID;

        COMMIT TRANSACTION;
        SELECT @PemID AS PemID;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

PRINT 'Stored Procedures para GenPersonTelephone y GenPersonEmail creados correctamente';
GO
