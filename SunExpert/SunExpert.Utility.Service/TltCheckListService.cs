using System;
using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using SunExpert.Utility.Domain.Entity;
using SunExpert.Utility.RepositoryInterface.UoW;

namespace SunExpert.Utility.Service
{
    public partial class UtilityService
    {
        public DataTableAdapter TltCheckList_P(DataTableRequest dtr)
        {
            try
            {
                using (IUtilityUoW uow = GetUoWInstance())
                {
                    var answer = uow.UtilityRepository.TltCheckList_P(dtr);
                    return answer;
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw ex;
            }
        }

        public TltCheckList TltCheckList_S(TltCheckList obj)
        {
            using (IUtilityUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.CktID != 0)
                    {
                        uow.UtilityRepository.Attach<TltCheckList>(obj);
                    }
                    else
                    {
                        uow.UtilityRepository.Add<TltCheckList>(obj);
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
