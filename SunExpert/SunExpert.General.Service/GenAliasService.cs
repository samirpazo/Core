using SunExpert.General.Domain.Customize;
using SunExpert.General.Domain.Entity;
using SunExpert.General.RepositoryInterface;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using System;
using System.Collections.Generic;

namespace SunExpert.General.Service
{
    public partial class GeneralService
    {
        public DataTableAdapter GenObjectAlias_P(DataTableRequest dt)
        {
            using (IGeneralUoW uow = GetUoWInstance())
            {
                return uow.GeneralRepository.GenObjectAlias_P(dt);
            }
        }

        public GenObjectAlias GenObjectAlias_S(GenObjectAlias obj, int userID)
        {
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.AlsID != 0)
                    {
                        uow.GeneralRepository.Attach<GenObjectAlias>(obj);
                    }
                    else
                    {
                        uow.GeneralRepository.Add<GenObjectAlias>(obj);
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

        public GenObjectAlias GenObjectAlias_Get(int alsID)
        {
            using (IGeneralUoW uow = GetUoWInstance())
            {
                return uow.GeneralRepository.GenObjectAlias_Get(alsID);
            }
        }

        public List<GenObjectAliasCE> GenObjectAlias_Tables(string search)
        {
            using (IGeneralUoW uow = GetUoWInstance())
            {
                return uow.GeneralRepository.GenObjectAlias_Tables(search);
            }
        }

        public List<GenObjectAliasCE> GenObjectAlias_Columns(string tableName, string search)
        {
            using (IGeneralUoW uow = GetUoWInstance())
            {
                return uow.GeneralRepository.GenObjectAlias_Columns(tableName, search);
            }
        }
    }
}
