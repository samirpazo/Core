using System;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.RepositoryInterface;

namespace SunExpert.HumanResource.Service
{
    public partial class HumanResourceService
    {
        public HmnPreRegisterPerson HmnPreRegisterPerson_S(HmnPreRegisterPerson obj)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.PrpID != 0)
                    {
                        uow.HumanResourceRepository.Attach<HmnPreRegisterPerson>(obj);
                    }
                    else
                    {
                        uow.HumanResourceRepository.Add<HmnPreRegisterPerson>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {

                    throw ex.GetBaseException();
                }

                return obj;
            }
        }

        public DataTableAdapter HmnPreRegisterPerson_P(DataTableRequest dt)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.HumanResourceRepository.HmnPreRegisterPerson_P(dt);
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
