using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.RepositoryInterface;
using SunExpert.Logger;
using System;
using System.Collections.Generic;

namespace SunExpert.HumanResource.Service
{
    public partial class HumanResourceService
    {
        public DataTableAdapter HmnPreviousContract_P(DataTableRequest obj)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnPreviousContract_P(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public void HmnPreviousContract_SaveMassive(List<HmnPreviousContractCE> list)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Add<HmnPreviousContractCE>(list);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
    }
}
