using System;
using SunExpert.General.Domain;
using SunExpert.General.Domain.Entity;
using SunExpert.General.RepositoryInterface;
using SunExpert.Helper.Plugin;
using Twilio;
using Twilio.Rest.Api.V2010.Account;
using Twilio.Types;

namespace SunExpert.General.Service
{
    public partial class GeneralService
    {

        #region Send Message
        public GenSendMessageCE GenSendMessage_S()
        {
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.GeneralRepository.GenSendMessage_S();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
        #endregion

        #region Send Message - Enviar mensaje de Whatsapp
        public void GenSendMessage_WhatsApp()
        {
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    GenSendMessageCE obj = new GenSendMessageCE();
                    obj = GenSendMessage_S();

                    var accountSid = obj.accountSid;
                    var authToken = obj.authToken;
                    TwilioClient.Init(accountSid, authToken);

                    var messageOptions = new CreateMessageOptions(
                        new PhoneNumber(obj.MsgNumberDestination));
                    messageOptions.From = new PhoneNumber(obj.MsgNumberSender);
                    messageOptions.Body = obj.MsgDescription;

                    var message = MessageResource.Create(messageOptions);

                    Console.WriteLine(message.Body);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
        #endregion

        #region WhatsApp - Paginated
        public DataTableAdapter GenWhatsApp_P(DataTableRequest dt)
        {
            DataTableAdapter dta = new DataTableAdapter();

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.GeneralRepository.GenWhatsApp_P(dt);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }
        #endregion

        #region WhatsApp - Save
        public GenWhatsApp GenWhatsApp_Save(GenWhatsApp obj)
        {
            using (IGeneralUoW uow = GetUoWInstance())
            {

                try
                {
                    if (obj.MgsID != 0)
                    {
                        uow.GeneralRepository.Attach<GenWhatsApp>(obj);
                    }
                    else
                    {
                        uow.GeneralRepository.Add<GenWhatsApp>(obj);
                    }

                    uow.SaveChangesTransaction();

                    return obj;

                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
        #endregion

    }
}
