using System;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Entity;
using SunExpert.TechnicalAssistance.RepositoryInterface;

namespace SunExpert.TechnicalAssistance.Service
{
    public partial class TechnicalAssistanceService
    {

        public TasWarehouseEntrance TasWarehouseEntrance_Save(TasWarehouseEntrance obj)
        {
            TasWarehouseEntrance tcs = new TasWarehouseEntrance();

            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.WreID != 0)
                    {
                        uow.TechnicalAssistanceRepository.Attach<TasWarehouseEntrance>(obj);
                    }
                    else
                    {
                        uow.TechnicalAssistanceRepository.Add<TasWarehouseEntrance>(obj);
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


        public DataTableAdapter TasWarehouseEntrance_P(DataTableRequest dt)
        {
            DataTableAdapter list = new DataTableAdapter();

            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasWarehouseEntrance_P(dt);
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
