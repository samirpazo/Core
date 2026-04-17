using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Entity;
using SunExpert.InformationTechnology.Domain.Filter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.InformationTechnology.Repository
{
    public partial class InformationTechnologyContext
    {

        #region Paginacion
        public DataTableAdapter TicUnsubscribe_P(DataTableRequest dt)
        {
            var filter = dt.GetFilter<TicUnsubscribeFilter>();
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "TicUnsubscribe_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("AreID", filter.AreID)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<TicUnsubscribeCE> list = ObjContext.Translate<TicUnsubscribeCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        #endregion

        public void TicUnsubscribe_L(TicUnsubscribe obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "TicUnsubscribe_L"
                    , SqlHelper.SqlParameter("UsbSunExpert", obj.UsbSunExpert)
                    , SqlHelper.SqlParameter("UsbSigrehu", obj.UsbSigrehu)
                    , SqlHelper.SqlParameter("UsbSAP", obj.UsbSAP)
                    , SqlHelper.SqlParameter("UsbScire", obj.UsbScire)
                    //, SqlHelper.SqlParameter("UsbWindows", obj.UsbWindows)
                    //, SqlHelper.SqlParameter("UsbEmail", obj.UsbEmail)
                    , SqlHelper.SqlParameter("UsbAriSunshine", obj.UsbAriSunshine)
                    , SqlHelper.SqlParameter("UsbSunshineCRM", obj.UsbSunshineCRM)
                    , SqlHelper.SqlParameter("TypeUnsubscribe", obj.TypeUnsubscribe)
                    , SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)
                );
        }
    }
}
