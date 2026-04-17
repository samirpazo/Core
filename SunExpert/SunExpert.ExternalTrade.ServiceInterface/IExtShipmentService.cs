using System.Collections.Generic;
using System.Data;
using SunExpert.ExternalTrade.Domain.Customize;
using SunExpert.ExternalTrade.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.ExternalTrade.ServiceInterface
{
    public partial interface IExternalTradeService
    {
        DataTableAdapter ExtShipment_P(DataTableRequest dt);

        ExtShipment ExtShipment_Save(ExtShipment obj);

        List<ExtShipmentCE> ExtShipment_Search(string DocNum);

        List<ExtShipmentNotifierCE> ExtShipmentNotifier_S(string EspID);

        DataTable ExtShipment_InstructionDownload(ExtShipmentCE obj);

        #region downloadLetterTemperature
        DataTable ExtShipment_LetterTemperature(ExtShipmentCE obj);
        #endregion
    }
}
