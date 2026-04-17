using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.Security.Domain;
using SunExpert.TechnicalAssistance.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceContext
    {
        public DataTableAdapter TasAdvanceProducerApproval_P(DataTableRequest dtr)
        {
            TasAdvanceProducerFilter obj = dtr.GetFilter<TasAdvanceProducerFilter>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasAdvanceProducerApproval_P"
                , SqlHelper.SqlParameter("Length", dtr.length)
                , SqlHelper.SqlParameter("Start", dtr.start)
                , SqlHelper.SqlParameter("Column", dtr.orderColumn)
                , SqlHelper.SqlParameter("Dir", dtr.orderDir)
                , SqlHelper.SqlParameter("Search", dtr.searchText)
                , SqlHelper.SqlParameter("AreID", obj.AreID)
                , SqlHelper.SqlParameter("TypeRequirement", obj.TypeRequirement)
                , SqlHelper.SqlParameter("AdpStatus", obj.AdpStatus)
                , SqlHelper.SqlParameter("CmaID", obj.CmaID)
                , SqlHelper.SqlParameter("PstID", obj.PstID)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();
            DataTableAdapter da = new DataTableAdapter(0, ObjContext.Translate<TasAdvanceProducerCE>(reader).ToList(), rt);

            return da;
        }

        public TasAdvanceProducerCE TasAdvanceProducerApproval_ByID(TasAdvanceProducerCE dr)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "TasAdvanceProducerAproval_L"
               , SqlHelper.SqlParameter("AdpID", dr.AdpID)
            );

            TasAdvanceProducerCE r;
            r = ObjContext.Translate<TasAdvanceProducerCE>(reader).FirstOrDefault();

            //DETALLE
            reader.NextResult();
            if (r != null)
            {
                r.AdvanceProducerDetail = ObjContext.Translate<TasAdvanceProducerDetailCE>(reader).ToList();
            }

            //APROBACION PENDIENTE
            reader.NextResult();
            r.Transaction = ObjContext.Translate<SecApprovalTransactionCE>(reader).FirstOrDefault();

            if (r.Transaction != null)
            {
                //USUARIOS DE APROBACION
                reader.NextResult();
                r.Transaction.UsersApproved = ObjContext.Translate<SecUserCE>(reader).ToList();
            }

            return r;
        }


        public DataTableAdapter TasApprovalTransactionListStatus_P(DataTableRequest dtr)
        {
            TasAdvanceProducerFilter filters = dtr.GetFilter<TasAdvanceProducerFilter>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "sp_ApprovalTransactionListStatus"
                , SqlHelper.SqlParameter("Length", dtr.length)
                , SqlHelper.SqlParameter("Start", dtr.start)
                , SqlHelper.SqlParameter("Column", dtr.orderColumn)
                , SqlHelper.SqlParameter("Dir", dtr.orderDir)
                , SqlHelper.SqlParameter("Search", dtr.searchText)

                , SqlHelper.SqlParameter("PstID", filters.PstID)
                , SqlHelper.SqlParameter("BeginDate", filters.BeginDate)
                , SqlHelper.SqlParameter("EndDate", filters.EndDate)
                , SqlHelper.SqlParameter("AtsStatus", filters.AtsStatus)
                , SqlHelper.SqlParameter("TypeApproval", filters.TypeApproval)


            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<ApprovalTransactionListStatusCE> list = ObjContext.Translate<ApprovalTransactionListStatusCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;


        }



    }
}
