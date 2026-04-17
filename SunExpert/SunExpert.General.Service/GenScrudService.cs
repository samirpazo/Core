using System;
using System.Collections.Generic;
using System.Data;
using SunExpert.General.Domain.Customize;
using SunExpert.General.Domain.Entity;
using SunExpert.General.Domain.Filter;
using SunExpert.General.RepositoryInterface;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;

namespace SunExpert.General.Service
{
    public partial class GeneralService
    {

        public GenScrud GenScrud_Save(GenScrud obj)
        {
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.SrdID != 0)
                    {
                        uow.GeneralRepository.Attach<GenScrud>(obj);
                    }
                    else
                    {
                        uow.GeneralRepository.Add<GenScrud>(obj);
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

        public List<GenScrud> GenScrud_L(GenScrudFilter obj)
        {
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.GeneralRepository.GenScrud_L(obj);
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
