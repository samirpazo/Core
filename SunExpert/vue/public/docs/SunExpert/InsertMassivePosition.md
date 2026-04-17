**Insercion masiva de Cargos**

```sql

SELECT PstName, COUNT(*) AS Total
FROM GenPosition
GROUP BY PstName
HAVING COUNT(*) > 1
ALTER PROCEDURE [dbo].[GenPosition_SaveMassive]
    @PstScireID        VARCHAR(8)   = NULL,
    @PstCodeSunat      VARCHAR(16)  = NULL,
    @PstName           VARCHAR(128),
    @PstAbbreviation   VARCHAR(128),
    @TypePositionName  VARCHAR(128), -- TIPO_CARGO (nombre)
    @AreaName          VARCHAR(128) = NULL, -- ÁREA (nombre)
    @BossName          VARCHAR(128) = NULL, -- JEFE_INMEDIATO (nombre)
    @IsBascCriticName  VARCHAR(64)  = NULL, -- CRÍTICO_BASC (nombre)
    @IsPermanent       VARCHAR(2)   = NULL, -- ES_FIJO ('SI'/'NO')
    @IsMedical         VARCHAR(2)   = NULL, -- PERSONAL_MEDICO ('SI'/'NO')
    @LaborRegimeName   VARCHAR(128) = NULL, -- TIPO_REGIMEN (nombre)
    @StatusName        VARCHAR(32)  = NULL, -- ESTADO (nombre)
    @OrgLevelValue     VARCHAR(8)   = NULL, -- JERARQUIA_ORGANIGRAMA (valor)
    @HierarchicalLevel VARCHAR(8)   = NULL, -- JERARQUIA_CARGO (valor)
    @OccupationalGroup VARCHAR(8)   = NULL, -- GRUPO_OCUPACIONAL (valor)
    @UsrCreateID       INT          = 1000
AS
BEGIN
    SET NOCOUNT ON;
    IF OBJECT_ID('tempdb..#Errores') IS NOT NULL DROP TABLE #Errores;
    CREATE TABLE #Errores (
        PstName VARCHAR(128),
        ErrorMsg VARCHAR(256)
    );

    DECLARE @PstID INT, @TypePosition INT, @SubAreaID INT, @AreaID INT, @DepartmentID INT, @BossID INT,
            @IsBascCritic INT, @LaborRegime INT, @Status INT, @OrgLevel INT, @Hierarchical INT, @Occupational INT;

    -- Buscar IDs por nombre/valor
    SELECT @TypePosition = DedValue FROM GenDefinitionDetail WHERE DedDescription = @TypePositionName AND DefID = 1039;
    SELECT @AreaID = AreID FROM GenArea WHERE AreName = @AreaName AND SecStatus = 1 AND TypeArea =3;
    SELECT @BossID = PstID FROM GenPosition WHERE PstName = @BossName AND SecStatus = 1;
    SELECT @IsBascCritic = DedValue FROM GenDefinitionDetail WHERE DedDescription = @IsBascCriticName AND DefID = 1150;
    SELECT @LaborRegime = DedHelper FROM GenDefinitionDetail WHERE DedDescription = @LaborRegimeName AND DefID = 1481;
    SELECT @Status = DedValue FROM GenDefinitionDetail WHERE DedDescription = @StatusName AND DefID = 1075;
    SELECT @OrgLevel = DedValue FROM GenDefinitionDetail WHERE DedValue = @OrgLevelValue AND DefID = 1519;
    SELECT @Hierarchical = DedValue FROM GenDefinitionDetail WHERE DedDescription = @HierarchicalLevel AND DefID = 1556;
    SELECT @Occupational = DedValue FROM GenDefinitionDetail WHERE DedDescription = @OccupationalGroup AND DefID = 1557;

    -- Convertir SI/NO a 1/0
    DECLARE @IsPermanentBit BIT = CASE WHEN @IsPermanent = 'SI' THEN 1 ELSE 0 END;
    DECLARE @IsMedicalBit BIT = CASE WHEN @IsMedical = 'SI' THEN 1 ELSE 0 END;

    -- Buscar si ya existe el cargo
    SELECT @PstID = PstID FROM GenPosition WHERE PstName = @PstName AND SecStatus = 1;

    IF (@PstID IS NOT NULL)
    BEGIN
        -- Validaciones de unicidad
        IF EXISTS (SELECT 1 FROM GenPosition WHERE PstAbbreviation = @PstAbbreviation AND PstID <> @PstID AND SecStatus = 1)
        BEGIN
            INSERT INTO #Errores (PstName, ErrorMsg) VALUES (@PstName, 'La abreviatura ya está registrada');
            GOTO FIN;
        END
        -- Actualizar
        UPDATE GenPosition
        SET PstScireID = @PstScireID,
            PstCodeSunat = @PstCodeSunat,
            PstAbbreviation = @PstAbbreviation,
            TypePosition = @TypePosition,
            AreID = @AreaID,
            PstParentID = @BossID,
            PstIsBascCriticSST = @IsBascCritic,
            PstIsPermanent = @IsPermanentBit,
            PstMedical = @IsMedicalBit,
            lbrID = @LaborRegime,
            PstStatus = @Status,
            TypeOrgLevel = @OrgLevel,
            TypeHierarchicalLevel = @Hierarchical,
            TypeOccupationalGroup = @Occupational,
            UsrUpdateID = @UsrCreateID,
            SecUpdate = GETDATE()
        WHERE PstID = @PstID;
    END
    ELSE
    BEGIN
        -- Validaciones de unicidad
        IF EXISTS (SELECT 1 FROM GenPosition WHERE PstName = @PstName AND SecStatus = 1)
        BEGIN
            INSERT INTO #Errores (PstName, ErrorMsg) VALUES (@PstName, 'El nombre del cargo ya está registrado');
            GOTO FIN;
        END
        IF EXISTS (SELECT 1 FROM GenPosition WHERE PstAbbreviation = @PstAbbreviation AND SecStatus = 1)
        BEGIN
            INSERT INTO #Errores (PstName, ErrorMsg) VALUES (@PstName, 'La abreviatura ya está registrada');
            GOTO FIN;
        END
        -- Generar correlativo
        DECLARE @table VARCHAR(100) = 'GenPosition';
        EXEC GenNumeration_Correlative @PstID OUTPUT, @table;
        IF (@PstID IS NULL)
        BEGIN
            INSERT INTO #Errores (PstName, ErrorMsg) VALUES (@PstName, 'Error con el correlativo de cargo');
            GOTO FIN;
        END
        -- Insertar
        INSERT INTO GenPosition
            (PstID, PstScireID, PstCodeSunat, PstName, PstAbbreviation, TypePosition, AreID, PstParentID, PstIsBascCriticSST,
             PstIsPermanent, PstMedical, lbrID, PstStatus, TypeOrgLevel, TypeHierarchicalLevel, TypeOccupationalGroup,
             SecStatus, UsrCreateID, SecCreate)
        VALUES
            (@PstID, @PstScireID, @PstCodeSunat, @PstName, @PstAbbreviation, @TypePosition, @AreaID, @BossID, @IsBascCritic,
             @IsPermanentBit, @IsMedicalBit, @LaborRegime, @Status, @OrgLevel, @Hierarchical, @Occupational,
             1, @UsrCreateID, GETDATE());
    END

    FIN:
    SELECT * FROM #Errores;
END
```