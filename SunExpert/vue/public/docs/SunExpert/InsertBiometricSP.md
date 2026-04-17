# Documentación Técnica: Script de Procesamiento de Marcaciones de Asistencia (`HmnMarking_InsertFromBiometric`)

## 1. Propósito

Este script SQL tiene como objetivo principal determinar y asignar un estado de marcación (`@MrkStatusMarking`) a cada registro de asistencia de un trabajador. Analiza la marcación en el contexto del horario asignado al trabajador, su última marcación registrada y las reglas de negocio definidas para clasificarla como Entrada (E), Salida (S), Entrada a Refrigerio (ER), Salida de Refrigerio (SR), o diversos tipos de Inconsistencias (IE, IS). Adicionalmente, calcula las horas oficiales del turno, y los minutos de entrada temprana (`@MrkEarly`) o tardanza (`@MrkTardiness`).

## 2. Variables de Entrada al Proceso

El script opera con las siguientes variables de entrada principales:

*   **`@WkrID` (INT):** Identificador único del trabajador.
*   **`@Datetime` (DATETIME):** Fecha y hora exactas de la marcación que se está procesando.
*   **`@IP` (NVARCHAR(50)):** Dirección IP del equipo biométrico desde donde se realizó la marcación. Utilizada para identificar el `@BieID`.
*   **`@INCIDENCE` (CHAR(2)):** Código de incidencia de la marcación, provisto por el sistema de origen:
    *   `'00'`: Indica una intención de registrar una Entrada.
    *   `'01'`: Indica una intención de registrar una Salida.

## 3. Parámetros de Configuración del Sistema (Variables Declaradas)

Estos parámetros, declarados al inicio del script, influyen directamente en la lógica de procesamiento:

*   **`@ToleranceMin` (TINYINT):** Minutos de tolerancia para considerar una llegada tarde como tardanza efectiva.
    *   *Valor por defecto:* 5.
*   **`@Consideration` (TINYINT):** Minutos de margen alrededor de las horas de inicio/fin del Horario Laboral (HLAB) para determinar si una marcación es "demasiado temprana" o "demasiado tarde", resultando en una inconsistencia.
    *   *Valor por defecto:* 15.
*   **`@NocturnAdjustHourThreshold` (TINYINT):** Hora del día (en formato 24h) que sirve como umbral. Si una marcación de un turno nocturno ocurre después de la medianoche pero *antes* de esta hora, se considera que pertenece al turno que inició el día anterior.
    *   *Valor por defecto:* 12 (representando las 12:00 PM, aunque la lógica actual usa `DATEADD(HOUR, @NocturnAdjustHourThreshold, 0)` que para 12 sería mediodía, si se quiere antes de las 10 AM, el valor debería ser 10).

## 4. Estructura General del Script y Flujo Lógico

El script sigue una secuencia de pasos bien definidos:

### Pre-Validación:
*   **Detección de Duplicados:** Antes de cualquier procesamiento, verifica si ya existe una marcación para el `@WkrID` dentro de un intervalo de +/- 2 minutos de `@Datetime`. Si se encuentra, emite un `RAISERROR` y termina la ejecución.

### PASO 1: Obtener Información Básica del Horario y Trabajador
*   Obtiene `@ScheduleID` (ID del horario general) y `@ScheduleIDWorker` (ID del horario específico del trabajador) llamando a la función `dbo.GetActiveScheduleInfo(@WkrID, @Datetime)`.
*   Obtiene `@TypeScheduleID` (ID del tipo de horario) y `@TypeScheduleAbrev` (abreviatura del tipo de horario, ej. 'HF', 'HV') usando funciones `dbo.GetScheduleTypeID` y `dbo.GetScheduleTypeAbbreviation`.
*   Obtiene `@BieID` (ID del equipo biométrico) a partir de `@IP`.
*   **Manejo de Error (Sin Horario Activo):** Si no se encuentra un `@ScheduleID` o `@ScheduleIDWorker`, se considera una inconsistencia (`IE`/`IS`), se registra un log en `HmnMarking_Log` y se salta al final (`GOTO EndProcessing`).
*   Obtiene `@IsNocturn` (0 para diurno, 1 para nocturno) consultando `HmnAgreement` para el trabajador.
*   **Cálculo de `@DatetimeDeReferenciaDelTurno`:**
    *   Inicializa `@DatetimeDeReferenciaDelTurno` con la fecha de `@Datetime`.
    *   Si `@IsNocturn = 1` y la hora de `@Datetime` (`@TimeCurrentMarc`) es menor que `@NocturnAdjustHourThreshold`, `@DatetimeDeReferenciaDelTurno` se ajusta al día anterior. Esta es la fecha clave para determinar el día al que pertenece el turno.

### PASO 2: Calcular Rangos (Original y Ajustado)
*   `@RangeOriginal`: Día de la semana (1=Lunes, ..., 7=Domingo) de `@Datetime`, obtenido con `dbo.GetAdjustedDayOfWeek`.
*   `@RangeAjustado`: Día de la semana de `@DatetimeDeReferenciaDelTurno`. Este rango se usa para consultar los detalles del horario.

### PASO 3: Obtener Última Marcación Registrada
*   Consulta `HmnMarking` para obtener `@MrkIncidenceLast` y `@MrkStatusMarkingLast` de la última marcación válida (`SecStatus = 1`) del trabajador (`@WkrID`) que corresponda al `@RangeAjustado` y sea anterior a `@Datetime`.

### PASO 4: Obtener Detalles de Horarios (ILAB, HLAB, IREF)
*   Obtiene los códigos numéricos para 'ILAB', 'HLAB', 'IREF' usando `dbo.GetScheduleDetailTypeValue`.
*   Consulta `HmnScheduleWorkerDetail` usando `@ScheduleIDWorker` y `@RangeAjustado` para obtener:
    *   `@SddHourBeginILAB`, `@SddHourEndILAB`, `@SddMinILAB`
    *   `@SddHourBeginHLAB`, `@SddHourEndHLAB`, `@SddMinHLAB`
    *   `@SddHourBeginIREF`, `@SddHourEndIREF`, `@SddMinIREF`
*   Establece `@HasHLABDefinition` y `@HasIREFDefinition` (booleanos) si los horarios respectivos están definidos.
*   Determina `@sddMin` (minutos de refrigerio oficial) basado en una jerarquía: HLAB (si 'HF' y definido), luego ILAB, luego IREF. Si ninguno provee un valor, se usa un valor por defecto (45 min).

### PASO 5: Aplicar Jerarquía de Reglas para Determinar `@MrkStatusMarking`
Se evalúan las siguientes reglas en orden. Si una regla establece `@MrkStatusMarking`, las siguientes no se evalúan (debido a la condición `IF @MrkStatusMarking IS NULL`).

*   **Cálculo de Banderas de Tiempo:**
    *   `@IsTimeInILAB`: Determina si `@TimeCurrentMarc` cae dentro del rango `@SddHourBeginILAB` - `@SddHourEndILAB` (considerando cruce de medianoche).
    *   `@IsTimeInIREF`: Determina si `@TimeCurrentMarc` cae dentro del rango `@SddHourBeginIREF` - `@SddHourEndIREF` (considerando cruce de medianoche).
*   **Regla 0 (HF sin HLAB):** Si `@TypeScheduleAbrev = 'HF'` y `@HasHLABDefinition = 0`, se marca `IE`/`IS`.
*   **Regla 1 (Fuera de ILAB):** Si `@SddHourBeginILAB` está definido y `@IsTimeInILAB = 0`, se marca `IE`/`IS`.
*   **Regla 2 (Marcación de Refrigerio):** Si `@HasIREFDefinition = 1` y `@IsTimeInIREF = 1`:
    *   Si `@INCIDENCE = '01'` (intento de salida) y la última marcación fue `E` o `SR` -> `@MrkStatusMarking = 'ER'`.
    *   Si `@INCIDENCE = '00'` (intento de entrada) y la última marcación fue `ER` -> `@MrkStatusMarking = 'SR'`.
*   **Regla 3 (Inconsistencia con HLAB):** Si `@TypeScheduleAbrev = 'HF'` y `@HasHLABDefinition = 1`:
    *   Compara `@TimeCurrentMarc` con `@SddHourBeginHLAB` y `@SddHourEndHLAB` usando `@Consideration`. Si la marcación está fuera de estos rangos por más de `@Consideration`, se marca `IE`/`IS` según corresponda (Entrada/Salida Temprana/Tarde).
*   **Regla 4 (Lógica de Secuencia General):** Si ninguna regla anterior aplicó:
    *   Si `@INCIDENCE = '00'` (Entrada): Es `E` si no hay marcación previa o la última fue una salida (`S`, `IS`, `ER`) o retorno de refrigerio (`SR`). Sino, `IE`.
    *   Si `@INCIDENCE = '01'` (Salida): Es `S` si la última fue una entrada (`E`, `IE`, `SR`). Sino, `IS`.

### Post-Procesamiento y Cálculo de Horas Oficiales:
*   **Determinación de `@OfficialBeginTime` y `@OfficialEndTime`:**
    *   Si es 'HF' y HLAB está definido, se usan `@SddHourBeginHLAB` y `@SddHourEndHLAB`.
    *   Sino, si ILAB está definido, se usan `@SddHourBeginILAB` y `@SddHourEndILAB`.
    *   Como último recurso (si HLAB e ILAB no están definidos o completos), se usa `@TimeCurrentMarc`.
*   **Determinación de `@BaseDateEntry` y `@BaseDateExit`:**
    *   `@BaseDateEntry` se establece a `@DatetimeDeReferenciaDelTurno`.
    *   Si `@OfficialEndTime < @OfficialBeginTime` (turno cruza medianoche), `@BaseDateExit` es `@DatetimeDeReferenciaDelTurno + 1 día`.
    *   Sino, `@BaseDateExit` es `@DatetimeDeReferenciaDelTurno`.
*   **Cálculo de `@MrkOfficialEntry` y `@MrkOfficialExit` (DATETIME):** Se combinan `@BaseDateEntry` con `@OfficialBeginTime` y `@BaseDateExit` con `@OfficialEndTime`.
*   **Cálculo de `@MrkEarly` y `@MrkTardiness` (minutos):**
    *   Solo aplica si es 'HF', HLAB está definido y las horas oficiales son válidas.
    *   Para Entradas (`@INCIDENCE = '00'`):
        *   Si `@TimeCurrentMarc < @OfficialBeginTime`, se calcula `@MrkEarly`.
        *   Si `@TimeCurrentMarc > @OfficialBeginTime` y la diferencia excede `@ToleranceMin`, se calcula `@MrkTardiness`.
    *   Para Salidas (`@INCIDENCE = '01'`):
        *   Si `@TimeCurrentMarc < @OfficialEndTime`, se calcula `@MrkEarly` (salida temprana).
*   Se convierten `@MrkEarly` y `@MrkTardiness` a formato `TIME` (`@MrkEarlyTime`, `@MrkTardinessTime`).
*   Se calcula `@MrkMarkingCalculationTime` (representación decimal de la hora) y `@MrkMarkingCalculation` (es `@Datetime`).

### PASO 6: Insertar la Marcación (Actualmente Comentado)
*   El script incluye una sección comentada para insertar los resultados en la tabla `HmnMarking`.

## 5. Funciones Externas Utilizadas (Dependencias)

El script depende de las siguientes funciones de base de datos (UDFs):

*   `dbo.GetActiveScheduleInfo(@WkrID, @Datetime)`: Retorna `SdsID` y `SdwID`.
*   `dbo.GetScheduleTypeID(@ScheduleID)`: Retorna el ID del tipo de horario.
*   `dbo.GetScheduleTypeAbbreviation(@TypeScheduleID)`: Retorna la abreviatura del tipo de horario.
*   `dbo.GetAdjustedDayOfWeek(@Date)`: Retorna el día de la semana ajustado (Lunes=1).
*   `dbo.GetScheduleDetailTypeValue(@TypeAbrev)`: Retorna el valor numérico para un tipo de detalle de horario (ej. 'ILAB').

## 6. Puntos Clave para Desarrolladores

*   **Jerarquía de Reglas:** El orden de las reglas en el PASO 5 es crucial. Una marcación es clasificada por la primera regla que cumple.
*   **Manejo de Turnos Nocturnos:** La introducción de `@DatetimeDeReferenciaDelTurno` es fundamental para procesar correctamente las marcaciones que ocurren después de la medianoche pero pertenecen al turno del día anterior. Asegurar que `@NocturnAdjustHourThreshold` esté configurado adecuadamente es vital.
*   **Dependencia de Funciones:** La correcta implementación y funcionamiento de las UDFs listadas es esencial para que el script opere como se espera.
*   **Configuración de Horarios:** La precisión del script depende directamente de la correcta configuración de los horarios de los trabajadores en `HmnScheduleWorkerDetail`, incluyendo ILAB, HLAB (para HF), IREF y los minutos de refrigerio (`SddMin`).
*   **Lógica de Refrigerio (Regla 2):** La lógica para `ER` y `SR` depende estrictamente de la secuencia de la incidencia actual y la última marcación (`@MrkIncidenceLast`, `@MrkStatusMarkingLast`).
*   **Inserción Final:** La sección de `INSERT INTO HmnMarking` está actualmente comentada. Para producción, esta debe ser habilitada y asegurar que todos los campos mapeados sean correctos.
*   **Logging:** El script utiliza `PRINT` para depuración. En un entorno de producción, esto podría ser reemplazado o complementado con un sistema de logging más robusto si es necesario. El `INSERT INTO HmnMarking_Log` solo ocurre en caso de no encontrar horario activo.

## 7. Posibles Mejoras y Refactorización (Consideraciones Futuras)

*   **Modularización con Funciones:** Partes de la lógica, especialmente los chequeos complejos de tiempo dentro de rangos (ILAB, IREF) o la lógica de las Reglas 3 y 4, podrían encapsularse en funciones para mejorar la legibilidad y mantenibilidad.
*   **Tabla de Configuración de Reglas:** Para mayor flexibilidad, algunos parámetros de las reglas (ej. la secuencia exacta para ER/SR) podrían almacenarse en tablas de configuración.
*   **Manejo de Errores y Transacciones:** Implementar un manejo de errores más explícito con `TRY...CATCH` y el uso de transacciones explícitas alrededor de la inserción en `HmnMarking`.
*   **Optimización de Consultas:** Revisar las consultas a `HmnMarking` y `HmnScheduleWorkerDetail` para asegurar que estén optimizadas, especialmente si el volumen de datos es grande (verificar índices).