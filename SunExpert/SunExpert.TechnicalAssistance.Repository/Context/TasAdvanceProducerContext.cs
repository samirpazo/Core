using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.Security.Domain;
using SunExpert.Security.Domain.Customize;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.Domain.Customize;
using System.Collections.Generic;
using System.Linq;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceContext
    {

        public DataTableAdapter TasAdvanceProducer_P(DataTableRequest dt)
        {
            TasAdvanceProducerFilter filters = dt.GetFilter<TasAdvanceProducerFilter>();

            using (var reader = SqlHelper.ExecuteDataReader(this
                , "TasAdvanceProducer_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)

                , SqlHelper.SqlParameter("UsrID", filters.UsrID)
                , SqlHelper.SqlParameter("PrdID", filters.PrdID)
                , SqlHelper.SqlParameter("BeginDate", filters.BeginDate)
                , SqlHelper.SqlParameter("AdpStatus", filters.AdpStatus)

            ))
            {
                int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
                reader.NextResult();

                List<TasAdvanceProducerCE> list = ObjContext.Translate<TasAdvanceProducerCE>(reader).ToList();

                DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
                return dta;
            }
        }

        public TasAdvanceProducerCE TasAdvanceProducer_ById(TasAdvanceProducerFilter flt)
        {
            using (var reader = SqlHelper.ExecuteDataReader(this
               , "TasAdvanceProducer_ById"
               , SqlHelper.SqlParameter("AdpID", flt.AdpID)
               , SqlHelper.SqlParameter("UsrID", flt.UsrID)
           ))
            {
                //AdvanceProducer
                TasAdvanceProducerCE r;
                r = ObjContext.Translate<TasAdvanceProducerCE>(reader).FirstOrDefault();
                //DETALLE
                reader.NextResult();
                if (r != null)
                {
                    r.AdvanceProducerDetail = ObjContext.Translate<TasAdvanceProducerDetailCE>(reader).ToList();
                }
                return r;
            }
        }

        public List<SecUserCE> TasRequirementPermit_ListUser(TasRequirementPermitCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "TasRequirementPermit_ListUser"
               , SqlHelper.SqlParameter("AreID", obj.AreID)
           );


            List<SecUserCE> users = ObjContext.Translate<SecUserCE>(reader).ToList();

            return users;
        }

        public List<SecApprovalCircuitCE> TasAdvanceProducer_GetCircuits(SecApprovalTransactionCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "SecCircuit_ListByTrigger"
                , SqlHelper.SqlParameter("TypeCircuit", obj.TypeApproval)
                , SqlHelper.SqlParameter("UsrIDTrigger", obj.UsrIDTrigger)
                , SqlHelper.SqlParameter("DocEntry", obj.DocEntry)
            );

            List<SecApprovalCircuitCE> list = ObjContext.Translate<SecApprovalCircuitCE>(reader).ToList();

            return list;
        }

        public SecAlertCE TasApprovalTransactionApproved(SecApprovalTransactionCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "TasApprovalCircuit_Trigger"
                , SqlHelper.SqlParameter("TypeCircuit", obj.TypeApproval)
                , SqlHelper.SqlParameter("UsrID", obj.UsrCreateID)
                , SqlHelper.SqlParameter("UsrIDTrigger", obj.UsrIDTrigger)
                , SqlHelper.SqlParameter("AtsObservation", obj.AtsObservation)
                , SqlHelper.SqlParameter("DocEntry", obj.DocEntry)
                , SqlHelper.SqlParameter("Approved", (byte)0)
                , SqlHelper.SqlParameter("AtsStatus", obj.AtsStatus)
                , SqlHelper.SqlParameter("DocumentNumber", obj.DocumentNumber)
                , SqlHelper.SqlParameter("AccID", obj.AccID)
                , SqlHelper.SqlParameter("UsrUpdateID", obj.UsrUpdateID)
                , SqlHelper.SqlParameter("AtsIDTrigger", obj.AtsID)
            );

            SecAlertCE trs = ObjContext.Translate<SecAlertCE>(reader).FirstOrDefault();

            return trs;
        }


        public List<TasAgriculturalFarmResponsibleCollectingCE> TasAdvanceProducerResponsibles_L(int FltID)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "TasAgriculturalFarmResponsibleCollectingCE_L"
                , SqlHelper.SqlParameter("FltID", FltID)
            );

            List<TasAgriculturalFarmResponsibleCollectingCE> list = ObjContext.Translate<TasAgriculturalFarmResponsibleCollectingCE>(reader).ToList();

            return list;
        }


        public List<TasAdvanceProducerAttachmentCE> TasAdvanceProducerAttachment_P(int AdpID)
        {
            using (var reader = SqlHelper.ExecuteDataReader(this
               , "TasAdvanceProducerAttachment_P"
               , SqlHelper.SqlParameter("AdpID", AdpID)
               ))
            {
                List<TasAdvanceProducerAttachmentCE> list = ObjContext.Translate<TasAdvanceProducerAttachmentCE>(reader).ToList();
                return list;
            }
        }

        public DataTableAdapter TasAdvanceProducerFarmLot_P(DataTableRequest dt, int AdpID)
        {
            TasAdvanceProducerFilter filters = dt.GetFilter<TasAdvanceProducerFilter>();

            using (var reader = SqlHelper.ExecuteDataReader(this
                , "TasAdvanceProducerFarmLot_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("AdpID", AdpID)
            ))
            {
                int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
                reader.NextResult();

                List<TasAdvanceProducerFarmLotCE> list = ObjContext.Translate<TasAdvanceProducerFarmLotCE>(reader).ToList();

                DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
                return dta;
            }
        }





        public TasProducerCE TasAdvanceProducer_ByProducer(string PrdCardCode)
        {
            using (var reader = SqlHelper.ExecuteDataReader(this
               , "TasAdvanceProducer_ByProducer"
               , SqlHelper.SqlParameter("PrdCardCode", PrdCardCode)
           ))
            {
                TasProducerCE r = ObjContext.Translate<TasProducerCE>(reader).FirstOrDefault();
                return r;
            }
        }

    }
}
