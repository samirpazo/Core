using System;
using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.RepositoryInterface;

namespace SunExpert.HumanResource.Service
{
    public partial class HumanResourceService
    {
        public DataTableAdapter HmnChangeShiftMass_P(DataTableRequest dt)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    var abp = uow.HumanResourceRepository.HmnChangeShiftMass_P(dt);
                    return abp;
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
        public HmnChangeShiftMassCE HmnChangeShiftMass_S(HmnChangeShiftMassCE list)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.HumanResourceRepository.HmnChangeShiftMass_S(list);
                    return list;
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
    }
}
