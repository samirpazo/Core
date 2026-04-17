using SunExpert.General.Domain.Customize;
using SunExpert.General.Domain.Entity;
using SunExpert.General.RepositoryInterface;
using SunExpert.Helper.Plugin;
using System;
using System.Collections.Generic;
using System.Data;

namespace SunExpert.General.Service
{
    public partial class GeneralService
    {
        public DataTableAdapter GenArea_P(DataTableRequest dt)
        {
            DataTableAdapter dta = new DataTableAdapter();

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.GeneralRepository.GenArea_P(dt);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
            return dta;
        }
        public DataTable GenArea_R(GenAreaCE obj)
        {


            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.GeneralRepository.GenArea_R(obj);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
        public List<GenAreaCE> GenArea_List(byte TypeArea, string Search)
        {
            List<GenAreaCE> dta = new List<GenAreaCE>();

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.GeneralRepository.GenArea_List(TypeArea, Search);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
            return dta;
        }

        public void GenArea_Save(GenArea obj)
        {
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Attach<GenArea>(obj);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
        public DataTable GenArea_SaveMassive(GenAreaCE obj)
        {
            DataTable result;
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    result = uow.GeneralRepository.GenArea_SaveMassive(obj);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
            return result;
        }
    }
}
