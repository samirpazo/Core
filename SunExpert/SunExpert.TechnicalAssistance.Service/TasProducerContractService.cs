using System;
using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.Domain.Entity;
using SunExpert.TechnicalAssistance.RepositoryInterface;

namespace SunExpert.TechnicalAssistance.Service
{
    public partial class TechnicalAssistanceService
    {
        public DataTableAdapter TasProducerContract_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasProducerContract_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }

        public TasProducerContract TasProducerContract_Save(TasProducerContract obj)
        {
            TasProducerContract agf = new TasProducerContract();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    //uow.BeginTransaction();
                    if (obj.PctID != 0)
                        uow.TechnicalAssistanceRepository.Attach<TasProducerContract>(obj);
                    else uow.TechnicalAssistanceRepository.Add<TasProducerContract>(obj);
                    uow.SaveChangesTransaction();

                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
                return agf;
            }
        }


        public List<TasProducerFarmLotCE> ProducerFarmLot_List(int PrdID, string search)
        {
            List<TasProducerFarmLotCE> dta = new List<TasProducerFarmLotCE>();
            using (ITechnicalAssistanceUoW ouw = GetUoWInstance())
            {
                dta = ouw.TechnicalAssistanceRepository.ProducerFarmLot_List(PrdID, search);
            }
            return dta;
        }
    }
}
