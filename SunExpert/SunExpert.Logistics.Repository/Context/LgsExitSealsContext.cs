using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.Logistics.Domain;
using SunExpert.Logistics.Domain.Customize;
using SunExpert.Logistics.Domain.Entity;
using SunExpert.Logistics.Domain.Filter;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Logistics.Repository.Context
{
    public partial class LogisticsContext
    {
        public DataTableAdapter LgsExitSeals_P(DataTableRequest dtr)
        {
            LgsExitSealsFilter filter = dtr.GetFilter<LgsExitSealsFilter>();
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "LgsExitSeals_P",
                    SqlHelper.SqlParameter("length", dtr.length),
                    SqlHelper.SqlParameter("Start", dtr.start),
                    SqlHelper.SqlParameter("Column", dtr.orderColumn),
                    SqlHelper.SqlParameter("Dir", dtr.orderDir),
                    SqlHelper.SqlParameter("Search", dtr.searchText),
                    SqlHelper.SqlParameter("SlsDateBegin", filter.SlsDateBegin),
                    SqlHelper.SqlParameter("SlsDateEnd", filter.SlsDateEnd)

                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<LgsExitSealsCE> list = ObjContext.Translate<LgsExitSealsCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;
        }
        public DataTable LgsExitSeals_Excel(LgsExitSealsFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "LgsExitSeals_Excel"
               , SqlHelper.SqlParameter("SlsDateBegin", obj.SlsDateBegin)
               , SqlHelper.SqlParameter("SlsDateEnd", obj.SlsDateEnd)
            );
            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }
    }
}
