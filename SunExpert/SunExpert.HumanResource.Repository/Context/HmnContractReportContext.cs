using System;
using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.Domain.Filter;

namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceContext
    {
        public DataTableAdapter HmnAgreement_PR(DataTableRequest dt)
        {
            HmnContractReportFilter obj = dt.GetFilter<HmnContractReportFilter>();

            var reader = SqlHelper.ExecuteDataReader(this
               , "HmnAgreement_PR"
               , SqlHelper.SqlParameter("Length", dt.length)
               , SqlHelper.SqlParameter("Start", dt.start)
               , SqlHelper.SqlParameter("Column", dt.orderColumn)
               , SqlHelper.SqlParameter("Dir", dt.orderDir)
               , SqlHelper.SqlParameter("Search", dt.searchText)
               , SqlHelper.SqlParameter("AmsBeginDate", obj.AmsBeginDate)
               , SqlHelper.SqlParameter("AmsEndDate", obj.AmsEndDate)
               , SqlHelper.SqlParameter("TypeOccupationalCategory", obj.TypeOccupationalCategory)
               , SqlHelper.SqlParameter("AreID", obj.AreID)
               , SqlHelper.SqlParameter("AmsStatus", obj.AmsStatus)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<HmnContractReportCE> list = ObjContext.Translate<HmnContractReportCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;

        }

        public List<HmnContractReportUnloadExcelCE> HmnAgreement_LR(HmnContractReportFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "HmnAgreement_LR"
                    , SqlHelper.SqlParameter("AmsBeginDate", obj.AmsBeginDate)
                    , SqlHelper.SqlParameter("AmsEndDate", obj.AmsEndDate)
                    , SqlHelper.SqlParameter("TypeOccupationalCategory", obj.TypeOccupationalCategory)
                    , SqlHelper.SqlParameter("AreID", obj.AreID)
                    , SqlHelper.SqlParameter("AmsStatus", obj.AmsStatus)
                );

            List<HmnContractReportUnloadExcelCE> list = ObjContext.Translate<HmnContractReportUnloadExcelCE>(reader).ToList();

            return list;
        }
    }
}



