using System;
using System.Data;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Customize;
using SunExpert.TechnicalAssistance.Domain.Entity;
using SunExpert.TechnicalAssistance.RepositoryInterface;

namespace SunExpert.TechnicalAssistance.Service
{
    public partial class TechnicalAssistanceService
    {
        public TasCommitmentCarrierMaterial TasCommitmentCarrierMaterial_Save(TasCommitmentCarrierMaterial obj)
        {
            TasCommitmentCarrierMaterial tccm = new TasCommitmentCarrierMaterial();

            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    //uow.TechnicalAssistanceRepository.TasCommitmentCarrierMaterial_Save(obj);
                    if (obj.CcmID != 0)
                        uow.TechnicalAssistanceRepository.Attach<TasCommitmentCarrierMaterial>(obj);
                    else uow.TechnicalAssistanceRepository.Add<TasCommitmentCarrierMaterial>(obj);
                    uow.SaveChangesTransaction();

                }
                catch (Exception ex)
                {

                    throw ex.GetBaseException();
                }
                return tccm;
            }
        }


        public DataTableAdapter TasCommitmentCarrierMaterial_P(DataTableRequest dr)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasCommitmentCarrierMaterial_P(dr);
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            }
            return list;
        }


        public DataTable TasCommitmentLetterPDF(TasCommitmentCarrierMaterialCE dr)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.TechnicalAssistanceRepository.TasCommitmentLetterPDF(dr);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }

    }
}
