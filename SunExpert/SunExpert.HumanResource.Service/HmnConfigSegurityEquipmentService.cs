using System;
using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource;
using SunExpert.Logger;
using SunExpert.HumanResource.RepositoryInterface;

namespace SunExpert.HumanResource.Service
{
    public partial class HumanResourceService
    {
        public DataTableAdapter HmnConfigSegurityEquipment_P(DataTableRequest dtr)
        {
            try
            {
                using (IHumanResourceUoW uow = GetUoWInstance())
                {
                    var answer = uow.HumanResourceRepository.HmnConfigSegurityEquipment_P(dtr);
                    return answer;
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw ex;
            }
        }

        public HmnConfigSegurityEquipment HmnConfigSegurityEquipment_S(HmnConfigSegurityEquipment obj)
        {

            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.CseID != 0)
                    {
                        uow.HumanResourceRepository.Attach<HmnConfigSegurityEquipment>(obj);
                    }
                    else
                    {
                        uow.HumanResourceRepository.Add<HmnConfigSegurityEquipment>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }

                return obj;
            }
        }
        public List<HmnConfigSegurityEquipment> HmnConfigSegurityEquipment_L(HmnConfigSegurityEquipment obj)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnConfigSegurityEquipment_L(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw;
                }
            }

        }
    }
}
