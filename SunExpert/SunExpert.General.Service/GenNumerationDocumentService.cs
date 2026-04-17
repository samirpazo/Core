using System;
using SunExpert.General.Domain;
using SunExpert.General.RepositoryInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.General.Service
{
    public partial class GeneralService
    {
        public DataTableAdapter GenNumerationDocumentByPagination(DataTableRequest dt)
        {
            DataTableAdapter dta = new DataTableAdapter();

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.GeneralRepository.GenNumerationDocumentByPagination(dt);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }
        public GenNumerationDocument GenNumerationDocumentInsert(GenNumerationDocument nud, int usrCreate)
        {
            nud.UsrCreateID = usrCreate;

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Add<GenNumerationDocument>(nud);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.InnerException.GetBaseException();
                }
            }

            return nud;
        }
        public GenNumerationDocumentCE GenNumerationDocumentCurrent(GenNumerationDocumentCE obj)
        {

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.GeneralRepository.GenNumerationDocumentCurrent(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
        public GenNumerationDocument GenNumerationDocumentUpdate(GenNumerationDocument nud, int usrUpdate)
        {
            nud.UsrUpdateID = usrUpdate;

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Attach<GenNumerationDocument>(nud);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return nud;
        }
    }
}
