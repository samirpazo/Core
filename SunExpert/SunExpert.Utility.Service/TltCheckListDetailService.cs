using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using SunExpert.Utility.Domain.Entity;
using SunExpert.Utility.RepositoryInterface.UoW;
using System;

namespace SunExpert.Utility.Service
{
    public partial class UtilityService
    {
        public DataTableAdapter TltCheckListDetail_P(DataTableRequest dtr)
        {
            try
            {
                using (IUtilityUoW uow = GetUoWInstance())
                {
                    var answer = uow.UtilityRepository.TltCheckListDetail_P(dtr);
                    return answer;
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw ex;
            }
        }
        public TltCheckListDetail TltCheckListDetail_S(TltCheckListDetail obj)
        {
            using (IUtilityUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.CldID != 0)
                    {
                        uow.UtilityRepository.Attach<TltCheckListDetail>(obj);
                    }
                    else
                    {
                        uow.UtilityRepository.Add<TltCheckListDetail>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }

                return obj;
            }
        }
    }
}
