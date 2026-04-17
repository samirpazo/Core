using System;
using SunExpert.General.Domain;
using SunExpert.General.RepositoryInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.General.Service
{
    public partial class GeneralService
    {
        #region GenDefinitionGroup
        public DataTableAdapter GenDefinitionGroupByPagination(DataTableRequest dt)
        {
            DataTableAdapter dta = new DataTableAdapter();

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.GeneralRepository.GenDefinitionGroupByPagination(dt);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }

        public GenDefinitionGroup GenDefinitionGroupInsert(GenDefinitionGroup dgr, int usrCreate)
        {
            dgr.UsrCreateID = usrCreate;

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Add<GenDefinitionGroup>(dgr);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }

            return dgr;
        }

        public GenDefinitionGroup GenDefinitionGroupUpdate(GenDefinitionGroup dgr, int usrUpdate)
        {
            dgr.UsrUpdateID = usrUpdate;

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Attach<GenDefinitionGroup>(dgr);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dgr;
        }
        #endregion

        #region GenDefinitionGroupDetail

        public GenDefinitionGroupDetail GenDefinitionGroupDetailInsert(GenDefinitionGroupDetail dgr, int usrCreate)
        {
            dgr.UsrCreateID = usrCreate;

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Add<GenDefinitionGroupDetail>(dgr);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }

            return dgr;
        }

        public GenDefinitionGroupDetail GenDefinitionGroupDetailUpdate(GenDefinitionGroupDetail dgr, int usrUpdate)
        {
            dgr.UsrUpdateID = usrUpdate;

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Attach<GenDefinitionGroupDetail>(dgr);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dgr;
        }
        #endregion

    }
}
