# Lógica de Distribución y Compensación de Horas

## 📋 Resumen General

El sistema procesa las horas trabajadas semanalmente por cada empleado, calculando déficits y excedentes diarios, luego aplica una **compensación global semanal** donde los excedentes cubren los déficits antes de generar horas extras.

---

## 🔄 Flujo Principal del Proceso

### 1. **Cálculo de Déficits y Excedentes Diarios**
Para cada día laboral (excluyendo feriados y séptimos días):

```sql
-- Si trabajó menos de las horas requeridas
Déficit = Horas_Requeridas - Horas_Trabajadas (si es positivo)

-- Si trabajó más de las horas requeridas  
Excedente = Horas_Trabajadas - Horas_Requeridas (si es positivo)

-- Extras 25% = Primeras 2 horas de excedente
-- Extras 35% = Horas de excedente después de las primeras 2
```

### 2. **Compensación Global Semanal**
- Se suman todos los déficits de la semana
- Se suman todos los excedentes de la semana  
- Los excedentes compensan los déficits **antes** de convertirse en horas extras

### 3. **Redistribución Proporcional**
Las horas extras restantes se redistribuyen proporcionalmente entre los días que originalmente tuvieron excedentes.

---

## 📊 Ejemplo Práctico Detallado

### Trabajador: Juan Pérez
**Horas requeridas por día:** 8.00 horas  
**Semana:** 24-28 Febrero 2025

| Fecha | Horas Trabajadas | Déficit | Excedente | Ext25 Original | Ext35 Original |
|-------|------------------|---------|-----------|----------------|----------------|
| 24-Feb | 7.30 | 0.70 | 0.00 | 0.00 | 0.00 |
| 25-Feb | 7.21 | 0.79 | 0.00 | 0.00 | 0.00 |
| 26-Feb | 7.84 | 0.16 | 0.00 | 0.00 | 0.00 |
| 27-Feb | 9.40 | 0.00 | 1.40 | 1.40 | 0.00 |
| 28-Feb | 8.00 | 0.00 | 0.00 | 0.00 | 0.00 |

**📈 Totales Semanales:**
- **Total Déficit:** 0.70 + 0.79 + 0.16 = **1.65 horas**
- **Total Excedente 25%:** 1.40 horas
- **Total Excedente 35%:** 0.00 horas

---

## 🔧 Proceso de Compensación

### Paso 1: Compensación con Extras 35%
```
Déficit Restante: 1.65 horas
Extras 35% Disponibles: 0.00 horas
Compensación con 35%: 0.00 horas
✅ Déficit Restante: 1.65 horas
```

### Paso 2: Compensación con Extras 25%
```
Déficit Restante: 1.65 horas  
Extras 25% Disponibles: 1.40 horas
Compensación con 25%: 1.40 horas (se usan todas)
✅ Déficit Restante: 0.25 horas
```

### Resultado de Compensación
```
🟢 Extras 35% Restantes: 0.00 horas
🟢 Extras 25% Restantes: 0.00 horas  
🔴 Déficit No Compensado: 0.25 horas
```

**Interpretación:** El trabajador no completó sus horas semanales. Le faltan 0.25 horas (15 minutos) que no se pueden compensar.

---

## 📋 Redistribución Final

Como no quedan horas extras después de la compensación, la distribución final queda:

| Fecha | H_Trab | H_E25 | H_E35 | H_Ext | Estado |
|-------|---------|-------|-------|-------|--------|
| 24-Feb | 7.30 | 0.00 | 0.00 | 0.00 | Déficit parcial |
| 25-Feb | 7.21 | 0.00 | 0.00 | 0.00 | Déficit parcial |
| 26-Feb | 7.84 | 0.00 | 0.00 | 0.00 | Déficit parcial |
| 27-Feb | 8.00 | 0.00 | 0.00 | 0.00 | Compensado |
| 28-Feb | 8.00 | 0.00 | 0.00 | 0.00 | Normal |

---

## 🎯 Ejemplo con Horas Extras Resultantes

### Trabajador: María González  
**Horas requeridas por día:** 8.00 horas

| Fecha | Horas Trabajadas | Déficit | Excedente | Ext25 Original | Ext35 Original |
|-------|------------------|---------|-----------|----------------|----------------|
| 01-Mar | 7.50 | 0.50 | 0.00 | 0.00 | 0.00 |
| 02-Mar | 9.75 | 0.00 | 1.75 | 1.75 | 0.00 |
| 03-Mar | 11.25 | 0.00 | 3.25 | 2.00 | 1.25 |
| 04-Mar | 7.25 | 0.75 | 0.00 | 0.00 | 0.00 |
| 05-Mar | 8.00 | 0.00 | 0.00 | 0.00 | 0.00 |

**📈 Totales Semanales:**
- **Total Déficit:** 0.50 + 0.75 = **1.25 horas**
- **Total Excedente 25%:** 1.75 + 2.00 = **3.75 horas**  
- **Total Excedente 35%:** 1.25 horas

### Proceso de Compensación

#### Compensación con Extras 35%:
```
Déficit: 1.25 horas
Extras 35% Disponibles: 1.25 horas  
Compensación: 1.25 horas
✅ Déficit Compensado: 1.25 horas
✅ Extras 35% Restantes: 0.00 horas
```

#### Compensación con Extras 25%:
```
Déficit Restante: 0.00 horas (ya compensado)
✅ Extras 25% Restantes: 3.75 horas (sin usar para compensación)
```

### Redistribución Proporcional

**Cálculo de Proporciones:**
```
Día 02-Mar: 1.75 / 3.75 = 0.4667 (46.67%)
Día 03-Mar: 2.00 / 3.75 = 0.5333 (53.33%)
```

**Redistribución Final:**
```
Día 02-Mar: 3.75 × 0.4667 = 1.75 horas (sin cambio)
Día 03-Mar: 3.75 × 0.5333 = 2.00 horas (sin cambio)
```

### Resultado Final

| Fecha | H_Trab | H_E25 | H_E35 | H_Ext | Observaciones |
|-------|---------|-------|-------|-------|---------------|
| 01-Mar | 8.00 | 0.00 | 0.00 | 0.00 | Compensado |
| 02-Mar | 8.00 | 1.75 | 0.00 | 1.75 | Extras 25% |
| 03-Mar | 8.00 | 2.00 | 0.00 | 2.00 | Solo extras 25% |
| 04-Mar | 8.00 | 0.00 | 0.00 | 0.00 | Compensado |
| 05-Mar | 8.00 | 0.00 | 0.00 | 0.00 | Normal |

**🎉 Resultado:** El trabajador tiene **3.75 horas extras al 25%** en la semana.

---

## 🌙 Consideraciones Especiales

### Días Feriados y Séptimos Días
- **No participan** en el cálculo de déficits/excedentes
- **Todas las horas** se pagan como **tiempo doble** (H_Dobles)
- Se procesan por separado del sistema de compensación

### Vacaciones y Contingencias  
- **No generan horas trabajadas** ni extras
- Se registran como **horas permitidas** (HoursAllow)
- No afectan el cálculo de compensación semanal

### Turnos Nocturnos
- Se aplican **después** de la redistribución
- Dividen proporcionalmente las horas finales entre diurnas y nocturnas
- Mantienen la precisión decimal con redondeo a 2 decimales

---

## ⚙️ Parámetros del Sistema

| Parámetro | Valor | Descripción |
|-----------|-------|-------------|
| `@compensation` | 0/1 | 0=Calcular horas reales, 1=Usar promedio diario |
| `@DebugMode` | 0/1 | Activa/desactiva mensajes de depuración |
| Precisión decimal | 2 decimales | Todas las horas se redondean a centésimas |
| Extras 25% | Primeras 2 horas | Primeras 2 horas de excedente diario |
| Extras 35% | Después de 2 horas | Horas de excedente superiores a 2 |

---

## 🎯 Beneficios del Sistema

✅ **Compensación Justa:** Los déficits se compensan antes de generar extras  
<!-- ✅ **Cumplimiento Legal:** Respeta las regulaciones laborales de overtime   -->
✅ **Flexibilidad:** Maneja múltiples tipos de días y situaciones especiales  
✅ **Precisión:** Control decimal para evitar errores de redondeo  
✅ **Transparencia:** Sistema de debug para rastrear todos los cálculos  
✅ **Escalabilidad:** Procesa múltiples trabajadores eficientemente

---

## 🔍 Casos de Uso Comunes

### Caso 1: Semana Completa ✅
Trabajador cumple exactamente sus horas → Sin déficit ni extras

### Caso 2: Déficit Total ⚠️  
Trabajador no completa horas → Descuento por horas faltantes

### Caso 3: Exceso Moderado 💰
Trabajador excede ligeramente → Extras solo al 25%

### Caso 4: Exceso Alto 💰💰
Trabajador excede significativamente → Extras al 25% y 35%

### Caso 5: Compensación Perfecta ⚖️
Déficits y excedentes se equilibran → Sin pérdida ni ganancia extra