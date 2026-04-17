# Sistema de Reconsideración de Marcaciones

## Objetivo
Permitir la edición de marcaciones cerradas (ValidationStatus=2) por usuarios autorizados, dejando historial de cambios y observación obligatoria.

## Modelo de Datos

Tabla sugerida: `MarkingReconsideration`
- ReconsiderationID (PK)
- CacheDetailID (FK)
- WkrID (FK)
- MarkingDate
- PrevEntryTime
- PrevExitTime
- NewEntryTime
- NewExitTime
- Observation
- RequestedBy
- RequestedAt
- Status (1=aplicada, 2=revertida, 0=pending)
- AppliedAt
- RevertedAt

## Endpoints

- **POST /marking-reconsideration**  
  Crear reconsideración (aplica si ValidationStatus==2)
- **PUT /marking-reconsideration/:id/revert**  
  Revertir reconsideración (restaura valores originales)
- **GET /marking-reconsideration/history/:cacheDetailId**  
  Obtener historial de reconsideraciones por detalle

## Reglas de Negocio

- Solo se puede reconsiderar si ValidationStatus==2.
- Se puede tener varias reconsideraciones por detalle, solo la última está activa.
- Al revertir, se restaura el valor original.
- Observación es obligatoria.
- El historial solo es visible para usuarios con permiso.
- No se requieren adjuntos ni notificaciones por ahora.

## Ejemplo de payload

```json
{
  "CacheDetailID": 123,
  "WkrID": 456,
  "MarkingDate": "2024-07-25",
  "PrevEntryTime": "2024-07-25T08:00:00",
  "PrevExitTime": "2024-07-25T17:00:00",
  "NewEntryTime": "2024-07-25T09:00:00",
  "NewExitTime": "2024-07-25T18:00:00",
  "Observation": "Se corrigió por olvido de marcación",
  "RequestedBy": 789
}
```

---

**Nota:**  
La lógica de permisos y validación de roles debe implementarse en el backend y frontend según corresponda.
