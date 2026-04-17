using SunExpert.General.Domain;
using SunExpert.General.Domain.Customize;
using SunExpert.General.Domain.Entity;
using SunExpert.General.RepositoryInterface;
using SunExpert.Helper.Plugin;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SunExpert.General.Service
{
    public partial class GeneralService
    {
        #region GenPerson
        public DataTableAdapter GenPersonByPagination(DataTableRequest dt, int Parameter, int Status)
        {
            DataTableAdapter dta = new DataTableAdapter();

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.GeneralRepository.GenPersonByPagination(dt, Parameter, Status);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }
        public int GenPersonInsert(GenPerson prs, int usrCreate)
        {
            prs.UsrCreateID = usrCreate;

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    if (prs.PrsID == 0)
                        uow.Add<GenPerson>(prs);
                    else uow.Attach<GenPerson>(prs);

                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.InnerException.GetBaseException();
                }
            }

            return prs.PrsID;
        }

        public int GenPersonUpdate(GenPerson prs, int usrUpdate)
        {
            prs.UsrUpdateID = usrUpdate;

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Attach<GenPerson>(prs);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return prs.PrsID;
        }
        public GenPersonCE GenPersonCE(GenPersonCE obj)
        {
            GenPersonCE dta = new GenPersonCE();

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.GeneralRepository.GenPersonCE(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }
        public GenPersonCE GenPersonNaturaCE(GenPersonCE obj)
        {
            GenPersonCE dta = new GenPersonCE();

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.GeneralRepository.GenPersonNaturaCE(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }
        public GenPersonCE GenPersonCEByID(int ID)
        {
            GenPersonCE dta = new GenPersonCE();

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.GeneralRepository.GenPersonCEByID(ID);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }
        public GenNaturalPersonCE GenNaturalPersonCEByID(GenPersonCE obj)
        {
            GenNaturalPersonCE dta = new GenNaturalPersonCE();

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.GeneralRepository.GenNaturalPersonCEByID(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }
        public GenNaturalPersonCE GenNaturalPersonCEDocument(string document)
        {
            GenNaturalPersonCE dta = new GenNaturalPersonCE();

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.GeneralRepository.GenNaturalPersonCEDocument(document);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }

        public GenJuridicPersonCE GenJuridicPersonCEByID(GenPersonCE person)
        {
            GenJuridicPersonCE dta = new GenJuridicPersonCE();

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.GeneralRepository.GenJuridicPersonCEByID(person);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }
        public GenPersonCE GenPersonCEByWorker(GenPersonCE obj)
        {
            GenPersonCE dta = new GenPersonCE();

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.GeneralRepository.GenPersonCEByWorker(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }
        #endregion

        #region GenNaturalPerson
        public int GenNaturalPersonInsert(GenNaturalPerson ntp, int usrCreate)
        {
            ntp.UsrCreateID = usrCreate;
            ntp.UsrUpdateID = usrCreate;

            if (ntp.GenPerson != null)
            {
                ntp.GenPerson.UsrCreateID = usrCreate;
                ntp.GenPerson.UsrUpdateID = usrCreate;
                ntp.GenPerson.SecStatus = 1;
            }
            if (ntp.GenNaturalPersonDriver != null && ntp.GenNaturalPersonDriver.Count > 0)
            {
                ntp.GenNaturalPersonDriver.First().UsrCreateID = usrCreate;
                ntp.GenNaturalPersonDriver.First().UsrUpdateID = usrCreate;
                ntp.GenNaturalPersonDriver.First().SecStatus = 1;
            }
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    if (ntp.NtpID == 0)
                        uow.Add<GenNaturalPerson>(ntp);
                    else uow.Attach<GenNaturalPerson>(ntp);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }

            return ntp.NtpID;
        }
        public int GenNaturalPersonUpdate(GenNaturalPerson ntp, int usrUpdate)
        {
            ntp.UsrUpdateID = usrUpdate;

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Attach<GenNaturalPerson>(ntp);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return ntp.NtpID;
        }
        #endregion

        #region GenJuridicPerson
        public int GenJuridicPersonInsert(GenJuridicPerson jrp, int usrCreate)
        {
            jrp.UsrCreateID = usrCreate;

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    if (jrp.PrsID == 0)
                        uow.Add<GenJuridicPerson>(jrp);
                    else uow.Attach<GenJuridicPerson>(jrp);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.InnerException.GetBaseException();
                }
            }

            return jrp.JrpID;
        }
        public int GenJuridicPersonUpdate(GenJuridicPerson jrp, int usrUpdate)
        {
            jrp.UsrUpdateID = usrUpdate;

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Attach<GenJuridicPerson>(jrp);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return jrp.JrpID;
        }
        #endregion

        #region GenNaturalPersonDriver
        public GenNaturalPersonDriverCE GenNaturalPersonDriverCEByNaturalPerson(GenNaturalPersonDriverCE obj)
        {
            GenNaturalPersonDriverCE npd = new GenNaturalPersonDriverCE();

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    npd = uow.GeneralRepository.GenNaturalPersonDriverCEByNaturalPerson(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return npd;
        }

        public List<GenPersonListCE> Person_List(int PrsID, string Search)
        {
            List<GenPersonListCE> dta = new List<GenPersonListCE>();
            using (IGeneralUoW uow = GetUoWInstance())
            {
                dta = uow.GeneralRepository.Person_List(PrsID, Search);
            }

            return dta;
        }


        #endregion

        #region email-telefono-direccion
        public int GenPersonTelephoneInsert(GenPersonTelephone obj, int usrCreate)
        {
            obj.UsrCreateID = usrCreate;
            obj.SecStatus = 1;

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.PpnID == 0)
                        uow.Add<GenPersonTelephone>(obj);
                    else
                        uow.Attach<GenPersonTelephone>(obj);

                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.InnerException?.GetBaseException() ?? ex;
                }
            }
            return obj.PpnID;
        }

        public int GenPersonEmailInsert(GenPersonEmail obj, int usrCreate)
        {
            obj.UsrCreateID = usrCreate;
            obj.SecStatus = 1;

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.PemID == 0)
                        uow.Add<GenPersonEmail>(obj);
                    else
                        uow.Attach<GenPersonEmail>(obj);

                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.InnerException?.GetBaseException() ?? ex;
                }
            }
            return obj.PemID;
        }
        #endregion
    }
}
