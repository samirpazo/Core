using System;
using System.Collections.Generic;
using SunExpert.General.Domain.Entity;
using SunExpert.General.Domain.Filter;
using SunExpert.General.RepositoryInterface;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;

namespace SunExpert.General.Service
{
    public partial class GeneralService
    {
        #region GenProfession
        public DataTableAdapter GenProfession_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.GeneralRepository.GenProfession_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
            return list;
        }
        #endregion
        public void GenProfession_Save(GenProfession obj)
        {
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Attach<GenProfession>(obj);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
        public List<GenProfession> GenProfessionList(GenProfessionFilter obj)
        {
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.GeneralRepository.GenProfessionList(obj);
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
