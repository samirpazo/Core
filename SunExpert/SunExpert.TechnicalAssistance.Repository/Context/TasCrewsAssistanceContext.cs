using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceContext
    {

        #region Crews Assistance - Cargar Fundo Asignado a Capataz
        public List<TasCrewsAssistenceFundAsignementCE> TasCrewsAssitanceForemanFundAsignement_S(int NtpID)
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasCrewsAssistanceHarvesterFundAsig_S"
                , SqlHelper.SqlParameter("NtpID", NtpID)
            );
            List<TasCrewsAssistenceFundAsignementCE> list = ObjContext.Translate<TasCrewsAssistenceFundAsignementCE>(reader).ToList();
            return list;

        }
        #endregion

        #region Crews Assistance - Listar Cosechadores Con Asistencia
        public DataTableAdapter TasCrewsAssitanceHarvester_P(DataTableRequest dt,
                                                            string cForemanDni)
        {

            TasCrewsAssistanceFilter obj = dt.GetFilter<TasCrewsAssistanceFilter>();
            var reader = SqlHelper.ExecuteDataReader(this
                , "TasCrewsAssistanceHarvester_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("NtpID", obj.NtpID)
                , SqlHelper.SqlParameter("HvsID", obj.HvsID)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<TasCrewsAssistanceHarvester2CE> list = ObjContext.Translate<TasCrewsAssistanceHarvester2CE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        #endregion

        #region Crews Assistance - Grabar Cosechadores FotoCheck

        public void TasCrewsAssitanceHarvester_SaveFotoCheck(TasCrewsAssistanceHarvester obj)
        {

            SqlHelper.ExecuteSqlCommand(this
                , "TasCrewsAssistanceHarvester_I"
                , SqlHelper.SqlParameter("NtpID", obj.NtpID)
                , SqlHelper.SqlParameter("PrsID", obj.PrsID)
                , SqlHelper.SqlParameter("cHarvesterDni", obj.cHarvesterDni)
                , SqlHelper.SqlParameter("cHarvesterName", obj.cHarvesterName)
                , SqlHelper.SqlParameter("cGangID", obj.cGangID)
                , SqlHelper.SqlParameter("cExternal", obj.cExternal)
                , SqlHelper.SqlParameter("HvsID", obj.HvsID)
                , SqlHelper.SqlParameter("FagID", obj.FagID)
                , SqlHelper.SqlParameter("FltID", obj.FltID)
                , SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)
                , SqlHelper.SqlParameter("SecStatus", obj.SecStatus)
            );

        }
        #endregion
















        #region Crews Assistance - Cargar Capataz
        public List<TasCrewsAssitanceForemanCE> TasCrewsAssitanceForeman_S(string cSupervisorDNI)
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasCrewsAssitanceForeman_S"
                , SqlHelper.SqlParameter("cSupervisorDNI", cSupervisorDNI)
            );
            List<TasCrewsAssitanceForemanCE> list = ObjContext.Translate<TasCrewsAssitanceForemanCE>(reader).ToList();
            return list;

        }
        #endregion

        #region Crews Assistance - Cargar Supervisor
        public List<TasCrewsAssistanceSupervisorCE> TasCrewsAssitanceSupervisor_S()
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasCrewsAssitanceSupervisor_S"
            );
            List<TasCrewsAssistanceSupervisorCE> list = ObjContext.Translate<TasCrewsAssistanceSupervisorCE>(reader).ToList();
            return list;

        }
        #endregion



        #region Crews Assistance - Listar Cosechadores Para Asistencia
        public DataTableAdapter TasCrewsAssistanceHarvesterForLoad_P(DataTableRequest dt,
                                                            string cForemanDni)
        {

            TasCrewsAssistanceFilter obj = dt.GetFilter<TasCrewsAssistanceFilter>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasCrewsAssistanceHarvesterForLoad_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
            //, SqlHelper.SqlParameter("cForemanDni", obj.cForemanDni)
            // , SqlHelper.SqlParameter("cHarvestScheduleID", obj.cHarvestScheduleID)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<TasCrewsAssistanceHarvesterCE> list = ObjContext.Translate<TasCrewsAssistanceHarvesterCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        #endregion



        #region Crews Assistance - Grabar Cosechadores

        public void TasCrewsAssitanceHarvester_Save(List<TasCrewsAssistanceHarvester> obj)
        {
            //foreach (var list in obj.ToList())
            //{
            //    SqlHelper.ExecuteSqlCommand(this
            //    , "TasCrewsAssistanceHarvester_I"
            //    , SqlHelper.SqlParameter("cForemanDni", list.cForemanDni)
            //    , SqlHelper.SqlParameter("cPrsID", list.cPrsID)
            //    , SqlHelper.SqlParameter("cHarvesterDni", list.cHarvesterDni)
            //    , SqlHelper.SqlParameter("cHarvesterName", list.cHarvesterName)
            //    , SqlHelper.SqlParameter("cGangID", list.cGangID)
            //    , SqlHelper.SqlParameter("cUserCreateID", list.cUserCreateID)
            //    , SqlHelper.SqlParameter("cExternal", list.cExternal)
            //    , SqlHelper.SqlParameter("cHarvestScheduleID", list.cHarvestScheduleID)
            //    , SqlHelper.SqlParameter("cFundID", list.cFundID)
            //);
            //}
        }
        #endregion



        #region Crews Assistance - Delete Asistencia

        public void TasCrewsAssitanceHarvester_Delete(int CahID)
        {

            SqlHelper.ExecuteSqlCommand(this
            , "TasCrewsAssitanceHarvester_D"
            , SqlHelper.SqlParameter("CahID", CahID)
        );
        }
        #endregion


    }
}
