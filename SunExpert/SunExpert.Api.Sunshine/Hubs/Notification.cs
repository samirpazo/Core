using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNet.SignalR;
using Microsoft.AspNet.SignalR.Hubs;
using SunExpert.DinningHall.Domain.Customize;

namespace SunExpert.Api.Sunshine.Hubs
{
    [HubName("notification")]
    public class Notification : Hub
    {
        // Método estático para enviar notificaciones desde cualquier parte del código
        public static void NotifyMedicalQueueUpdate()
        {
            try
            {
                var context = GlobalHost.ConnectionManager.GetHubContext<Notification>();
                context.Clients.Group("updateMedicalQueue").SendMessageMedicalQueue();
                System.Diagnostics.Debug.WriteLine("[SignalR Hub] Notificación enviada al grupo: updateMedicalQueue");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[SignalR Hub] Error al enviar notificación: {ex.Message}");
            }
        }

        public void Send(string name, List<MenuDailyCE> list)
        {
            Clients.All.SendMessage(name, list);
        }
        public void SendMessageGroup(Object Message, string group)
        {
            Clients.Group(group).SendMessageGroup(Message, group);
        }
        //GRUPO DE HIDROTERMINA
        public void SendMessageGroupHydrothermal(string group)
        {
            Clients.Group(group).SendMessageGroupHydrothermal(group);
        }
        //END

        //GRUPO DE MOSTRAR EN PANTALLA GIGANTE CUANTAS JABAS LLEVA LA DE EMPAQUE
        public void SendMessageTagCountPacking(string group)
        {
            Clients.Group(group).SendMessageTagCountPacking(group);
        }
        //END
        public void SendMessageTagfingerprint(string group)
        {
            Clients.Group(group).SendMessageTagfingerprint(group);
        }

        // GRUPO DE COLA MÉDICA
        public void SendMessageMedicalQueue(string group)
        {
            // Enviar mensaje a todos los clientes del grupo
            Clients.Group(group).SendMessageMedicalQueue();
        }

        public void BroadcastMedicalQueueUpdate(string group)
        {
            // Método alternativo para enviar actualizaciones
            Clients.Group(group).SendMessageMedicalQueue();
        }
        // END

        //GRUPO DE MOSTRAR EN PANTALLA GIGANTE CUANTAS JABAS LLEVA LA DE EMPAQUE
        public void SendMessageCreatePacking(string group)
        {
            Clients.Group(group).SendMessageCreatePacking(group);
        }
        //END

        public void SendMessageSendParihuela(string group)
        {
            Clients.Group(group).SendMessageSendParihuela(group);
        }

        public void SendMessageSupplyCalibrator(string group)
        {
            Clients.Group(group).SendMessageSupplyCalibrator(group);
        }

        public void SendMessageSendDamage(string group)
        {
            Clients.Group(group).SendMessageSendDamage(group);
        }


        //CONGELADO

        public void SendFrozenParihuela(string group)
        {
            Clients.Group(group).frozenUpdateWaitingSendParihuela(group);
        }

        public void FrozenEntryParihuelaIntunnel(string group)
        {
            Clients.Group(group).frozenUpdateWaitingEntryParihuelaIntunnel(group);
        }


        //FIN CONGELADO

        public void SendMessageGroups(string Message, string[] groups)
        {
            Clients.Groups(groups).SendMessageGroups(Message);
        }
        public void SendMessageUser(string Message, string UsrID)
        {
            Clients.User(UsrID).SendMessageUser(Message);
        }
        public void SendMessageClient(string Message, string conectionID)
        {

            Clients.Client(conectionID).SendMessageClient(Message);
        }
        public async Task addToGroup(string group)
        {
            await Groups.Add(Context.ConnectionId, group);
        }
        public async Task removeFromGroup(string group)
        {
            await Groups.Remove(Context.ConnectionId, group);
        }
        public override Task OnConnected()
        {

            return base.OnConnected();
        }
        public override Task OnDisconnected(bool stopCalled)
        {
            return base.OnDisconnected(stopCalled);
        }
        public override Task OnReconnected()
        {
            return base.OnReconnected();
        }
    }
}