using System.Collections.Generic;
using System.Linq;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceRepository
    {



        #region Crews Assistance - Cargar Fundo Asignado a Capataz
        public List<TasCrewsAssistenceFundAsignementCE> TasCrewsAssitanceForemanFundAsignement_S(int NtpID)
        {
            return _DbContext.TasCrewsAssitanceForemanFundAsignement_S(NtpID);
        }
        #endregion

        #region Crews Assitance - Grabar Asistencia
        public int TasCrewsAssitanceValidatedAssistance(string cHarvesterDni,
                                                      string cDateregistration,
                                                      int HvsID)

        {

            int vResult = _DbContext.Database.SqlQuery<int>("SELECT COUNT(*) AS Total FROM TasCrewsAssistanceHarvester WHERE cHarvesterDni = '" + cHarvesterDni + "'" + " AND CAST(CahDate AS Date)= '" + cDateregistration + "' AND HvsID = '" + HvsID + "'").FirstOrDefault();
            return vResult;
        }


        public void TasCrewsAssitanceHarvester_Save(List<TasCrewsAssistanceHarvester> obj)
        {

            _DbContext.TasCrewsAssitanceHarvester_Save(obj);

        }
        #endregion

        #region Crews Assitance - Grabar Asistencia FotoCheck

        public int TasValidatedExistsForeman(int NtpID)
        {
            int resul = _DbContext.Database.SqlQuery<int>("SELECT 1 Total From vForeman WHERE NtpID = '" + NtpID + "'").FirstOrDefault();
            return resul;
        }
        public int TasCrewsAssitanceValidatedHarvesterAssigned(string cHarvesterDni)
        {

            int vResult = _DbContext.Database.SqlQuery<int>("SELECT 1 Total FROM vHarvester WHERE cHarvesterDni = '" + cHarvesterDni + "'").FirstOrDefault();
            return vResult;
        }

        public void TasCrewsAssitanceHarvester_SaveFotoCheck(TasCrewsAssistanceHarvester obj)
        {

            _DbContext.TasCrewsAssitanceHarvester_SaveFotoCheck(obj);

        }
        #endregion



















        #region Crews Assistance - Cargar Capataz
        public List<TasCrewsAssitanceForemanCE> TasCrewsAssitanceForeman_S(string cSupervisorDNI)
        {
            return _DbContext.TasCrewsAssitanceForeman_S(cSupervisorDNI);
        }
        #endregion

        #region Crews Assistance - Cargar Supervisor
        public List<TasCrewsAssistanceSupervisorCE> TasCrewsAssitanceSupervisor_S()
        {
            return _DbContext.TasCrewsAssitanceSupervisor_S();
        }
        #endregion

        #region Crews Assistance - Listar Cosechadores Para Asistencia

        public DataTableAdapter TasCrewsAssistanceHarvesterForLoad_P(DataTableRequest dt,
                                                             string cForemanDni)
        {
            return _DbContext.TasCrewsAssistanceHarvesterForLoad_P(dt,
                                                           cForemanDni);
        }

        #endregion


        #region Crews Assistance - Listar Cosechadores Con Asistencia

        public DataTableAdapter TasCrewsAssitanceHarvester_P(DataTableRequest dt,
                                                             string cForemanDni)
        {
            return _DbContext.TasCrewsAssitanceHarvester_P(dt,
                                                           cForemanDni);
        }

        #endregion



        #region Crews Assitance - Delete Asistencia

        public void TasCrewsAssitanceHarvester_Delete(int CahID)
        {

            _DbContext.TasCrewsAssitanceHarvester_Delete(CahID);

        }
        #endregion
    }
}
