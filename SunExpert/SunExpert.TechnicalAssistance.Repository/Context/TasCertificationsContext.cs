using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.Domain.Customize;
using SunExpert.TechnicalAssistance.Domain.Entity;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceContext
    {
        public DataTableAdapter TasCertificationsByPagination(DataTableRequest dt)
        {
            //TasAgriculturalFarmCE usr = dt.GetFilter<TasAgriculturalFarmCE>();
            TasFarmLotFilterCE usr = dt.GetFilter<TasFarmLotFilterCE>();


            if (usr.FltID == 0 && usr.RcfID == null)
            {
                return new DataTableAdapter(dt.draw, new List<TasCertificationsCE>(), 0);
            }

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasCertificationsCE_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("FltID", usr.FltID)
                , SqlHelper.SqlParameter("RcfID", usr.RcfID)
                , SqlHelper.SqlParameter("CmaID", usr.CmaID)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<TasCertificationsCE> list = ObjContext.Translate<TasCertificationsCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        //codigo edgar
        public DataTableAdapter TasCertificationsByPagination2(DataTableRequest dt)
        {
            //TasAgriculturalFarmCE usr = dt.GetFilter<TasAgriculturalFarmCE>();
            TasFarmLotCE usr = dt.GetFilter<TasFarmLotCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasCertificationCE_L"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("FltID", usr.FltID)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<TasCertificationsCE> list = ObjContext.Translate<TasCertificationsCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        //fin codigo edgar

        public List<TasTypeCertification> TasTypeCertification_List(string Search)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "TasTypeCertification_List",
                SqlHelper.SqlParameter("@Search", Search)
                );

            List<TasTypeCertification> list = ObjContext.Translate<TasTypeCertification>(reader).ToList();

            return list;
        }


        public List<TasTypeCertificationDetail> TasTypeCertificationDetail_List(int TcID, string Search)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "TasTypeCertificationDetail_List",
                SqlHelper.SqlParameter("@TcID", TcID),
                SqlHelper.SqlParameter("@Search", Search)
                );

            List<TasTypeCertificationDetail> list = ObjContext.Translate<TasTypeCertificationDetail>(reader).ToList();

            return list;
        }



    }
}
