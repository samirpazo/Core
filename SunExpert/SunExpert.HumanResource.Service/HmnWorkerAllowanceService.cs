using System;
using System.Data;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.RepositoryInterface;
using SunExpert.Security.Domain;

namespace SunExpert.HumanResource.Service
{
    public partial class HumanResourceService
    {
        public DataTableAdapter HmnWorkerAllowanceByPagination(DataTableRequest dtr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.HumanResourceRepository.HmnWorkerAllowanceByPagination(dtr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        public HmnWorkerAllowanceCE HmnWorkerAllowanceCERecord(HmnWorkerAllowanceCE obj)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    obj = uow.HumanResourceRepository.HmnWorkerAllowanceCERecord(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return obj;
        }
        public HmnWorkerAllowance HmnWorkerAllowanceInsert(HmnWorkerAllowance wac, int usrCreate)
        {
            wac.UsrCreateID = usrCreate;

            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Add<HmnWorkerAllowance>(wac);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }

            return wac;
        }
        public HmnWorkerAllowance HmnWorkerAllowanceUpdate(HmnWorkerAllowance wac, int usrUpdate)
        {
            wac.UsrUpdateID = usrUpdate;

            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Attach<HmnWorkerAllowance>(wac);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return wac;
        }
        public DataTable HmnWorkerAllowanceReportReceive(HmnWorkerAllowanceCE obj)
        {
            DataTable dt = new DataTable();
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    dt = uow.HumanResourceRepository.HmnWorkerAllowanceReportReceive(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dt;
        }
        public HmnWorkerAllowanceCE HmnWorkerAllowanceCE_Document(string PrsDocumentNumber, int UsrID, string Date, byte TypeIncident)
        {
            HmnWorkerAllowanceCE dta = new HmnWorkerAllowanceCE();

            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.HumanResourceRepository.HmnWorkerAllowanceCE_Document(PrsDocumentNumber, UsrID, Date, TypeIncident);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }

        #region MedicRest
        public HmnMedicRest HmnMedicRestInsert(HmnMedicRest mdr, int usrCreate)
        {
            mdr.UsrCreateID = usrCreate;

            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Add<HmnMedicRest>(mdr);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }

            return mdr;
        }
        public HmnMedicRest HmnMedicRestUpdate(HmnMedicRest mdr, int usrUpdate)
        {
            mdr.UsrUpdateID = usrUpdate;

            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Attach<HmnMedicRest>(mdr);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return mdr;
        }
        #endregion
        public SecOption HmnWorkerAllowanceCE_VerificationOption(SecOption obj, int requestID)
        {
            SecOption dta = new SecOption();

            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.HumanResourceRepository.HmnWorkerAllowanceCE_VerificationOption(obj, requestID);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }
    }
}
