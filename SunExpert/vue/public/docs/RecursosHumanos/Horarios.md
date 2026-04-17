# 🕒 Documentación - Módulo de Horarios

## ✨ Índice

1.  [Introducción](#1-introducción)
2.  [Diccionario de Términos Clave del Sistema de Marcaciones](#2-diccionario-de-términos-clave-del-sistema-de-marcaciones)
3.  [Tipos de Horarios y su Impacto en las Marcaciones](#3-tipos-de-horarios-y-su-impacto-en-las-marcaciones)
4.  [Variables Importantes que el Sistema Revisa](#4-variables-importantes-que-el-sistema-revisa)
5.  [¿Cómo Decide el Sistema el Estado de una Marcación? (Los Pasos del Detective)](#5-cómo-decide-el-sistema-el-estado-de-una-marcación-los-pasos-del-detective)
6.  [Reglas Principales que Aplica el Sistema (Explicación Sencilla)](#6-reglas-principales-que-aplica-el-sistema-explicación-sencilla)
7.  [Casos Comunes: Entendiendo los Estados de Marcación (E, S, ER, SR, IE, IS)](#7-casos-comunes-entendiendo-los-estados-de-marcación-e-s-er-sr-ie-is)
8.  [Consideraciones Especiales](#8-consideraciones-especiales)
9.  [Cambios y Actualizaciones](#9-cambios-y-actualizaciones)

---

## 1. Introducción

Este documento tiene como objetivo definir y estandarizar los conceptos y reglas asociados a los horarios de trabajo utilizados en el sistema. Su finalidad es garantizar una interpretación clara y única para todos los usuarios.

Una parte fundamental de la gestión de asistencia es entender cómo el sistema interpreta cada marcación que un colaborador realiza (ya sea una entrada o una salida). Este proceso automático analiza varias "pistas" para asignar un **Estado de Marcación** (como Entrada Normal, Salida de Refrigerio, Inconsistencia, etc.). A continuación, te explicamos cómo funciona este "detective inteligente".

---

## 2. Diccionario de Términos Clave del Sistema de Marcaciones

Para entender cómo el sistema procesa las marcaciones, es útil conocer algunos términos:

| Término                         | Descripción Sencilla                                                                                                | Nombre Técnico (del Script) |
| :------------------------------ | :------------------------------------------------------------------------------------------------------------------ | :-------------------------- |
| **Incidencia de Marcación**     | Indica si el reloj o sistema registró la acción como una "Entrada" (`00`) o una "Salida" (`01`).                     | `@INCIDENCE`                |
| **Tipo de Horario Abreviado**   | Código que dice si el horario del empleado es Fijo (`HF`), Variable (`HV`), etc.                                    | `@TypeScheduleAbrev`        |
| **Intervalo Laboral (ILAB)**    | El rango de horas más amplio permitido para que un empleado marque su entrada o salida en un día específico.          | `ILAB`                      |
| **Horario Laboral (HLAB)**      | Las horas exactas de inicio y fin del turno asignado a un empleado con Horario Fijo.                                  | `HLAB`                      |
| **Intervalo de Refrigerio (IREF)** | El rango de horas permitido para que el empleado tome su refrigerio.                                                | `IREF`                      |
| **Estado de Marcación**         | El resultado final del análisis del sistema (E, S, ER, SR, IE, IS).                                                 | `@MrkStatusMarking`         |
| **Fecha de Referencia del Turno** | Para turnos nocturnos, es la fecha en que realmente comenzó el turno (puede ser el día anterior a la marcación).    | `@DatetimeDeReferenciaDelTurno` |
| **Rango Ajustado del Turno**    | El día de la semana (Lunes=1, ..., Domingo=7) correspondiente a la Fecha de Referencia del Turno.                   | `@RangeAjustado`            |
| **Minutos de Consideración**    | Un margen de tiempo (ej. 15 minutos) para determinar si una marcación en Horario Fijo es "demasiado temprana/tarde". | `@Consideration`            |
| **Umbral de Ajuste Nocturno**   | Hora límite (ej. 10:00 AM) para decidir si una marcación de madrugada pertenece al turno del día anterior.           | `@NocturnAdjustHourThreshold` |
| **Turno Nocturno**              | Indica si el turno del empleado cruza la medianoche.                                                                | `@IsNocturn`                |

---

## 3. Tipos de Horarios y su Impacto en las Marcaciones

El tipo de horario asignado a un colaborador es fundamental para el sistema:

*   **Horario Fijo (HF):**
    *   Implica que el colaborador tiene horas de entrada y salida específicas para cada día laborable (definidas en el **HLAB**).
    *   **Importante:** Para un empleado con Horario Fijo, el sistema **espera encontrar un HLAB definido** para los días que debe trabajar. Si marca en un día laborable (según su calendario) pero no hay un HLAB configurado para ese día en el sistema, la marcación generalmente se considerará una **Inconsistencia (IE o IS)**.
    *   Los días de descanso para un Horario Fijo no deben tener HLAB.

*   **Horario Variable (HV) u Otros Tipos:**
    *   Estos horarios pueden no tener horas de inicio y fin tan estrictas como un Horario Fijo.
    *   El sistema se basa más en el **Intervalo Laboral (ILAB)**, que es un rango de horas más amplio, para determinar la validez de la marcación.
    *   No se espera necesariamente un HLAB para cada marcación.

---

## 4. Variables Importantes que el Sistema Revisa

Cuando procesa una marcación, el sistema toma en cuenta principalmente:

*   **Quién marcó:** El código único del trabajador (`@WkrID`).
*   **Cuándo marcó:** La fecha y hora exactas de la marcación (`@Datetime`).
*   **Qué tipo de acción fue (según el reloj):** Si fue una "Entrada" o "Salida" (`@INCIDENCE`).
*   **Si el turno del empleado es de día o de noche:** (`@IsNocturn`).
*   **El tipo de horario del empleado:** Si es Fijo, Variable, etc. (`@TypeScheduleAbrev`).
*   **La fecha "real" a la que pertenece el turno:** Especialmente para los que trabajan de noche, el sistema calcula la `@DatetimeDeReferenciaDelTurno`. Por ejemplo, si alguien marca el viernes a la 1 AM, pero su turno empezó el jueves a las 10 PM, la fecha de referencia del turno será el jueves.

---

## 5. ¿Cómo Decide el Sistema el Estado de una Marcación? (Los Pasos del Detective)

El sistema sigue una serie de pasos lógicos (reglas) en un orden específico. Si una regla se cumple y asigna un estado, generalmente no evalúa las siguientes.

1.  **Determinación del Día del Turno:** Primero, para los turnos nocturnos, identifica la fecha correcta a la que pertenece la marcación (`@DatetimeDeReferenciaDelTurno`). Esto es crucial para consultar el horario correcto.

2.  **Consulta de Horarios:** Con la fecha de referencia del turno, el sistema busca los horarios definidos para ese empleado ese día: `ILAB`, `HLAB` (si aplica) e `IREF`.

3.  **Obtención de la Última Marcación:** Busca la última marcación válida que el empleado haya realizado *para ese mismo día de turno*.

4.  **Aplicación de Reglas (ver sección siguiente para detalle):** Comienza a aplicar una jerarquía de reglas para clasificar la marcación.

---

## 6. Reglas Principales que Aplica el Sistema (Explicación Sencilla)

El sistema aplica las reglas en este orden aproximado:

*   **Regla 0: ¿Horario Fijo sin Horario Laboral (HLAB) definido?**
    *   **Aplica si:** El empleado tiene Horario Fijo (`HF`) PERO para el día de referencia del turno no se encontró un `HLAB` (Horario Laboral específico) definido.
    *   **Resultado:** La marcación se considera una **Inconsistencia** (`IE` si fue Entrada, `IS` si fue Salida).
    *   *Ejemplo:* Empleado con Horario Fijo de Lunes a Viernes. Marca un Sábado (para el cual no tiene HLAB definido). Su marcación será `IE` o `IS`.

*   **Regla 1: ¿Marcó totalmente fuera del "permiso general" (ILAB)?**
    *   **Aplica si:** La hora de la marcación está antes del inicio del `ILAB` o después del fin del `ILAB`.
    *   **Resultado:** **Inconsistencia** (`IE` para Entrada, `IS` para Salida).
    *   *Ejemplo:* `ILAB` es de 07:00 a 22:00. Alguien marca a las 06:30. -> `IE`.

*   **Regla 2: ¿La marcación fue durante su hora de Refrigerio (IREF)?**
    *   **Aplica si:** La marcación ocurre dentro del `IREF` definido Y la secuencia es lógica.
    *   **Resultado:**
        *   Si la `INCIDENCIA` es "Salida" (01) Y la última marcación fue una Entrada (`E`) o Salida de Refrigerio (`ER`): Se considera **Entrada a Refrigerio (`SR`)**.
        *   Si la `INCIDENCIA` es "Entrada" (00) Y la última marcación fue una Entrada a Refrigerio (`SR`): Se considera **Salida de Refrigerio (`ER`)**.
    *   *Ejemplo:* `IREF` de 13:00 a 14:00.
        *   Última marcación `E`. Marca (tipo Salida) a las 13:05. -> `SR`.
        *   Última marcación `SR`. Marca (tipo Entrada) a las 13:55. -> `ER`.

*   **Regla 3: Si es Horario Fijo (HLAB), ¿marcó muy fuera de sus horas de turno?**
    *   **Aplica si:** El empleado tiene `HLAB` definido Y la marcación está fuera de los HLAB por más de los "Minutos de Consideración" (ej. 15 min).
    *   **Resultado:**
        *   Entrada MUCHO antes/después de `HLAB.HoraEntrada` -> **Inconsistencia de Entrada (`IE`)**.
        *   Salida MUCHO antes/después de `HLAB.HoraSalida` -> **Inconsistencia de Salida (`IS`)**.
    *   *Ejemplo:* `HLAB` 08:00-17:00, `Consideration` 15 min.
        *   Marca entrada a las 07:40 (más de 15 min antes de 08:00). -> `IE`.
        *   Marca salida a las 16:30 (más de 15 min antes de 17:00). -> `IS`.

*   **Regla 4: Lógica de Secuencia General (si ninguna regla anterior aplicó).**
    *   El sistema compara la marcación actual con la última marcación válida del empleado para ese turno.
    *   **Si intenta ENTRAR (`INCIDENCIA = '00'`):**
        *   Y la última fue Salida (`S`, `IS`), Salida de Refrigerio (`ER`), o Entrada a Refrigerio (`SR`), o es la primera del día/turno: Es una **Entrada (`E`)**.
        *   Pero si la última también fue una Entrada (`E`, `IE`): Es una **Inconsistencia de Entrada (`IE`)**.
    *   **Si intenta SALIR (`INCIDENCIA = '01'`):**
        *   Y la última fue Entrada (`E`, `IE`) o Salida de Refrigerio (`ER`): Es una **Salida (`S`)**.
        *   Pero si la última también fue Salida (`S`, `IS`) o Entrada a Refrigerio (`SR`), o no hay entrada previa: Es una **Inconsistencia de Salida (`IS`)**.

---

## 7. Casos Comunes: Entendiendo los Estados de Marcación (E, S, ER, SR, IE, IS)

Aquí algunos ejemplos para ilustrar cómo se asignan los estados:

*   **`E` (Entrada Normal):**
    *   *Ejemplo Diurno:* Ana tiene horario de 09:00 a 18:00. Su última marcación del día anterior fue una Salida. Hoy marca (tipo Entrada) a las 08:55. El sistema lo considera `E`.
    *   *Ejemplo Nocturno:* Luis tiene turno Jueves 22:00 a Viernes 06:00. Marca (tipo Entrada) el Jueves a las 21:50. Es su primera marcación del turno. -> `E`.

*   **`S` (Salida Normal):**
    *   *Ejemplo Diurno:* Ana (horario 09:00-18:00) marcó su entrada. Marca (tipo Salida) a las 18:05. -> `S`.
    *   *Ejemplo Nocturno:* Luis (turno Jueves 22:00 - Viernes 06:00) marcó su Salida de Refrigerio (`ER`) el Viernes a las 02:30. Marca (tipo Salida) el Viernes a las 05:58. -> `S`.

*   **`SR` (Entrada a Refrigerio - Comienza su descanso):**
    *   *Ejemplo Sencillo:* Carlos tiene `IREF` de 13:00-14:00. Su última marcación fue `E` a las 08:00. Marca (tipo Salida según el reloj) a las 13:02. -> `SR`.
    *   *Ejemplo con Múltiples Refrigerios (si permitido):* Sofía tiene `IREF` de 12:00-15:00. Marcó `E` (08:00), luego `SR` (12:05), luego `ER` (12:50). Vuelve a marcar (tipo Salida) a las 14:00. -> `SR` (segunda entrada a refrigerio).

*   **`ER` (Salida de Refrigerio - Termina su descanso y regresa):**
    *   *Ejemplo Sencillo:* Carlos (IREF 13:00-14:00) marcó `SR` a las 13:02. Marca (tipo Entrada según el reloj) a las 13:45. -> `ER`.

*   **`IE` (Inconsistencia de Entrada):**
    *   *Horario Fijo sin HLAB:* David tiene Horario Fijo de Lunes a Viernes. Intenta marcar entrada un Domingo (no tiene HLAB definido para Domingo). -> `IE` (por Regla 0).
    *   *Fuera de ILAB:* El `ILAB` de Elena es de 07:00 a 20:00. Marca entrada a las 06:00. -> `IE` (por Regla 1).
    *   *Horario Fijo - Demasiado Temprano:* El `HLAB` de Fernando es de 08:00-17:00 (con `@Consideration` de 15 min). Marca entrada a las 07:30. -> `IE` (por Regla 3).
    *   *Secuencia Incorrecta:* Gabriela marcó `E` a las 09:00. Sin haber salido, vuelve a marcar (tipo Entrada) a las 09:10. -> `IE` (por Regla 4, doble entrada).

*   **`IS` (Inconsistencia de Salida):**
    *   *Horario Fijo sin HLAB:* David (HF L-V) intenta marcar salida un Domingo. -> `IS` (por Regla 0).
    *   *Fuera de ILAB:* El `ILAB` de Elena es de 07:00 a 20:00. Marca salida a las 22:00. -> `IS` (por Regla 1).
    *   *Horario Fijo - Demasiado Temprano:* El `HLAB` de Fernando es de 08:00-17:00 (con `@Consideration` de 15 min). Marca salida a las 15:00. -> `IS` (por Regla 3).
    *   *Secuencia Incorrecta:* Héctor marcó `S` a las 17:00. Sin haber entrado de nuevo, vuelve a marcar (tipo Salida) a las 17:15. -> `IS` (por Regla 4, doble salida).
    *   *Salida sin Entrada Previa en Refrigerio:* Irene tiene `IREF` de 13:00-14:00. Su última marcación fue `E`. Marca (tipo Entrada) a las 13:30 (intentando hacer una Salida de Refrigerio sin haber Entrado a Refrigerio). El sistema podría marcarlo `IS` o `IE` dependiendo de la lógica exacta de la Regla 2 y 4 si la Regla 2 no se cumple.

---

## 8. Consideraciones Especiales

*   **Turnos Nocturnos:** El sistema está diseñado para manejar turnos que cruzan la medianoche. Utiliza la "Fecha de Referencia del Turno" (`@DatetimeDeReferenciaDelTurno`) y el "Umbral de Ajuste Nocturno" (`@NocturnAdjustHourThreshold`) para determinar a qué día de trabajo pertenece realmente una marcación (ej. una marcación del viernes a las 02:00 AM puede pertenecer al turno que comenzó el jueves). Esto asegura que se use el horario correcto y se busque la última marcación del turno correcto.

*   **Días de Descanso para Horarios Fijos:** Como se mencionó, si un empleado con Horario Fijo (`HF`) marca en un día que debería ser de descanso (y por lo tanto, no tiene un `HLAB` configurado en el sistema para ese día), la marcación se registrará como una Inconsistencia (`IE` o `IS`).

*   **Parámetro de "Consideración":** Para los Horarios Fijos (`HLAB`), existe un margen de tiempo (ej. 15 minutos, definido por `@Consideration`) antes de la hora de entrada/salida oficial y después de estas. Si la marcación está fuera de este margen, se considera una inconsistencia. Si está dentro del margen pero no es la hora exacta, puede no ser una inconsistencia de estado, pero sí podría registrarse como tardanza o salida temprana para otros cálculos.

*   **Marcaciones Duplicadas:** El sistema también verifica si se está intentando registrar una marcación muy seguida de otra (ej. dentro de 2 minutos). Si es así, la rechaza para evitar duplicados.

---

## 9. Cambios y Actualizaciones

| Fecha      | Cambio                                                                 | Responsable    |
| :--------- | :--------------------------------------------------------------------- | :------------- |
| 2025-03-29 | Primera versión del documento                                          | Echumacero (Dev) |
| 2025-06-09 | Actualización detallada del proceso de determinación de estado de marcación | Echumacero(Dev) |

---

> Esta guía te ayuda a entender cómo el sistema interpreta las marcaciones. Si ves un estado "IE" o "IS", usualmente significa que algo necesita ser revisado en el horario del empleado, en la configuración del sistema, o en cómo se hizo la marcación.
