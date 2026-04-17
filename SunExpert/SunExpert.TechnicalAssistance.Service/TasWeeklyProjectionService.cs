using SunExpert.General.RepositoryInterface;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.Domain.Customize;
using SunExpert.TechnicalAssistance.RepositoryInterface;
using System;
using System.Collections.Generic;
using System.Data;

namespace SunExpert.TechnicalAssistance.Service
{
    public partial class TechnicalAssistanceService
    {
        public DataTableAdapter TasWeeklyProjection_P(DataTableRequest dr)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasWeeklyProjection_P(dr);
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            }
            return list;
        }

        public TasWeeklyProjection TasWeeklyProjection_Save(TasWeeklyProjection obj)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.WptID != 0)
                    {
                        uow.TechnicalAssistanceRepository.Attach<TasWeeklyProjection>(obj);
                    }
                    else
                    {
                        uow.TechnicalAssistanceRepository.Add<TasWeeklyProjection>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }

                return obj;
            }
        }
        public List<TasWeeklyProjectionCE> TasWeeklyProjection_RealVsExpected(int? CmaID = null, int? FltID = null, int? Year = null)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                
                try
                {
                    return uow.TechnicalAssistanceRepository.TasWeeklyProjection_RealVsExpected(CmaID, FltID, Year);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        public TasAsignmentSuperviceForemanCE FilterSupervice_List(string DocumentNumber)
        {
            TasAsignmentSuperviceForemanCE dta = new TasAsignmentSuperviceForemanCE();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                dta = uow.TechnicalAssistanceRepository.FilterSupervice_List(DocumentNumber);
            }

            return dta;
        }


        public List<TasWeeklyProjection> TasWeeklyProjection_SaveList(List<TasWeeklyProjection> list)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    foreach (var obj in list)
                    {   
                            uow.TechnicalAssistanceRepository.Add<TasWeeklyProjection>(obj);
                    }

                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw; // mejor usar solo throw para mantener stack trace
                }

                return list; // devuelve la lista completa
            }
        }

        public DataTable TasWeeklyProjectionReportExcel(DataTableRequest dtr)
        {
            DataTable dt = new DataTable();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    dt = uow.TechnicalAssistanceRepository.TasWeeklyProjectionReportExcel(dtr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dt;
        }



        public TasWeeklyProjectionLoteCampaignCE TasWeeklyProjection_LoteCampaign(int FltID, int CmaID)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {

                try
                {
                    return uow.TechnicalAssistanceRepository.TasWeeklyProjection_LoteCampaign(FltID, CmaID);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
       

    }
}
