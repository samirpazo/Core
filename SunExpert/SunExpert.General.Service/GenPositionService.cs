using System;
using System.Collections.Generic;
using System.Data;
using SunExpert.General.Domain;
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

        #region Agregar observaciones a un cargo
        public GenPositionObservation GenPositionObservation_Save(GenPositionObservation obj)
        {
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.PsoID != 0)
                    {
                        uow.GeneralRepository.Attach<GenPositionObservation>(obj);
                    }
                    else
                    {
                        uow.GeneralRepository.Add<GenPositionObservation>(obj);
                    }
                    uow.SaveChangesTransaction();

                    return obj;
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }
        #endregion

        #region Listar observaciondes por puesto
        public List<GenPositionObservationCE> GenPositionObservation_L(GenPositionObservationFilter filter)
        {
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.GeneralRepository.GenPositionObservation_L(filter);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public List<GenPositionFunctionRecordCE> GenPositionObservation_L_R(GenPositionFunctionRecordCE filter)
        {
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.GeneralRepository.GenPositionObservation_L_R(filter);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public List<GenPositionReportRecordCE> GenPositionreport_L_R(GenPositionReportRecordCE filter)
        {
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.GeneralRepository.GenPositionreport_L_R(filter);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public List<GenPositionIndicatorRecordCE> GenPositionIndicator_L_R(GenPositionIndicatorRecordCE filter)
        {
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.GeneralRepository.GenPositionIndicator_L_R(filter);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public List<GenPositionProfileRecordCE> GenPositionProfile_L_R(GenPositionProfileRecordCE filter)
        {
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.GeneralRepository.GenPositionProfile_L_R(filter);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region GenPosition
        public List<GenLaborRegimeCE> GenLaborRegimeList()
        {

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.GeneralRepository.GenLaborRegimeList();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
        public DataTableAdapter GenPositionByPagination(DataTableRequest dt)
        {
            DataTableAdapter dta = new DataTableAdapter();

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.GeneralRepository.GenPositionByPagination(dt);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }
        public int GenPositionInsert(GenPosition pst, int usrCreate)
        {
            pst.UsrCreateID = usrCreate;

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    if (pst.PstID == 0)
                        uow.Add<GenPosition>(pst);
                    else uow.Attach<GenPosition>(pst);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }

            return pst.PstID;
        }
        public int GenPositionUpdate(GenPosition pst, int usrUpdate)
        {
            pst.UsrUpdateID = usrUpdate;

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Attach<GenPosition>(pst);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return pst.PstID;
        }
        public GenPositionCE GenPositionReport(GenPositionCE o)
        {
            GenPositionCE obj = new GenPositionCE();
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    obj = uow.GeneralRepository.GenPositionReport(o);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return obj;
        }
        public GenPositionCriticCE GenPositionByID(int PstID)
        {
            GenPositionCriticCE obj = new GenPositionCriticCE();
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    obj = uow.GeneralRepository.GenPositionByID(PstID);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return obj;
        }
        public GenPositionCE GenPositionRecord(int PstID)
        {
            GenPositionCE obj = new GenPositionCE();
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    obj = uow.GeneralRepository.GenPositionRecord(PstID);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return obj;
        }
        public List<GenPositionCE> GenPositionsOrganization(byte TypePosition)
        {
            List<GenPositionCE> obj = new List<GenPositionCE>();
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    obj = uow.GeneralRepository.GenPositionsOrganization(TypePosition);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return obj;
        }
        public GenPositionCE GenPositionParent(GenPositionCE obj)
        {
            GenPositionCE ob = new GenPositionCE();
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    ob = uow.GeneralRepository.GenPositionParent(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return ob;
        }
        public DataTable GenPositionsExport()
        {
            DataTable dt = new DataTable();
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    dt = uow.GeneralRepository.GenPositionsExport();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dt;
        }
        public List<GenPositionReportCE> GenPositionReports(GenPosition obj)
        {
            List<GenPositionReportCE> dta = new List<GenPositionReportCE>();
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.GeneralRepository.GenPositionReports(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }
        #endregion
        #region GenPositionFunctions
        public DataTableAdapter GenPositionFunctionByPagination(DataTableRequest dt)
        {
            DataTableAdapter dta = new DataTableAdapter();
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.GeneralRepository.GenPositionFunctionByPagination(dt);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }
        public List<GenPositionFunctionCE> GenPositionFunctionsPrincipal(GenPosition obj)
        {
            List<GenPositionFunctionCE> dta = new List<GenPositionFunctionCE>();
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.GeneralRepository.GenPositionFunctionsPrincipal(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }
        public int GenPositionFunctionInsert(GenPositionFunction pfn, int usrCreate)
        {
            pfn.UsrCreateID = usrCreate;

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    if (pfn.PfnID == 0)
                        uow.Add<GenPositionFunction>(pfn);
                    else uow.Attach<GenPositionFunction>(pfn);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }

            return pfn.PfnID;
        }
        public int GenPositionFunctionUpdate(GenPositionFunction pfn, int usrUpdate)
        {
            pfn.UsrUpdateID = usrUpdate;

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Attach<GenPositionFunction>(pfn);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return pfn.PfnID;
        }
        #endregion
        #region GenPositionProfiles
        public DataTableAdapter GenPositionProfileByPagination(DataTableRequest dt, GenPosition obj)
        {
            DataTableAdapter dta = new DataTableAdapter();
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.GeneralRepository.GenPositionFunctionByPagination(dt);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }
        public List<GenPositionProfileCE> GenPositionProfilesDetail(GenPosition obj, int group)
        {
            List<GenPositionProfileCE> dta = new List<GenPositionProfileCE>();
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.GeneralRepository.GenPositionProfilesDetail(obj, group);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }
        public int GenPositionProfileInsert(GenPositionProfile ppr, int usrCreate)
        {
            ppr.UsrCreateID = usrCreate;

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    if (ppr.PprID == 0)
                        uow.Add<GenPositionProfile>(ppr);
                    else uow.Attach<GenPositionProfile>(ppr);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.InnerException.GetBaseException();
                }
            }

            return ppr.PprID;
        }
        public int GenPositionProfileUpdate(GenPositionProfile ppr, int usrUpdate)
        {
            ppr.UsrUpdateID = usrUpdate;

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Attach<GenPositionProfile>(ppr);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return ppr.PprID;
        }
        #endregion
        #region GenPositionReport 
        public DataTableAdapter GenPositionReportByPagination(DataTableRequest dt, GenPosition obj)
        {
            DataTableAdapter dta = new DataTableAdapter();
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.GeneralRepository.GenPositionReportByPagination(dt, obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }
        public int GenPositionReportInsert(GenPositionReport rpp, int usrCreate)
        {
            rpp.UsrCreateID = usrCreate;

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    if (rpp.RppID == 0)
                        uow.Add<GenPositionReport>(rpp);
                    else uow.Attach<GenPositionReport>(rpp);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }

            return rpp.RppID;
        }
        public int GenPositionReportUpdate(GenPositionReport rpp, int usrUpdate)
        {
            rpp.UsrUpdateID = usrUpdate;

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Attach<GenPositionReport>(rpp);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return rpp.RppID;
        }
        #endregion
        #region GenPositionWorkingConditions
        public DataTableAdapter GenPositionWorkingConditionByPagination(DataTableRequest dt, GenPosition obj)
        {
            DataTableAdapter dta = new DataTableAdapter();
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.GeneralRepository.GenPositionWorkingConditionByPagination(dt, obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }
        public int GenPositionWorkingConditionInsert(GenPositionWorkingCondition pwc, int usrCreate)
        {
            pwc.UsrCreateID = usrCreate;

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    if (pwc.PwcID == 0)
                        uow.Add<GenPositionWorkingCondition>(pwc);
                    else uow.Attach<GenPositionWorkingCondition>(pwc);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.InnerException.GetBaseException();
                }
            }

            return pwc.PwcID;
        }
        public int GenPositionWorkingConditionUpdate(GenPositionWorkingCondition pwc, int usrUpdate)
        {
            pwc.UsrUpdateID = usrUpdate;

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Attach<GenPositionWorkingCondition>(pwc);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return pwc.PwcID;
        }
        #endregion
        #region GenPositionBackground
        public DataTableAdapter GenPositionBackgroundByPagination(DataTableRequest dt, GenPosition obj)
        {
            DataTableAdapter dta = new DataTableAdapter();
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.GeneralRepository.GenPositionBackgroundByPagination(dt, obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }
        public int GenPositionBackgroundSave(GenPositionBackground pwc, int usrCreate)
        {
            pwc.UsrCreateID = usrCreate;

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    if (pwc.PbgID == 0)
                        uow.Add<GenPositionBackground>(pwc);
                    else uow.Attach<GenPositionBackground>(pwc);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.InnerException.GetBaseException();
                }
            }

            return pwc.PbgID;
        }
        #endregion
        #region GenPositionIndicator
        public DataTableAdapter GenPositionIndicatorP(DataTableRequest dt)
        {
            DataTableAdapter dta = new DataTableAdapter();
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.GeneralRepository.GenPositionIndicatorP(dt);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }
        public int GenPositionIndicatorSave(GenPositionIndicator pwc)
        {
            //  pwc.UsrCreateID = usrCreate;

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    if (pwc.IndID == 0)
                        uow.Add<GenPositionIndicator>(pwc);
                    else uow.Attach<GenPositionIndicator>(pwc);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.InnerException.GetBaseException();
                }
            }

            return pwc.IndID;
        }
        #endregion

        #region Report
        public DataTable GenPositionsReportExport(GenPositionCE obj)
        {
            DataTable dt = new DataTable();
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    dt = uow.GeneralRepository.GenPositionsReportExport(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dt;
        }
        #endregion
        #region GenPosition_SaveMassive
        public DataTable GenPosition_SaveMassive(GenPositionCE obj)
        {
            DataTable dt = new DataTable();
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    dt = uow.GeneralRepository.GenPosition_SaveMassive(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dt;
        }
        #endregion

        #region getPositionProfile

        public GenPositionProfileAllCE GenPositionProfileCE_PO(int PstID)
        {
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.GeneralRepository.GenPositionProfileCE_PO(PstID);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        #region GenPosition_StructureDetailByPstID
        public GenPositionCE GenPosition_StructureDetailByPstID(int PstID)
        {
            GenPositionCE obj = new GenPositionCE();
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    obj = uow.GeneralRepository.GenPosition_StructureDetailByPstID(PstID);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return obj;
        }
        #endregion

        #region GenPosition_GetPositionDescriptionByPstID
        public GenPositionCE GenPosition_GetPositionDescriptionByPstID(int PstID)
        {
            GenPositionCE obj = new GenPositionCE();
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    obj = uow.GeneralRepository.GenPosition_GetPositionDescriptionByPstID(PstID);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return obj;
            #endregion
        }

        #region GenPosition_PrintPackage
        public GenPositionPrintPackageCE GenPosition_PrintPackage(int ReqID, int PstID, string printType)
        {
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.GeneralRepository.GenPosition_PrintPackage(ReqID, PstID, printType);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion
    }
}
