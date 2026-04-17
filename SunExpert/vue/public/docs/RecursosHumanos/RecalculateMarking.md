# Documentación del Procedimiento `usp_RecalculateMarkings`

## Descripción General

El procedimiento almacenado `usp_RecalculateMarkings` es un sistema inteligente de recálculo de marcaciones de asistencia que ajusta automáticamente las incidencias y estados de las marcaciones de un trabajador en una fecha específica, aplicando reglas de negocio basadas en horarios laborales y patrones de comportamiento.

## Parámetros de Entrada

| Parámetro | Tipo | Descripción |
|-----------|------|-------------|
| `@WkrID` | `INT` | ID del trabajador |
| `@Date` | `DATE` | Fecha de las marcaciones a recalcular |
| `@Range` | `TINYINT` | Rango de horario (normalmente día de la semana) |

## Funcionalidades Principales

### 1. Recálculo Inteligente de Incidencias

El sistema aplica lógica de alternancia automática para corregir incidencias incorrectas:

#### Reglas de Alternancia:
- **Primera marcación como salida**: Se convierte automáticamente a entrada (`00`)
- **Dos incidencias consecutivas iguales**: Se alternan según el contexto del horario
- **Validación por rangos de tiempo**: Las alternancias solo ocurren dentro de rangos válidos

#### Ejemplo de Corrección:
```
Marcaciones originales:  01 → 01 → 00 → 00
Marcaciones corregidas:  00 → 01 → 00 → 01
```

### 2. Cálculo de Estados de Marcación

El sistema asigna estados específicos basados en el tipo de horario y la hora de la marcación:

#### Estados Disponibles:
- `E`: Entrada válida
- `S`: Salida válida  
- `ER`: Entrada de refrigerio
- `SR`: Salida a refrigerio
- `IE`: Entrada inconsistente
- `IS`: Salida inconsistente

### 3. Tipos de Horario Soportados

#### HLAB (Horario Laboral Fijo)
Horario de trabajo principal con entrada y salida definidas.

**Reglas para Entradas (00):**
- **Entrada posterior al fin de jornada** → `IE` (Inconsistente)
- **Entrada muy temprana** (antes de horario - tolerancia) → `IE`
- **Entrada válida** → `E`

**Reglas para Salidas (01):**
- **Salida muy tardía** (después de horario + tolerancia) → `IS`
- **Salida antes del inicio** → `IS`
- **Salida válida** → `S`

#### HREF/IREF (Horarios de Refrigerio)
Horarios de descanso durante la jornada laboral.

**Reglas:**
- **Salida en horario de refrigerio** → `SR`
- **Entrada en horario de refrigerio** → `ER`

#### ILAB (Horario Laboral Indefinido)
Horario flexible sin restricciones estrictas.

**Reglas:**
- **Cualquier entrada** → `E`
- **Cualquier salida** → `S`

### 4. Validaciones de Contexto

#### Validación de Refrigerios:
```sql
-- ER sin SR previa → se marca como IE
IF @NewStatus = 'ER' AND (No existe SR previa)
    SET @NewStatus = 'IE'

-- SR sin entrada previa → se marca como IS  
IF @NewStatus = 'SR' AND (No existe entrada previa)
    SET @NewStatus = 'IS'
```

### 5. Cálculo de Tardanzas y Llegadas Tempranas

Para marcaciones de entrada (`E`) con horario fijo (`HLAB`):

#### Parámetros:
- **Tolerancia**: 5 minutos
- **Cálculo de diferencia**: Con respecto a la hora oficial de entrada

#### Ejemplos:
```
Horario oficial: 08:00:00
Tolerancia: 5 minutos

Marcación 07:45:00 → Entrada temprana: 15 minutos
Marcación 08:03:00 → A tiempo (dentro de tolerancia)
Marcación 08:10:00 → Tardanza: 10 minutos
```

### 6. Recálculo de Marcación para Cálculos

El sistema recalcula las horas efectivas según el tipo de horario:

#### Con Horario Fijo (HLAB):
- **Entrada**: Se toma la hora MAYOR (más tardía) entre marcación real y oficial
- **Salida**: Se toma la hora MENOR (más temprana) entre marcación real y oficial

#### Sin Horario Fijo:
- Se utiliza la hora real de la marcación

#### Ejemplo:
```
Horario oficial entrada: 08:00:00
Marcación real: 08:15:00
MrkMarkingCalculation: 08:15:00 (hora mayor)

Horario oficial salida: 17:00:00  
Marcación real: 16:45:00
MrkMarkingCalculation: 16:45:00 (hora menor)
```

### 7. Sistema de Enlazado de Marcaciones

El procedimiento enlaza automáticamente las marcaciones de entrada con sus correspondientes salidas:

#### Algoritmo de Enlazado:
1. Se recorren las marcaciones en orden cronológico
2. Cada entrada (`00`) se enlaza con la siguiente salida (`01`)
3. Se actualiza `MrkFKMarkingInput` y `MrkFKMarkingOut`

#### Ejemplo de Enlazado:
```
Secuencia: E1(08:00) → S1(12:00) → E2(13:00) → S2(17:00)
Enlaces:   E1 ←→ S1              E2 ←→ S2
```

## Ejemplos Prácticos

### Ejemplo 1: Día Normal con Refrigerio

**Configuración:**
- Horario laboral: 08:00 - 17:00 (HLAB)
- Refrigerio: 12:00 - 13:00 (HREF)

**Marcaciones originales:**
```
08:05:00 - Entrada (00)
12:00:00 - Salida a refrigerio (01)
13:00:00 - Entrada de refrigerio (00)  
17:00:00 - Salida (01)
```

**Resultado del recálculo:**
```
08:05:00 - E (Entrada válida, Tardanza: 5 min)
12:00:00 - SR (Salida a refrigerio)
13:00:00 - ER (Entrada de refrigerio)
17:00:00 - S (Salida válida)
```

### Ejemplo 2: Marcaciones Inconsistentes

**Marcaciones originales:**
```
01 (Salida) - 08:00:00    # Primera marcación es salida
01 (Salida) - 12:00:00    # Dos salidas seguidas  
00 (Entrada) - 13:00:00
00 (Entrada) - 17:00:00   # Dos entradas seguidas
```

**Resultado del recálculo:**
```
00 (Entrada) - 08:00:00   # Corregida a entrada
01 (Salida) - 12:00:00    # Alternada a salida
00 (Entrada) - 13:00:00   # Mantenida
01 (Salida) - 17:00:00    # Alternada a salida
```

### Ejemplo 3: Llegada Muy Temprana

**Configuración:**
- Horario: 08:00 - 17:00
- Tolerancia: 15 minutos

**Marcación:**
```
06:30:00 - Entrada (00)
```

**Resultado:**
```
06:30:00 - IE (Entrada inconsistente por ser muy temprana)
```

## Consideraciones Importantes

### Tolerancias por Defecto:
- **Consideración general**: 15 minutos
- **Tolerancia para tardanzas**: 5 minutos

### Transacciones:
- Todo el proceso se ejecuta en una transacción
- En caso de error, se hace rollback automático
- Se incluye manejo de excepciones completo

### Sincronización de Cache:
Al finalizar exitosamente, se ejecuta:
```sql
EXEC HmnCache_SyncDay @WkrID, @Date, 0
```

### Campos Actualizados:
- `MrkIncidence`: Tipo de marcación (00/01)
- `MrkStatusMarking`: Estado de la marcación (E/S/ER/SR/IE/IS)
- `MrkEarly`: Tiempo de llegada temprana
- `MrkTardiness`: Tiempo de tardanza
- `MrkMarkingCalculation`: Hora recalculada para cálculos
- `MrkMarkingCalculationTime`: Hora en formato decimal
- `MrkFKMarkingInput`: Enlace a marcación de entrada
- `MrkFKMarkingOut`: Enlace a marcación de salida
- `MrkStatus`: Estado activo (1)

## Uso Recomendado

```sql
-- Recalcular marcaciones de un trabajador para una fecha específica
EXEC usp_RecalculateMarkings 
    @WkrID = 123,
    @Date = '2025-07-21',
    @Range = 1;
```

Este procedimiento es especialmente útil para:
- Corrección automática de errores de marcación
- Aplicación consistente de reglas de negocio
- Mantenimiento de la integridad de datos de asistencia
- Procesamiento batch de correcciones masivas