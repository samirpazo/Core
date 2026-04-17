using System;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Entity;
using SunExpert.TechnicalAssistance.RepositoryInterface;

namespace SunExpert.TechnicalAssistance.Service
{
    public partial class TechnicalAssistanceService
    {

        public TasWarehouse TasWarehouse_Save(TasWarehouse obj)
        {
            TasWarehouse tcs = new TasWarehouse();

            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.WrhID != 0)
                    {
                        uow.TechnicalAssistanceRepository.Attach<TasWarehouse>(obj);
                    }
                    else
                    {
                        uow.TechnicalAssistanceRepository.Add<TasWarehouse>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {

                    throw ex.GetBaseException();
                }
                return tcs;
            }
        }

        public DataTableAdapter TasWarehouse_P(DataTableRequest dt)
        {
            DataTableAdapter list = new DataTableAdapter();

            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasWarehouse_P(dt);
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            }
            return list;
        }



    }
}
