
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.Domain.Customize;
using SunExpert.TechnicalAssistance.Domain.Entity;
using SunExpert.TechnicalAssistance.RepositoryInterface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace SunExpert.TechnicalAssistance.Service

{
    public partial class TechnicalAssistanceService
    {
        public DataTableAdapter TasHarvestSchedule_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (ITechnicalAssistanceUoW ouw = GetUoWInstance())
            {
                list = ouw.TechnicalAssistanceRepository.TasHarvestSchedule_P(dr);
            }
            return list;
        }
        public void TasHarvestSchedule_Save(TasHarvestSchedule obj)
        {
            using (ITechnicalAssistanceUoW ouw = GetUoWInstance())
            {
                try
                {

                    // AGREGAR LOIS IDS AL EDITAR PERO AGREGAR NUEVOS
                    ouw.BeginTransaction();
                    if (obj.HvsID != 0)
                    {

                        if (obj.HvsID != 0 && obj.SecStatus != 0)
                        {


                            var listForemanEdit = obj.DetailsGenForeman.Where(x => x.GfrID > 0).ToList();
                            var listForemanNew = obj.DetailsGenForeman.Where(x => x.GfrID == 0 || x.GfrID == null).ToList();


                            for (int i = 0; i < listForemanEdit.Count; i++)
                            {
                                List<TasHarvestScheduleMaterial> listEdit = listForemanEdit[i].DetailsMaterial.Where(x => x.GfrID > 0).ToList();
                                List<TasHarvestScheduleMaterial> listNew = listForemanEdit[i].DetailsMaterial.Where(x => x.GfrID == 0 || x.GfrID == null).ToList();


                                for (int j = 0; j < listNew.Count; j++)
                                {
                                    listNew[j].GfrID = listForemanEdit[i].GfrID;
                                    listNew[j].SecStatus = 1;
                                }

                                ouw.TechnicalAssistanceRepository.Attach<TasHarvestScheduleMaterial>(listEdit);
                                ouw.TechnicalAssistanceRepository.Add<TasHarvestScheduleMaterial>(listNew);
                                listForemanEdit[i].DetailsMaterial = null;
                                listForemanEdit[i].HvsID = obj.HvsID;
                            }

                            for (int i = 0; i < listForemanNew.Count; i++)
                            {
                                listForemanNew[i].HvsID = obj.HvsID;
                                for (int j = 0; j < listForemanNew[i].DetailsMaterial.Count; j++)
                                {
                                    listForemanNew[i].DetailsMaterial[j].GfrID = listForemanNew[i].GfrID;
                                }
                            }
                            //DIFICIL
                            ouw.TechnicalAssistanceRepository.Attach<TasHarvestScheduleForeman>(listForemanEdit);
                            ouw.TechnicalAssistanceRepository.Add<TasHarvestScheduleForeman>(listForemanNew);

                            var listTransportEdit = obj.DetailsTransport.Where(x => x.TptId > 0).ToList();
                            var listTransportNew = obj.DetailsTransport.Where(x => x.TptId == 0 || x.TptId == null).ToList();

                            for (int i = 0; i < listTransportNew.Count; i++)
                            {
                                listTransportNew[i].HvsID = obj.HvsID;
                            }
                            ouw.TechnicalAssistanceRepository.Attach<TasTransport>(listTransportEdit);
                            ouw.TechnicalAssistanceRepository.Add<TasTransport>(listTransportNew);

                            obj.DetailsTransport = null;
                            obj.DetailsGenForeman = null;

                            ouw.TechnicalAssistanceRepository.Attach<TasHarvestSchedule>(obj);
                        }

                        if (obj.HvsID != 0 && obj.SecStatus == 0)
                        {
                            ouw.TechnicalAssistanceRepository.Attach<TasHarvestSchedule>(obj);
                        }



                    }
                    else
                    {
                        ouw.TechnicalAssistanceRepository.Add<TasHarvestSchedule>(obj);
                    }
                    ouw.SaveChanges();
                    ouw.Commit();
                }
                catch (Exception ex)
                {
                    ouw.Rollback();
                    throw ex.GetBaseException();
                }
            }
        }


        #region HarvestShedule - Listar Vehiculos segun configuracion
        public List<TasTransportCE> Transport_List()
        {
            List<TasTransportCE> dta = new List<TasTransportCE>();
            using (ITechnicalAssistanceUoW ouw = GetUoWInstance())
            {
                dta = ouw.TechnicalAssistanceRepository.Transport_List();
            }
            return dta;
        }

        #endregion

        public List<TasTransportCE> TasTransportS(int HvsID)
        {
            List<TasTransportCE> tt = new List<TasTransportCE>();
            using (ITechnicalAssistanceUoW ouw = GetUoWInstance())
            {
                tt = ouw.TechnicalAssistanceRepository.TasTransportS(HvsID);
            }
            return tt;
        }

        public List<TasMaterialCE> TasMaterialS(int GfrID)
        {
            List<TasMaterialCE> tm = new List<TasMaterialCE>();
            using (ITechnicalAssistanceUoW ouw = GetUoWInstance())
            {
                tm = ouw.TechnicalAssistanceRepository.TasMaterialS(GfrID);
            }
            return tm;
        }

        public List<TasGenForemanCE> TasGenForemanS(int HvsID)
        {
            List<TasGenForemanCE> tgf = new List<TasGenForemanCE>();
            using (ITechnicalAssistanceUoW ouw = GetUoWInstance())
            {
                tgf = ouw.TechnicalAssistanceRepository.TasGenForemanS(HvsID);
            }
            return tgf;
        }

        public List<TasProducerCE> Producer_List(int FagID, string search)
        {
            List<TasProducerCE> dta = new List<TasProducerCE>();
            using (ITechnicalAssistanceUoW ouw = GetUoWInstance())
            {
                dta = ouw.TechnicalAssistanceRepository.Producer_List(FagID, search);
            }
            return dta;
        }
        public List<TasAgriculturalFarmCE> AgriculturalFarm_List(int PrdID, string Search)
        {
            List<TasAgriculturalFarmCE> dta = new List<TasAgriculturalFarmCE>();
            using (ITechnicalAssistanceUoW ouw = GetUoWInstance())
            {
                dta = ouw.TechnicalAssistanceRepository.AgriculturalFarm_List(PrdID, Search);
            }
            return dta;
        }
        public List<TasFarmLotCE> FarmLot_List(int PrdID, int FagID, int indicador, string Search, int FkFltID)
        {
            List<TasFarmLotCE> dta = new List<TasFarmLotCE>();
            using (ITechnicalAssistanceUoW ouw = GetUoWInstance())
            {
                dta = ouw.TechnicalAssistanceRepository.FarmLot_List(PrdID, FagID, indicador, Search, FkFltID);
            }
            return dta;
        }
        
        public List<TasFarmLotCE> FarmLot_ListByZone(int? zonId, bool includeSublots, string search)
        {
            List<TasFarmLotCE> dta = new List<TasFarmLotCE>();
            using (ITechnicalAssistanceUoW ouw = GetUoWInstance())
            {
                dta = ouw.TechnicalAssistanceRepository.FarmLot_ListByZone(zonId, includeSublots, search);
            }
            return dta;
        }

        public List<TasVarietyCE> Variety_List(int? TypeCultive, string Search)
        {
            List<TasVarietyCE> dta = new List<TasVarietyCE>();
            using (ITechnicalAssistanceUoW ouw = GetUoWInstance())
            {
                dta = ouw.TechnicalAssistanceRepository.Variety_List(TypeCultive, Search);
            }
            return dta;
        }

        public void UploadFileName(int? HvsID, string HvsAttach, int requestID)
        {

            using (ITechnicalAssistanceUoW ouw = GetUoWInstance())
            {
                ouw.TechnicalAssistanceRepository.UploadFileName(HvsID, HvsAttach, requestID);
            }

        }

        #region Validation Assignement Driver  - Vehicle 
        public string TasAssistementDriverVehicle_V(TasAssistementDriverVehicleFilter obj, int xFlag)
        {
            using (ITechnicalAssistanceUoW ouw = GetUoWInstance())
            {
                string result = ouw.TechnicalAssistanceRepository.TasAssistementDriverVehicle_V(obj, xFlag);
                return result;
            }
        }

        #endregion



        #region Asignement Driver Vehicle - Save
        public TasAssistementDriverVehicle AssistementDriverVehicle_Save(TasAssistementDriverVehicle obj)
        {
            try
            {
                using (ITechnicalAssistanceUoW ouw = GetUoWInstance())
                {
                    if (obj.AdvID == 0)
                    {
                        ouw.TechnicalAssistanceRepository.Add<TasAssistementDriverVehicle>(obj);

                    }
                    else
                    {
                        ouw.TechnicalAssistanceRepository.Attach<TasAssistementDriverVehicle>(obj);

                    }
                    ouw.SaveChangesTransaction();
                    return obj;

                }
            }
            catch (Exception ex)
            {
                //LogHelper.Log(LogTarget.File, ex);
                throw ex;
            }

        }

        #endregion
        public void TasAsignmentSuperviceForema_Save(List<TasAsignmentSuperviceForeman> obj)
        {
            var valor = obj.First();
            using (ITechnicalAssistanceUoW ouw = GetUoWInstance())
            {
                try
                {
                    //ouw.BeginTransaction();
                    if (valor.AsfID != 0)
                    {
                        //obj.DetailSuperviceForeman = null;
                        ouw.TechnicalAssistanceRepository.Attach<TasAsignmentSuperviceForeman>(obj);
                        //  ouw.TechnicalAssistanceRepository.Attach<TasAsignmentSuperviceForemanDetail>(obj.DetailSuperviceForeman);
                        // ouw.SaveChanges();
                    }
                    else
                    {
                        ouw.TechnicalAssistanceRepository.Add<TasAsignmentSuperviceForeman>(obj);
                    }

                    //ouw.TechnicalAssistanceRepository.Add<TasAsignmentSuperviceForemanDetail>(obj.DetailSuperviceForeman);
                    ouw.SaveChangesTransaction();
                    //ouw.Commit();                   


                    //ouw.Commit();
                }
                catch (Exception ex)
                {
                    // ouw.Rollback();
                    throw ex.GetBaseException();
                }
            }
        }
        public List<TasAsignmentSuperviceForemanCE> Supervice_List(int SpvID, string Search)
        {
            List<TasAsignmentSuperviceForemanCE> dta = new List<TasAsignmentSuperviceForemanCE>();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                dta = uow.TechnicalAssistanceRepository.Supervice_List(SpvID, Search);
            }

            return dta;
        }
        public DataTableAdapter TasAsignmentSuperviceForeman_P(DataTableRequest dr)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasAsignmentSuperviceForeman_P(dr);
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            }
            return list;
        }
        public List<TasAsignmentSuperviceForemanDetailCE> Foreman_list(int FrmId, string Search)
        {
            List<TasAsignmentSuperviceForemanDetailCE> dta = new List<TasAsignmentSuperviceForemanDetailCE>();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                dta = uow.TechnicalAssistanceRepository.Foreman_list(FrmId, Search);
            }
            return dta;
        }
        public List<TasAsignmentSuperviceForemanCE> Workers_List(int AsfID, string Search)
        {
            List<TasAsignmentSuperviceForemanCE> dta = new List<TasAsignmentSuperviceForemanCE>();

            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.TechnicalAssistanceRepository.Workers_List(AsfID, Search);
                }
                catch (Exception ex)
                {

                    throw ex.GetBaseException();
                }
            }
            return dta;
        }
        public List<TasMaterialCE> TasMaterialCultive(int Cultive)
        {
            List<TasMaterialCE> tm = new List<TasMaterialCE>();
            using (ITechnicalAssistanceUoW ouw = GetUoWInstance())
            {
                tm = ouw.TechnicalAssistanceRepository.TasMaterialCultive(Cultive);
            }
            return tm;
        }




        #region Actualizar de estado borrador a creado en grupo para programaciones de cultivo
        public void TasHarvestSchedule_GroupCreate(int HvsID)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.TechnicalAssistanceRepository.TasHarvestSchedule_GroupCreate(HvsID);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw;
                }
            }
        }
        #endregion
        public DataTable TasHarvestScheduleReportExcel(DataTableRequest dtr)
        {
            DataTable dt = new DataTable();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    dt = uow.TechnicalAssistanceRepository.TasHarvestScheduleReportExcel(dtr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dt;
        }

    }
}