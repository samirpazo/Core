# Configuración del Job de Descarga de Marcaciones

Este documento describe los pasos necesarios para configurar el Job de Descarga de Marcaciones en el proyecto.

## 1. Requisitos Previos
- **DLLs para conexión con biométricos**: Asegúrate de que el proyecto en ISS tenga las DLLs necesarias para la conexión con los dispositivos biométricos.

## 2. Configuración del archivo `appsettings.json`
Dentro del proyecto, configura los siguientes parámetros en el archivo `appsettings.json`:

```json
"DB_CONFIG": {
    "SIGREHU": {
        "DB_SERV": "192.168.1.1",
        "DB_USER": "root",
        "DB_PASS": "password",
        "DB_NAME": "SIGREHU_TEST"
    },
    "SUNEXPERT": {
        "DB_SERV": "192.168.1.1",
        "DB_USER": "root",
        "DB_PASS": "password",
        "DB_NAME": "SUNEXPERT_DEMO"
    },
    "HANGFIRE_BIOMETRIC": {
        "DB_SERV": "192.168.1.1",
        "DB_USER": "root",
        "DB_PASS": "password",
        "DB_NAME": "Hangfire_Biometric_Test"
    }
},
"TIME_TO_JOB_SG": "5",
"DEVICE_INCLUDE_IP": "46",
"DAY_TO_SYNC": "2025-04-17" 
```

### Descripción de los parámetros:
- **DB_CONFIG**: Configuración de las bases de datos:
    - `SIGREHU`: Base de datos para SIGREHU.
    - `SUNEXPERT`: Base de datos para SunExpert.
    - `HANGFIRE_BIOMETRIC`: Base de datos para la ejecución y configuración del servicio de colas.
- **TIME_TO_JOB_SG**: Intervalo de tiempo para la ejecución del Job (en minutos). En este caso, cada 5 minutos.
- **DEVICE_INCLUDE_IP**: IDs de los dispositivos biométricos registrados en SIGREHU.
- **DAY_TO_SYNC**: Fecha de sincronización inicial en formato YYYY-MM-DD

## 3. Verificación del Servicio Anterior
- Asegúrate de que el antiguo servicio `SunexpertAttendance` no esté ejecutándose es nuestro Nemesis.
- Verifica que no haya otro servicio descargando marcaciones.

## 4. Levantar el Servicio
- Inicia el servicio y verifica su estado en la URL: `http://{tuapi.com}/hangfire`.
- Confirma que el servicio de colas y jobs esté correctamente levantado. Esto se verifica mediante el canvas de latidos en `/hangfire/servers`.

## 5. Verificación del Job
- Asegúrate de que el Job insertado tenga el id **`DonwloadTransactionJob_SG`** y el nombre **`DonwloadTransactionJob_SG.DownloadLogs`**.
- Verifica el tiempo de ejecución configurado.

## 6. Recomendaciones
- Documenta cualquier cambio realizado en el archivo `appsettings.json` para futuras referencias.
- Realiza pruebas en un entorno de desarrollo antes de implementar en producción. **-> salvo no le temas al exito como yo XD**.
- Monitorea regularmente el estado del servicio y los jobs en Hangfire.
- Mantén actualizadas las credenciales y configuraciones de las bases de datos.
- **El tiempo de ejecución del Job debe ser ajustado según las necesidades del proyecto y la carga de trabajo esperada**.

---
**Nota:** Este documento debe mantenerse actualizado conforme se realicen cambios en la configuración o en los requisitos del proyecto.