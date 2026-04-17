using SunExpert.General.Domain;
using SunExpert.General.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.General.ServiceInterface
{
    public partial interface IGeneralService
    {
        #region Send Message
        GenSendMessageCE GenSendMessage_S();
        #endregion

        #region Send Message - Enviar mensaje de Whatsapp
        void GenSendMessage_WhatsApp();
        #endregion

        #region WhatsApp - Paginated
        DataTableAdapter GenWhatsApp_P(DataTableRequest dt);
        #endregion

        #region WhatsApp - Save
        GenWhatsApp GenWhatsApp_Save(GenWhatsApp obj);
        #endregion
    }
}
