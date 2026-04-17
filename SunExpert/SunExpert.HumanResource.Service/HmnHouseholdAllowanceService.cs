using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.RepositoryInterface;
using System;
using System.Data;

namespace SunExpert.HumanResource.Service
{
    public partial class HumanResourceService
    {
        #region HmnHouseholdAllowance
        public DataTableAdapter HmnHouseholdAllowanceByPagination(DataTableRequest dtr, int parameter)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.HumanResourceRepository.HmnHouseholdAllowanceByPagination(dtr, parameter);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        public HmnHouseHoldAllowanceCE HmnHouseHoldAllowanceCERecord(HmnHouseHoldAllowanceCE obj)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    obj = uow.HumanResourceRepository.HmnHouseHoldAllowanceCERecord(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return obj;
        }
        public HmnHouseholdAllowance HmnHouseholdAllowanceInsert(HmnHouseholdAllowance had, int usrCreate)
        {
            had.UsrCreateID = usrCreate;

            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Add<HmnHouseholdAllowance>(had);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }

            return had;
        }
        public HmnHouseholdAllowance HmnHouseholdAllowanceUpdate(HmnHouseholdAllowance had, int usrUpdate)
        {
            had.UsrUpdateID = usrUpdate;

            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Attach<HmnHouseholdAllowance>(had);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return had;
        }

        #endregion
        #region HmnHouseholdAllowanceDetail
        public DataTableAdapter HmnHouseholdAllowanceDetailByPagination(DataTableRequest dt, HmnHouseHoldAllowanceDetailCE had)
        {
            DataTableAdapter dta = new DataTableAdapter();
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.HumanResourceRepository.HmnHouseHoldAllowanceDetailByPagination(dt, had);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }
        public HmnHouseholdAllowanceDetail HmnHouseholdAllowanceDetailInsert(HmnHouseholdAllowanceDetail had, int usrCreate)
        {
            had.UsrCreateID = usrCreate;

            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Add<HmnHouseholdAllowanceDetail>(had);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.InnerException.GetBaseException();
                }
            }

            return had;
        }
        public HmnHouseholdAllowanceDetail HmnHouseholdAllowanceDetailUpdate(HmnHouseholdAllowanceDetail had, int usrUpdate)
        {
            had.UsrUpdateID = usrUpdate;

            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Attach<HmnHouseholdAllowanceDetail>(had);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return had;
        }

        #endregion
        #region HouseHoldAllowanceDocument
        public HmnHouseholdAllowanceDocument HmnHouseholdAllowanceDocumentSave(HmnHouseholdAllowanceDocument had, int usrUpdate)
        {
            had.UsrUpdateID = usrUpdate;

            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (had.HdcID != 0)
                        uow.Attach<HmnHouseholdAllowanceDocument>(had);
                    else uow.Add<HmnHouseholdAllowanceDocument>(had);

                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return had;
        }
        public DataTableAdapter HmnHouseholdAllowanceDocumentByPagination(DataTableRequest dtr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.HumanResourceRepository.HmnHouseholdAllowanceDocumentByPagination(dtr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        #endregion

        #region Report
        public DataTable HmnHouseholdAllowanceReportReceive(HmnHouseholdAllowance obj)
        {
            DataTable dt = new DataTable();
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    dt = uow.HumanResourceRepository.HmnHouseholdAllowanceReportReceive(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dt;
        }
        public DataTable HmnHouseholdAllowanceReport18Years(HmnHouseholdAllowance obj)
        {

            DataTable dt = new DataTable();
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    dt = uow.HumanResourceRepository.HmnHouseholdAllowanceReport18Years(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dt;
        }
        public DataTable HmnHouseHoldAllowanceReport_Only18Years()
        {

            DataTable dt = new DataTable();
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    dt = uow.HumanResourceRepository.HmnHouseHoldAllowanceReport_Only18Years();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dt;
        }
        public DataTable HmnHouseholdAllowanceReportChild(HmnHouseholdAllowance obj)
        {
            DataTable dt = new DataTable();
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    dt = uow.HumanResourceRepository.HmnHouseholdAllowanceReportChild(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dt;
        }
        #endregion

    }
}
