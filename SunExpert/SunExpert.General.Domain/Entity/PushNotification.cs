using System;
using System.Collections.Generic;

namespace SunExpert.General.Domain.Entity
{
    public class PushNotification
    {
        public int UsrID { get; set; }
        public string DNI { get; set; }
        public string PushToken { get; set; }
        public string Platform { get; set; }
        public byte? IsDevice { get; set; }
        public string DeviceName { get; set; }
        public string OsName { get; set; }
        public string OsVersion { get; set; }
        public string ModelName { get; set; }
        public string Brand { get; set; }
        public int? UsrCreateID { get; set; }
    }

    // Clase para el request de envío de notificación
    public class SendPushNotificationRequest
    {
        public string DNI { get; set; }
        public string Title { get; set; }
        public string Body { get; set; }
        public Dictionary<string, string> Data { get; set; }
    }

    public class SendMultiplePushNotificationRequest
    {
        public List<string> DNIs { get; set; }
        public string Title { get; set; }
        public string Body { get; set; }
        public Dictionary<string, string> Data { get; set; }
    }

    // Clase para respuesta de tokens
    public class PushTokenResponse
    {
        public string DNI { get; set; }
        public string PushToken { get; set; }
        public string Platform { get; set; }
        public byte? SecStatus { get; set; }
    }
}
