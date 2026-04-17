using System;
using System.Collections.Generic;
using SunExpert.General.Domain;
using SunExpert.General.RepositoryInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.General.Service
{
    public partial class GeneralService
    {
        #region GenDefinition
        public DataTableAdapter GenDefinitionByPagination(DataTableRequest dt)
        {
            DataTableAdapter dta = new DataTableAdapter();
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.GeneralRepository.GenDefinitionByPagination(dt);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }
        public List<GenDefinition> GenDefinitionList()
        {
            List<GenDefinition> dta = new List<GenDefinition>();
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.GeneralRepository.GenDefinitionList();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }
        public GenDefinition GenDefinitionInsert(GenDefinition def, int usrCreate)
        {
            def.UsrCreateID = usrCreate;

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Add<GenDefinition>(def);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }

            return def;
        }
        public GenDefinition GenDefinitionUpdate(GenDefinition def, int usrUpdate)
        {
            def.UsrUpdateID = usrUpdate;

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Attach<GenDefinition>(def);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return def;
        }

        #endregion

        #region GenDefinitionDetail
        public List<GenDefinitionDetailCE> GenDefinitionDetailCEByGroup(GenDefinitionDetailCE obj)
        {
            List<GenDefinitionDetailCE> list;

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.GeneralRepository.GenDefinitionDetailCEByGroup(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        public DataTableAdapter GenDefinitionDetailByPagination(DataTableRequest dt, GenDefinitionDetailCE ded)
        {
            DataTableAdapter dta = new DataTableAdapter();
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.GeneralRepository.GenDefinitionDetailByPagination(dt, ded);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }
        public GenDefinitionDetail GenDefinitionDetailInsert(GenDefinitionDetail ded, int usrCreate)
        {
            ded.UsrCreateID = usrCreate;

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Add<GenDefinitionDetail>(ded);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }



            return ded;
        }
        public GenDefinitionDetail GenDefinitionDetailUpdate(GenDefinitionDetail ded, int usrUpdate)
        {
            ded.UsrUpdateID = usrUpdate;

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Attach<GenDefinitionDetail>(ded);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return ded;
        }
        #endregion

    }
}
