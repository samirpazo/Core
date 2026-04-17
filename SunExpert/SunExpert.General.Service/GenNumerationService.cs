using System;
using System.Collections.Generic;
using SunExpert.General.Domain;
using SunExpert.General.RepositoryInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.General.Service
{
    public partial class GeneralService
    {
        public DataTableAdapter GenNumerationByPagination(DataTableRequest dt)
        {
            DataTableAdapter dta = new DataTableAdapter();

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.GeneralRepository.GenNumerationByPagination(dt);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }
        public GenNumeration GenNumerationInsert(GenNumeration num, int usrCreate)
        {
            num.UsrCreateID = usrCreate;

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Add<GenNumeration>(num);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.InnerException.GetBaseException();
                }
            }

            return num;
        }

        public GenNumeration GenNumerationUpdate(GenNumeration num, int usrUpdate)
        {
            num.UsrUpdateID = usrUpdate;

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Attach<GenNumeration>(num);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return num;
        }
        public List<GenGenericTypeCE> GenGenericTypeByTablesNoNumeration()
        {
            List<GenGenericTypeCE> list = new List<GenGenericTypeCE>();

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.GeneralRepository.GenGenericTypeByTablesNoNumeration();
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
