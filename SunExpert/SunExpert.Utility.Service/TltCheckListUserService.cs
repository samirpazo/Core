using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using SunExpert.Utility.Domain.Entity;
using SunExpert.Utility.RepositoryInterface.UoW;
using System;

namespace SunExpert.Utility.Service
{
    public partial class UtilityService
    {
        public DataTableAdapter TltCheckListUser_P(DataTableRequest dtr)
        {
            try
            {
                using (IUtilityUoW uow = GetUoWInstance())
                {
                    var answer = uow.UtilityRepository.TltCheckListUser_P(dtr);
                    return answer;
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw ex;
            }
        }
        public TltCheckListUser TltCheckListUser_S(TltCheckListUser obj)
        {
            using (IUtilityUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.ClsID != 0)
                    {
                        uow.UtilityRepository.Attach<TltCheckListUser>(obj);
                    }
                    else
                    {
                        uow.UtilityRepository.Add<TltCheckListUser>(obj);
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
