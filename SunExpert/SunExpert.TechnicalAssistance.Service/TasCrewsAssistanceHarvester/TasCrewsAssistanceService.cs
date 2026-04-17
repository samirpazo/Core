using System;
using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.RepositoryInterface;

namespace SunExpert.TechnicalAssistance.Service
{
    public partial class TechnicalAssistanceService
    {

        #region Crews Assistance - Cargar Fundo Asignado a Capataz
        public List<TasCrewsAssistenceFundAsignementCE> TasCrewsAssitanceForemanFundAsignement_S(int NtpID)
        {
            List<TasCrewsAssistenceFundAsignementCE> list = new List<TasCrewsAssistenceFundAsignementCE>();

            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasCrewsAssitanceForemanFundAsignement_S(NtpID);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex;
                }
            }
            return list;
        }
        #endregion

        #region Crews Assistance - Grabar Asistencia FotoCheck

        //Verificar se Cosechador esta asignado a una Cuadrilla
        public int TasCrewsAssitanceValidatedHarvesterAssigned(string cHarvesterDni)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                return uow.TechnicalAssistanceRepository.TasCrewsAssitanceValidatedHarvesterAssigned(cHarvesterDni);
            }
        }

        public int TasValidatedExistsForeman(int NtpID)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                return uow.TechnicalAssistanceRepository.TasValidatedExistsForeman(NtpID);
            }
        }

        public string TasCrewsAssitanceHarvester_SaveFotoCheck(TasCrewsAssistanceHarvester obj)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    string resul = "";

                    //if (TasValidatedExistsForeman(obj.NtpID) == 1)
                    //{
                    //if (TasCrewsAssitanceValidatedAssistance(obj.cHarvesterDni, obj.HvsID) > 0)
                    //{
                    //    resul = "Ya tiene asistencia registrada: " + obj.cHarvesterDni;

                    //}
                    //else
                    //{
                    if (obj.cExternal == 1)
                    {
                        uow.TechnicalAssistanceRepository.TasCrewsAssitanceHarvester_SaveFotoCheck(obj);
                        resul = "Guardado Correctamente";
                    }
                    else
                    {
                        if (TasCrewsAssitanceValidatedHarvesterAssigned(obj.cHarvesterDni) == 1)
                        {
                            uow.TechnicalAssistanceRepository.TasCrewsAssitanceHarvester_SaveFotoCheck(obj);
                            resul = "Guardado Correctamente";
                        }
                        else
                        {
                            resul = obj.cHarvesterDni + ", No esta asignado a ninguna cuadrilla";
                        }
                    }

                    //}
                    //}
                    //else
                    //{
                    //    resul = obj.NtpID + ", No tiene el Cargo de Capataz.";
                    //}



                    return resul;


                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }
        #endregion

        #region Crews Assistance - Delete Asistencia

        public void TasCrewsAssitanceHarvester_Delete(int CahID)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {

                    uow.TechnicalAssistanceRepository.TasCrewsAssitanceHarvester_Delete(CahID);

                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
                // return agf;
            }
        }

        #endregion































        #region Crews Assistance - Cargar Capataz
        public List<TasCrewsAssitanceForemanCE> TasCrewsAssitanceForeman_S(string cSupervisorDNI)
        {
            List<TasCrewsAssitanceForemanCE> list = new List<TasCrewsAssitanceForemanCE>();

            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasCrewsAssitanceForeman_S(cSupervisorDNI);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        #endregion

        #region Crews Assistance - Cargar Supervisor
        public List<TasCrewsAssistanceSupervisorCE> TasCrewsAssitanceSupervisor_S()
        {
            List<TasCrewsAssistanceSupervisorCE> list = new List<TasCrewsAssistanceSupervisorCE>();

            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasCrewsAssitanceSupervisor_S();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        #endregion



        #region Crews Assistance - Listar Cosechadores Para Asistencia

        public DataTableAdapter TasCrewsAssistanceHarvesterForLoad_P(DataTableRequest dr,
                                                           string cForemanDni)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasCrewsAssistanceHarvesterForLoad_P(dr,
                                                                                          cForemanDni);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        #endregion

        #region Crews Assistance - Listar Cosechadores Con Asistencia

        public DataTableAdapter TasCrewsAssitanceHarvester_P(DataTableRequest dr,
                                                           string cForemanDni)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasCrewsAssitanceHarvester_P(dr,
                                                                                          cForemanDni);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        #endregion

        #region Crews Assistance - Grabar Asistencia

        public int TasCrewsAssitanceValidatedAssistance(string cHarvesterDni, int HvsID)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                string Day = DateTime.Now.Day.ToString();
                string Mounth = DateTime.Now.Month.ToString();
                string Year = DateTime.Now.Year.ToString();


                if (Day.Length == 1)
                {
                    Day = "0" + Day;
                }

                if (Mounth.Length == 1)
                {
                    Day = "0" + Mounth;
                }
                string Date = Year + "-" + Mounth + "-" + Day;

                return uow.TechnicalAssistanceRepository.TasCrewsAssitanceValidatedAssistance(cHarvesterDni, Date, HvsID);

            }
        }

        public List<string> TasCrewsAssitanceHarvester_Save(List<TasCrewsAssistanceHarvester> obj)
        {
            throw new NotImplementedException();
        }
        //public List<string> TasCrewsAssitanceHarvester_Save(List<TasCrewsAssistanceHarvester> obj)
        //{
        //    using (ITechnicalAssistanceUoW uow = GetUoWInstance())
        //    {
        //        try
        //        {

        //            List<string> HarvestedExistentesList = new List<string>();

        //            foreach (TasCrewsAssistanceHarvester list in obj.ToList())
        //            {
        //                if (TasCrewsAssitanceValidatedAssistance(list.cHarvesterDni, list.cHarvestScheduleID) > 0)
        //                {
        //                    HarvestedExistentesList.Add(list.cHarvesterDni + "\n");
        //                    int postition = obj.IndexOf(list);
        //                    obj.RemoveAt(postition);
        //                }
        //            }

        //            uow.TechnicalAssistanceRepository.TasCrewsAssitanceHarvester_Save(obj);
        //            HarvestedExistentesList.Add("Los Siguientes Cosechadores ya registraron asistencia.");
        //            return HarvestedExistentesList;


        //        }
        //        catch (Exception ex)
        //        {
        //            throw ex.GetBaseException();
        //        }
        //       // return agf;
        //    }
        //}

        #endregion




    }
}
