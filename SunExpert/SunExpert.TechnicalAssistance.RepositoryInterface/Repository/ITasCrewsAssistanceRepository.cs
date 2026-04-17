using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.RepositoryInterface
{
    public partial interface ITechnicalAssistanceRepository
    {

        #region Crews Assistance - Cargar Fundo Asignado a Capataz
        List<TasCrewsAssistenceFundAsignementCE> TasCrewsAssitanceForemanFundAsignement_S(int NtpID);
        #endregion

        #region Crews Assistance - Delete Asistencia
        void TasCrewsAssitanceHarvester_Delete(int CahID);
        #endregion

        #region Crews Assistance - Grabar Asistencia FotoCheck
        int TasCrewsAssitanceValidatedHarvesterAssigned(string cHarvesterDni);
        int TasValidatedExistsForeman(int NtpID);
        void TasCrewsAssitanceHarvester_SaveFotoCheck(TasCrewsAssistanceHarvester obj);
        #endregion

        #region Crews Assistance - Listar Cosechadores Con Asistencia
        DataTableAdapter TasCrewsAssitanceHarvester_P(DataTableRequest dt,
                                                      string cForemanDni);

        #endregion














        #region Crews Assistance - Cargar Capataz
        List<TasCrewsAssitanceForemanCE> TasCrewsAssitanceForeman_S(string cSupervisorDNI);
        #endregion

        #region Crews Assistance - Cargar Supervisor
        List<TasCrewsAssistanceSupervisorCE> TasCrewsAssitanceSupervisor_S();
        #endregion



        #region Crews Assistance - Listar Cosechadores Para Asistencia
        DataTableAdapter TasCrewsAssistanceHarvesterForLoad_P(DataTableRequest dt,
                                                      string cForemanDni);

        #endregion



        #region Crews Assistance - Grabar Asistencia
        int TasCrewsAssitanceValidatedAssistance(string cHarvesterDni,
                                                        string cDateregistration,
                                                        int HvsID);
        void TasCrewsAssitanceHarvester_Save(List<TasCrewsAssistanceHarvester> obj);
        #endregion




    }
}
