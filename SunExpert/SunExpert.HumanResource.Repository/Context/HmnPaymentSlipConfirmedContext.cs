using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;
using System.Collections.Generic;
using System.Linq;

namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceContext
    {
        public HmnPaymentSlipResultCE HmnPaymentSlipConfirmed_P(DataTableRequest dt)
        {
            HmnPaymentSlideConfirmedFilter obj = dt.GetFilter<HmnPaymentSlideConfirmedFilter>();

            var reader = SqlHelper.ExecuteDataReader(this
               , "HmnPaymentSlipConfirmeds_P"
               , SqlHelper.SqlParameter("Length", dt.length)
               , SqlHelper.SqlParameter("Start", dt.start)
               , SqlHelper.SqlParameter("Column", dt.orderColumn)
               , SqlHelper.SqlParameter("Dir", dt.orderDir)
               , SqlHelper.SqlParameter("Search", obj.Search)
               , SqlHelper.SqlParameter("StatusReceived", obj.StatusReceived)
               , SqlHelper.SqlParameter("SearchAreaID", obj.SearchAreaID)
               , SqlHelper.SqlParameter("TypeTurno", obj.TypeTurno)
               , SqlHelper.SqlParameter("GngID", obj.GngID)
               , SqlHelper.SqlParameter("TypePayroll", obj.TypePayrollIds)
               , SqlHelper.SqlParameter("PspYear", obj.PspYear)
               , SqlHelper.SqlParameter("PspMonth", obj.PspMonth)
               , SqlHelper.SqlParameter("PspWeek", obj.PspWeek)
               , SqlHelper.SqlParameter("PspTypeName", obj.PspTypeName)
           );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            // Leer estadísticas
            reader.NextResult();
            HmnPaymentSlipStatisticsCE stats = ObjContext.Translate<HmnPaymentSlipStatisticsCE>(reader).FirstOrDefault();

            // Leer datos
            reader.NextResult();
            List<HmnPaymentSlipConfirmedCE> list = ObjContext.Translate<HmnPaymentSlipConfirmedCE>(reader).ToList();

            //Leer Filtros
            reader.NextResult();
            List<HmnPaymentSlipListCE> filters = ObjContext.Translate<HmnPaymentSlipListCE>(reader).ToList();

            //Leer Consolidado
            reader.NextResult();
            List<HmnPaymentSlipConsolidated> consolidated = ObjContext.Translate<HmnPaymentSlipConsolidated>(reader).ToList();


            // Crear DataTable tradicional
            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);

            return new HmnPaymentSlipResultCE
            {
                DataTable = dta,
                Filters = filters,
                Statistics = stats,
                Consolidated = consolidated
            };
        }
        public List<HmnPaymentSlipListCE> HmnPaymentsConfirmed_L(HmnPaymentSlideConfirmedFilter flt)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "HmnPaymentsConfirmed_L"
             );

            List<HmnPaymentSlipListCE> list = ObjContext.Translate<HmnPaymentSlipListCE>(reader).ToList();

            return list;
        }

        public List<HmnTypeDocumentPaymentSlip> HmnTypeDocumentPaymentSlip_L()
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "HmnTypeDocumentPaymentSlip_L"
                );

            List<HmnTypeDocumentPaymentSlip> list = ObjContext.Translate<HmnTypeDocumentPaymentSlip>(reader).ToList();

            return list;
        }
    }
}
