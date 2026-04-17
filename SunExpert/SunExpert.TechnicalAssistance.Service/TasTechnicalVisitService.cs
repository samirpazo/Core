using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.Domain.Customize;
using SunExpert.TechnicalAssistance.Domain.Entity;
using SunExpert.TechnicalAssistance.RepositoryInterface;
using System;
using System.Collections.Generic;

namespace SunExpert.TechnicalAssistance.Service
{
    public partial class TechnicalAssistanceService
    {
        public DataTableAdapter TasTechnicalVisit_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasTechnicalVisit_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }

        public List<TasTechnicalVisitListEventCE> TasTechnicalVisit_LE(DataTableRequest dr)
        {
            try
            {
                List<TasTechnicalVisitListEventCE> list = new List<TasTechnicalVisitListEventCE>();
                using (ITechnicalAssistanceUoW uow = GetUoWInstance())
                {
                    list = uow.TechnicalAssistanceRepository.TasTechnicalVisit_LE(dr);
                    return list;
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw ex;
            }
        }
        
        public DataTableAdapter TasVisitSuppliesNotAllowed_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasVisitSuppliesNotAllowed_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        public void TasTechnicalVisit_Save(TasTechnicalVisit obj)
        {
            //TasTechnicalVisit agf = new TasTechnicalVisit();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.BeginTransaction();

                    if (obj.TvID != 0)
                    {
                        if (obj.DetailsMaterial != null)
                        {
                            uow.TechnicalAssistanceRepository.Attach<TasVisitArticle>(obj.DetailsMaterial);
                        }

                        uow.TechnicalAssistanceRepository.Attach<TasTechnicalVisit>(obj);
                    }
                    else uow.TechnicalAssistanceRepository.Add<TasTechnicalVisit>(obj);
                    uow.SaveChanges();
                    uow.Commit();
                }
                catch (Exception ex)
                {
                    uow.Rollback();
                    throw ex.GetBaseException();
                }
            }
        }
        public List<TasVisitArticleCE> TasMaterialV(int TvID)
        {
            List<TasVisitArticleCE> tm = new List<TasVisitArticleCE>();
            using (ITechnicalAssistanceUoW ouw = GetUoWInstance())
            {
                tm = ouw.TechnicalAssistanceRepository.TasMaterialV(TvID);
            }
            return tm;
        }
        public List<TasQueryLoteCE> TasQueryLoteV(int FarmLot)
        {
            List<TasQueryLoteCE> tm = new List<TasQueryLoteCE>();
            using (ITechnicalAssistanceUoW ouw = GetUoWInstance())
            {
                tm = ouw.TechnicalAssistanceRepository.TasQueryLoteV(FarmLot);
            }
            return tm;
        }

        public List<TasGenPersonAdressQueryCE> TasGenPersonAdressQuery(int NtpID)
        {
            List<TasGenPersonAdressQueryCE> tm = new List<TasGenPersonAdressQueryCE>();
            using (ITechnicalAssistanceUoW ouw = GetUoWInstance())
            {
                tm = ouw.TechnicalAssistanceRepository.TasGenPersonAdressQuery(NtpID);
            }
            return tm;
        }

        public List<TasListSuppliesNAllowXVisitCE> TasListSuppliesNAllowXVisit_List(int tvID)
        {
            List<TasListSuppliesNAllowXVisitCE> tm = new List<TasListSuppliesNAllowXVisitCE>();
            using (ITechnicalAssistanceUoW ouw = GetUoWInstance())
            {
                tm = ouw.TechnicalAssistanceRepository.TasListSuppliesNAllowXVisit_List(tvID);
            }
            return tm;
        }
        
        public void TasTechnicalVisit_SaveCascade(TasTechnicalVisit obj)
        {
            // Guarda el TasTechnicalVisit y todas las entidades hijas dentro de la misma transacción (UoW)
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.BeginTransaction();

                    // --- Guardar o adjuntar el TechnicalVisit sin sus hijos ---
                    var visits = obj.TasVisits;
                    obj.TasVisits = null; // evitar que EF intente insertar/adjuntar hijos al Attach del padre

                    if (obj.TvID != 0)
                    {
                        if (obj.DetailsMaterial != null)
                        {
                            uow.TechnicalAssistanceRepository.Attach<TasVisitArticle>(obj.DetailsMaterial);
                        }

                        uow.TechnicalAssistanceRepository.Attach<TasTechnicalVisit>(obj);
                    }
                    else
                    {
                        uow.TechnicalAssistanceRepository.Add<TasTechnicalVisit>(obj);
                        uow.SaveChanges(); // obtener TvID si es nuevo
                    }

                    // Restaurar lista de visitas para procesarlas
                    obj.TasVisits = visits;

                    // Ahora procesamos las visitas relacionadas
                    if (obj.TasVisits != null && obj.TasVisits.Count > 0)
                    {
                        foreach (var visit in obj.TasVisits)
                        {
                            // Asegurar FK al TechnicalVisit padre
                            visit.TvID = obj.TvID;

                            // Desconectar hijos antes de Attach para visitas existentes
                            var apps = visit.TasVisitPerformedApplications;
                            var phenos = visit.TasVisitStagePhenologicals;
                            var phytos = visit.TasVisitPhytosanitaryEvaluations;
                            var actCults = visit.TasVisitActivityCulturals;
                            var perfActs = visit.TasVisitPerformedActivities;
                            var instEvals = visit.TasVisitInstallationEvaluations;
                            var rchHeads = visit.TasVisitRecomendationHead;
                            var rchObs = visit.TasVisitRecomendationObs;

                            visit.TasVisitPerformedApplications = null;
                            visit.TasVisitStagePhenologicals = null;
                            visit.TasVisitPhytosanitaryEvaluations = null;
                            visit.TasVisitActivityCulturals = null;
                            visit.TasVisitPerformedActivities = null;
                            visit.TasVisitInstallationEvaluations = null;
                            visit.TasVisitRecomendationHead = null;
                            visit.TasVisitRecomendationObs = null;

                            // Guardar o adjuntar la visita para obtener VstID si es nueva
                            if (visit.VstID == 0)
                            {
                                uow.TechnicalAssistanceRepository.Add<TasVisit>(visit);
                                uow.SaveChanges(); // obtener VstID
                            }
                            else
                            {
                                uow.TechnicalAssistanceRepository.Attach<TasVisit>(visit);
                            }

                            // Restaurar colecciones para procesarlas explícitamente
                            //visit.TasVisitPerformedApplications = apps;

                            // --- Aplicaciones realizadas (y sus productos) ---
                            if (apps != null && apps.Count > 0)
                            {
                                foreach (var app in apps)
                                {
                                    app.VstID = visit.VstID;
                                    app.TasVisit = null;

                                    var prodList = app.TasVisitProductApplications;
                                    app.TasVisitProductApplications = null; // desconectar productos antes de attach

                                    //var prodList = app.TasVisitProductApplications;
                                    //app.TasVisitProductApplications = null; // desconectar productos antes de attach

                                    if (app.PapID == 0)
                                    {
                                        uow.TechnicalAssistanceRepository.Add(app);
                                        uow.SaveChanges(); // obtener PapID
                                    }
                                    else
                                    {
                                        uow.TechnicalAssistanceRepository.Attach(app);
                                    }

                                    // procesar productos
                                    app.TasVisitProductApplications = prodList;
                                    if (app.TasVisitProductApplications != null && app.TasVisitProductApplications.Count > 0)
                                    {
                                        foreach (var prod in app.TasVisitProductApplications)
                                        {
                                            prod.PapID = app.PapID;
                                            if (prod.PpaID == 0)
                                                uow.TechnicalAssistanceRepository.Add(prod);
                                            else
                                                uow.TechnicalAssistanceRepository.Attach(prod);
                                        }
                                        uow.SaveChanges();
                                    }
                                }
                            }

                            //visit.TasVisitPerformedApplications = null;
                            //visit.TasVisitStagePhenologicals = phenos;

                            // --- Fenológicos ---
                            if (phenos != null && phenos.Count > 0)
                            {
                                foreach (var ph in phenos)
                                {
                                    ph.VstID = visit.VstID;
                                    ph.TasVisit = null;
                                    if (ph.StpID == 0)
                                        uow.TechnicalAssistanceRepository.Add(ph);
                                    else
                                        uow.TechnicalAssistanceRepository.Attach(ph);
                                }
                                uow.SaveChanges();
                            }

                            //visit.TasVisitStagePhenologicals = null;
                            //visit.TasVisitPhytosanitaryEvaluations = phytos;

                            // --- Evaluaciones fitosanitarias ---
                            if (phytos != null && phytos.Count > 0)
                            {
                                foreach (var phy in phytos)
                                {
                                    phy.VstID = visit.VstID;
                                    phy.TasVisit = null;
                                    if (phy.PheID == 0)
                                        uow.TechnicalAssistanceRepository.Add(phy);
                                    else
                                        uow.TechnicalAssistanceRepository.Attach(phy);
                                }
                                uow.SaveChanges();
                            }

                            //visit.TasVisitPhytosanitaryEvaluations = null;
                            //visit.TasVisitActivityCulturals = actCults;

                            // --- Actividades culturales ---
                            if (actCults != null && actCults.Count > 0)
                            {
                                foreach (var ac in actCults)
                                {
                                    ac.VstID = visit.VstID;
                                    ac.TasVisit = null;
                                    if (ac.AcuID == 0)
                                        uow.TechnicalAssistanceRepository.Add(ac);
                                    else
                                        uow.TechnicalAssistanceRepository.Attach(ac);
                                }
                                uow.SaveChanges();
                            }

                            //visit.TasVisitActivityCulturals = null;
                            //visit.TasVisitPerformedActivities = perfActs;

                            // --- Actividades realizadas ---
                            if (perfActs != null && perfActs.Count > 0)
                            {
                                foreach (var pac in perfActs)
                                {
                                    pac.VstID = visit.VstID;
                                    pac.TasVisit = null;
                                    if (pac.PacID == 0)
                                        uow.TechnicalAssistanceRepository.Add(pac);
                                    else
                                        uow.TechnicalAssistanceRepository.Attach(pac);
                                }
                                uow.SaveChanges();
                            }

                            //visit.TasVisitPerformedActivities = null;
                            //visit.TasVisitInstallationEvaluations = instEvals;

                            // --- Evaluaciones de instalación ---
                            if (instEvals != null && instEvals.Count > 0)
                            {
                                foreach (var ine in instEvals)
                                {
                                    ine.VstID = visit.VstID;
                                    ine.TasVisit = null;
                                    if (ine.IneID == 0)
                                        uow.TechnicalAssistanceRepository.Add(ine);
                                    else
                                        uow.TechnicalAssistanceRepository.Attach(ine);
                                }
                                uow.SaveChanges();
                            }

                            //visit.TasVisitInstallationEvaluations = null;
                            //visit.TasVisitRecomendationHead = rchHeads;

                            // --- Recomendaciones (cabeza y sus recomendaciones) ---
                            if (rchHeads != null && rchHeads.Count > 0)
                            {
                                foreach (var rch in rchHeads)
                                {
                                    rch.VstID = visit.VstID;
                                    rch.TasVisit = null;

                                    var recs = rch.TasVisitRecomendations;
                                    rch.TasVisitRecomendations = null;

                                    //var recs = rch.TasVisitRecomendations;
                                    //rch.TasVisitRecomendations = null;

                                    if (rch.RchID == 0)
                                    {
                                        uow.TechnicalAssistanceRepository.Add(rch);
                                        uow.SaveChanges(); // obtener RchID
                                    }
                                    else
                                    {
                                        uow.TechnicalAssistanceRepository.Attach(rch);
                                    }

                                    rch.TasVisitRecomendations = recs;
                                    if (rch.TasVisitRecomendations != null && rch.TasVisitRecomendations.Count > 0)
                                    {
                                        foreach (var rec in rch.TasVisitRecomendations)
                                        {
                                            rec.RchID = rch.RchID;
                                            if (rec.RcmID == 0)
                                                uow.TechnicalAssistanceRepository.Add(rec);
                                            else
                                                uow.TechnicalAssistanceRepository.Attach(rec);
                                        }
                                        uow.SaveChanges();
                                    }
                                }
                            }

                            //visit.TasVisitRecomendationHead = null;
                            //visit.TasVisitRecomendationObs = rchObs;

                            // --- Observaciones de recomendación ---
                            if (rchObs != null && rchObs.Count > 0)
                            {
                                foreach (var rob in rchObs)
                                {
                                    rob.VstID = visit.VstID;
                                    rob.TasVisit = null;
                                    if (rob.RobID == 0)
                                        uow.TechnicalAssistanceRepository.Add(rob);
                                    else
                                        uow.TechnicalAssistanceRepository.Attach(rob);
                                }
                                uow.SaveChanges();
                            }
                        } // foreach visit
                    } // if TasVisits

                    // Guardar todo lo restante y finalizar
                    uow.SaveChanges();
                    uow.Commit();
                }
                catch (Exception ex)
                {
                    uow.Rollback();
                    throw ex.GetBaseException();
                }
            }
        }
    }
}

