using System.Collections.Generic;
using System.Data;
using SunExpert.ExternalTrade.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.ExternalTrade.RepositoryInterface.Repository
{
    public partial interface IExternalTradeRepository
    {
        DataTableAdapter ExtShipment_P(DataTableRequest dt);

        DataTable ExtShipment_InstructionDownload(ExtShipmentCE obj);

        #region downloadLetterTemperature
        DataTable ExtShipment_LetterTemperature(ExtShipmentCE obj);
        #endregion
        List<ExtShipmentCE> ExtShipment_Search(string DocNum);

        List<ExtShipmentNotifierCE> ExtShipmentNotifier_S(string EspID);
    }
}
