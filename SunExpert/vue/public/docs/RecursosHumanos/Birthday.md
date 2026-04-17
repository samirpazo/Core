# 🎉 Job Diario: Envío de Mensajes de Cumpleaños 🎂

Este script automatiza el envío de mensajes de cumpleaños a los empleados que celebran su día especial. 📬

## 📋 Descripción
El proceso se encarga de enviar mensajes a las personas relacionadas con el empleado que cumple años, asegurando que se respeten las jerarquías y áreas correspondientes.

### 👥 Destinatarios
- **Jefe inmediato** del empleado.
- **Compañeros** de su misma área.

### ⚠️ Condiciones Especiales
- Si el cargo del **jefe inmediato** está clasificado como _"jefatura"_, el mensaje también debe enviarse al cargo de **gerencia**.

## 🕒 Frecuencia
Este proceso se ejecuta **diariamente** para garantizar que los mensajes sean enviados de manera oportuna y adecuada.

## actualidad de la implementación
el estado actual del proceso es **"En desarrollo"**. Se están realizando pruebas para asegurar que el envío de mensajes funcione correctamente y cumpla con los requisitos establecidos.
---
✨ ¡Celebremos juntos los cumpleaños de nuestros compañeros de trabajo! 🎊

<!-- jefe de aseguramiento de la calidad - no contar PSTID = 272 -->
<!-- qdlx nszx ycyh timr -->
<!--  
//var email = new MailMessage("notificaciones@sunshineperu.com", item.MacMail)
//{
//    Subject = $"[SE] Feliz Cumpleaños {item.NtpName}",
//    Body = "<html><body><h1></h1><p></p><img src=\"cid:miImagen\" /></body></html>",
//    BodyEncoding = System.Text.Encoding.UTF8,
//    IsBodyHtml = true
//};

//email.To.Add("jpazo@sunshineperu.com");
//email.To.Add("bienestarsocial@sunshineperu.com");

//var inline = new Attachment(memoryStream, $"{fullName}.jpg", "image/jpeg")
//{
//    ContentId = "miImagen",
//    ContentDisposition = { Inline = true, DispositionType = DispositionTypeNames.Inline }
//};

//email.Attachments.Add(inline);

//MailHelper.SendMail(email); 
-->