using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using SunExpert.Utility.Domain.Customize;
using SunExpert.Utility.Domain.Entity;
using SunExpert.Utility.RepositoryInterface.UoW;
using System;
using System.Collections.Generic;

namespace SunExpert.Utility.Service
{
    public partial class UtilityService
    {
        public DataTableAdapter TltTaskCondition_P(DataTableRequest obj)
        {
            using (IUtilityUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.UtilityRepository.TltTaskCondition_P(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        public TltTaskCondition TltTaskCondition_Save(TltTaskCondition obj)
        {
            using (IUtilityUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.TkcID != 0)
                    {
                        uow.UtilityRepository.Attach<TltTaskCondition>(obj);
                    }
                    else
                    {
                        uow.UtilityRepository.Add<TltTaskCondition>(obj);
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

        public List<TltTaskConditionCE> TltTaskCondition_L(TltTaskConditionCE obj)
        {

            List<TltTaskConditionCE> list = new List<TltTaskConditionCE>();
            using (IUtilityUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.UtilityRepository.TltTaskCondition_L(obj);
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
