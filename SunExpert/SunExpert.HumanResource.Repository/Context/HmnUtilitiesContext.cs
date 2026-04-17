using iTextSharp.text.html;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Filter;
using SunExpert.Security.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceContext
    {
        public DataTableAdapter HmnUtilities_P(DataTableRequest dtr)
        {
            var filter = dtr.GetFilter<HmnUtilitiesFilter>();
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "HmnUtilities_P",
                    SqlHelper.SqlParameter("length", dtr.length),
                    SqlHelper.SqlParameter("Start", dtr.start),
                    SqlHelper.SqlParameter("Column", dtr.orderColumn),
                    SqlHelper.SqlParameter("Dir", dtr.orderDir),
                    SqlHelper.SqlParameter("Search", dtr.searchText),
                    SqlHelper.SqlParameter("DateBegin", filter.DateBegin),
                    SqlHelper.SqlParameter("SecRegistrationStatus", filter.SecRegistrationStatus),
                    SqlHelper.SqlParameter("SurPeriod", filter.SurPeriod)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<SecUtilitiesRegistrationCE> list = ObjContext.Translate<SecUtilitiesRegistrationCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;


        }

        public bool HmnUtilities_ChangeState(SecUtilitiesRegistrationCE entity)
        {
            SqlHelper.ExecuteDataReader(
                this,
                "HmnUtilities_ChangeState",
                SqlHelper.SqlParameter("PrsDocumentNumber", entity.PrsDocumentNumber),
                SqlHelper.SqlParameter("BnkAccountNumber", entity.BnkAccountNumber),
                SqlHelper.SqlParameter("BnkCCI", entity.BnkCCI),
                SqlHelper.SqlParameter("SecRegistrationStatus", entity.SecRegistrationStatus),
                SqlHelper.SqlParameter("SurToken", entity.SurToken),
                SqlHelper.SqlParameter("SurExcel", entity.SurExcel),
                SqlHelper.SqlParameter("SurTxt", entity.SurTxt),
                SqlHelper.SqlParameter("SurDepositDateSunshine", entity.SurDepositDateSunshine)
            );
            return true;
        }
    }
}
