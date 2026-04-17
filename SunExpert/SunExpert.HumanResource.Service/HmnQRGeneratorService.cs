using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.RepositoryInterface;
using SunExpert.Logger;
using System;

namespace SunExpert.HumanResource.Service
{
    public partial class HumanResourceService
    {
        public HmnQRGeneratorCE HmnQRGenerator_L(HmnQRGeneratorFilter obj)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnQRGenerator_L(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
    }
}
