using Sunexpert.FreshProduction.Domain.Entity;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.FreshProduction.Domain.Entity;
using SunExpert.Helper.Plugin;
using System;
using System.Collections.Generic;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {
        public DataTableAdapter PrfIncidenceContainer_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.PrfIncidenceContainer_P(dr);
                    // 
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        public PrfIncidenceContainer PrfIncidenceContainer_Save(PrfIncidenceContainer obj)
        {
            PrfIncidenceContainer agf = new PrfIncidenceContainer();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    //uow.BeginTransaction();
                    if (obj.IncID != 0)
                        uow.FreshProductionRepository.Attach<PrfIncidenceContainer>(obj);
                    else uow.FreshProductionRepository.Add<PrfIncidenceContainer>(obj);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
                return agf;
            }
        }

        public List<PrfContainer> Container_List()
        {
            DataTableAdapter list = new DataTableAdapter();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.Container_List();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }




    }
}

