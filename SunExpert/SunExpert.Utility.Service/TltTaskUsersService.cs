using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using SunExpert.Utility.Domain.Entity;
using SunExpert.Utility.RepositoryInterface.UoW;
using System;

namespace SunExpert.Utility.Service
{
    public partial class UtilityService
    {
        public DataTableAdapter TltTaskUsers_P(DataTableRequest obj)
        {
            using (IUtilityUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.UtilityRepository.TltTaskUsers_P(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        public TltTaskUsers TltTaskUsers_S(TltTaskUsers obj)
        {
            using (IUtilityUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.TtuID != 0)
                    {
                        uow.UtilityRepository.Attach<TltTaskUsers>(obj);
                    }
                    else
                    {

                        uow.UtilityRepository.Add<TltTaskUsers>(obj);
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
