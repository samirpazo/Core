using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.Domain.Customize;
using SunExpert.TechnicalAssistance.Domain.Customize.TasVisit;
using SunExpert.TechnicalAssistance.Domain.Entity;
using SunExpert.TechnicalAssistance.Domain.Entity.Visit;
using SunExpert.TechnicalAssistance.RepositoryInterface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace SunExpert.TechnicalAssistance.Service
{
    public partial class TechnicalAssistanceService
    {
        public DataTableAdapter TasVisitsToProducers_P(DataTableRequest dt)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.TechnicalAssistanceRepository.TasVisitsToProducers_P(dt);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }

        //public TasVisitsToProducers TasVisitsToProducers_save(TasVisitsToProducers obj)
        //{
        //    using (ITechnicalAssistanceUoW uow = GetUoWInstance())
        //    {
        //        try
        //        {
        //            if (obj.VtpID != 0)
        //            {
        //                uow.TechnicalAssistanceRepository.Attach<TasVisitsToProducers>(obj);
        //            }
        //            else
        //            {
        //                uow.TechnicalAssistanceRepository.Add<TasVisitsToProducers>(obj);
        //            }
        //            uow.SaveChangesTransaction();
        //        }
        //        catch (Exception ex)
        //        {
        //            LogHelper.Log(LogTarget.File, ex);
        //            throw ex;
        //        }

        //        return obj;
        //    }
        //}

        public TasVisitsToProducers TasVisitsToProducers_save(TasVisitsToProducers obj)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.VtpID != 0)
                    {
                        // Guardar hijos en variables temporales
                        var negotiationCompanies = obj.TasNegotiationCompanies;
                        var sunshineAdvantages = obj.TasSunshineAdvantages;
                        var opportunities = obj.TasOpportunitiesForImprovement;

                        // Desconectar hijos para que EF no intente relacionarlos en Attach
                        obj.TasNegotiationCompanies = null;
                        obj.TasSunshineAdvantages = null;
                        obj.TasOpportunitiesForImprovement = null;

                        // Attach una sola vez el padre
                        uow.TechnicalAssistanceRepository.Attach(obj);

                        // --- Negotiation Companies ---
                        if (negotiationCompanies != null)
                        {
                            foreach (var item in negotiationCompanies)
                            {
                                item.VtpID = obj.VtpID; // 🔑 Forzar FK

                                if (item.NcsID != 0)
                                    uow.TechnicalAssistanceRepository.Attach(item);
                                else
                                    uow.TechnicalAssistanceRepository.Add(item);
                            }
                        }

                        // --- Sunshine Advantages ---
                        if (sunshineAdvantages != null)
                        {
                            foreach (var item in sunshineAdvantages)
                            {
                                item.VtpID = obj.VtpID; // 🔑 Forzar FK

                                if (item.SasID != 0)
                                    uow.TechnicalAssistanceRepository.Attach(item);
                                else
                                    uow.TechnicalAssistanceRepository.Add(item);
                            }
                        }

                        // --- Opportunities for Improvement ---
                        if (opportunities != null)
                        {
                            foreach (var item in opportunities)
                            {
                                item.VtpID = obj.VtpID; // 🔑 Forzar FK

                                if (item.OftID != 0)
                                    uow.TechnicalAssistanceRepository.Attach(item);
                                else
                                    uow.TechnicalAssistanceRepository.Add(item);
                            }
                        }
                    }
                    else
                    {
                        uow.TechnicalAssistanceRepository.Add<TasVisitsToProducers>(obj);
                    }

                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw;
                }

                return obj;
            }
        }
    }
}
