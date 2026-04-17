using System.Collections.Generic;
using System.Data;
using System.Linq;
using SunExpert.ExternalTrade.Domain.Customize;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;

namespace SunExpert.ExternalTrade.Repository
{
    public partial class ExternalTradeContext
    {
        public DataTableAdapter ExtShipment_P(DataTableRequest dtr)
        {

            ExtShipmentCE obj = dtr.GetFilter<ExtShipmentCE>();
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "ExtShipment_P",
                    SqlHelper.SqlParameter("length", dtr.length),
                    SqlHelper.SqlParameter("Start", dtr.start),
                    SqlHelper.SqlParameter("Column", dtr.orderColumn),
                    SqlHelper.SqlParameter("Dir", dtr.orderDir),
                    SqlHelper.SqlParameter("Search", dtr.searchText),
                    SqlHelper.SqlParameter("BeginDate", obj.BeginDate),
                    SqlHelper.SqlParameter("EndDate", obj.EndDate)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<ExtShipmentCE> list = ObjContext.Translate<ExtShipmentCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;

        }

        #region  descarga de instruccion de embarque 

        public DataTable ExtShipment_InstructionDownload(ExtShipmentCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                    , "ExtShipment_InstructionDownload"
                    , SqlHelper.SqlParameter("EspID", obj.EspID)
                );

            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;

        }

        #endregion


        #region downloadLetterTemperature
        public DataTable ExtShipment_LetterTemperature(ExtShipmentCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                    , "ExtShipment_LetterTemperature"
                    , SqlHelper.SqlParameter("EspID", obj.EspID)
                );

            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;

        }
        #endregion



        public List<ExtShipmentCE> ExtShipment_Search(string DocNum)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this,
                "ExtShipmentGetOrder",
                SqlHelper.SqlParameter("@DocNum", DocNum)
                );

            List<ExtShipmentCE> list = ObjContext.Translate<ExtShipmentCE>(reader).ToList();

            return list;
        }

        public List<ExtShipmentNotifierCE> ExtShipmentNotifier_S(string EspID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this,
                "ExtShipmentGetNotifier",
                SqlHelper.SqlParameter("EspID", EspID)
                );

            List<ExtShipmentNotifierCE> list = ObjContext.Translate<ExtShipmentNotifierCE>(reader).ToList();

            return list;
        }
    }
}
