using System.Collections.Generic;
using System.Data;
using SunExpert.ExternalTrade.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.ExternalTrade.Repository
{
    public partial class ExternalTradeRepository
    {
        public DataTableAdapter ExtShipment_P(DataTableRequest dt)
        {
            return _DbContext.ExtShipment_P(dt);
        }

        public DataTable ExtShipment_InstructionDownload(ExtShipmentCE obj)
        {
            return _DbContext.ExtShipment_InstructionDownload(obj);
        }

        #region downloadLetterTemperature
        public DataTable ExtShipment_LetterTemperature(ExtShipmentCE obj)
        {
            return _DbContext.ExtShipment_LetterTemperature(obj);
        }
        #endregion

        public List<ExtShipmentCE> ExtShipment_Search(string DocNum)
        {
            return _DbContext.ExtShipment_Search(DocNum);
        }

        public List<ExtShipmentNotifierCE> ExtShipmentNotifier_S(string EspID)
        {
            return _DbContext.ExtShipmentNotifier_S(EspID);
        }
    }
}
