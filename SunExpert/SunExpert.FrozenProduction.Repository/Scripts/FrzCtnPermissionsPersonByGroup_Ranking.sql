USE [SUNEXPERT_DEMO]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Stored Procedure: FrzCtnPermissionsPersonByGroup_Ranking
-- Descripcion    : Ranking de trabajadores segun cantidad total de
--                  permisos y duracion total (minutos) en un rango de fechas.
-- Parametros:
--   @DateFrom  DATETIME  Fecha inicio del rango
--   @DateTo    DATETIME  Fecha fin del rango
--   @PpgMotive TINYINT   Motivo de permiso (0 = todos)
-- =============================================
CREATE OR ALTER PROC [dbo].[FrzCtnPermissionsPersonByGroup_Ranking]
    @DateFrom   DATETIME    = NULL,
    @DateTo     DATETIME    = NULL,
    @PpgMotive  TINYINT     = 0
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        PPG.PrsID,
        np.NtpName,
        np.NtpPaternalSurname,
        np.NtpMaternalSurname,
        p.PrsDocumentNumber                                         AS PrsNumberDocument,

        -- Total de permisos del trabajador en el rango
        COUNT(PPG.PpgID)                                            AS TotalPermissions,

        -- Total de minutos (PpgExitHour = salida, PpgEntryHour = retorno)
        -- Solo cuenta permisos con hora de retorno registrada
        COALESCE(SUM(
            CASE
                WHEN PPG.PpgEntryHour IS NOT NULL
                    AND DATEDIFF(MINUTE, PPG.PpgExitHour, PPG.PpgEntryHour) BETWEEN 0 AND 1440
                THEN DATEDIFF(MINUTE, PPG.PpgExitHour, PPG.PpgEntryHour)
                ELSE 0
            END
        ), 0)                                                        AS TotalMinutes

    INTO #RANKING

    FROM FrzCtnPermissionsPerson PPG
    LEFT JOIN GenNaturalPerson   np ON np.PrsID = PPG.PrsID
    LEFT JOIN GenPersonT          p ON p.PrsID  = PPG.PrsID

    WHERE
        PPG.SecStatus = 1
        AND (PPG.PpgMotive = @PpgMotive OR @PpgMotive = 0)
        AND (
            @DateFrom IS NULL
            OR CAST(PPG.PpgExitHour AS DATE) BETWEEN CAST(@DateFrom AS DATE) AND CAST(@DateTo AS DATE)
        )

    GROUP BY
        PPG.PrsID,
        np.NtpName,
        np.NtpPaternalSurname,
        np.NtpMaternalSurname,
        p.PrsDocumentNumber;

    -- Resultado ordenado: primero por mas permisos, luego por mayor duracion
    SELECT *
    FROM #RANKING
    ORDER BY
        TotalPermissions DESC,
        TotalMinutes     DESC;

    DROP TABLE #RANKING;
END
GO

-- =============================================
-- PRUEBA RAPIDA
-- =============================================
-- Semana actual
-- EXEC dbo.FrzCtnPermissionsPersonByGroup_Ranking
--     @DateFrom  = '2026-03-10',
--     @DateTo    = '2026-03-17',
--     @PpgMotive = 0;

-- Mes actual, filtrado por motivo 1
-- EXEC dbo.FrzCtnPermissionsPersonByGroup_Ranking
--     @DateFrom  = '2026-03-01',
--     @DateTo    = '2026-03-31',
--     @PpgMotive = 1;
