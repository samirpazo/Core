using System.Collections.Generic;
using System.Data;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;


namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceContext
    {
        #region Reception Surveillance - Driver
        public List<TasReceptionSurveillanceDriverCE> TasReceptionSurveillanceDriver_S(TasReceptionSurveillanceDriverCE obj)
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasReceptionSurveillanceDriver_S"
            //, SqlHelper.SqlParameter("AdvPlaqueVehicle", obj.AdvPlaqueVehicle)
            //, SqlHelper.SqlParameter("DriverName", obj.DriverName)
            );
            List<TasReceptionSurveillanceDriverCE> list = ObjContext.Translate<TasReceptionSurveillanceDriverCE>(reader).ToList();
            return list;

        }
        #endregion

        #region Reception Surveillance
        //Validated Reception
        #region ValidatedReceptionSurveillance
        public int TasReceptionValidatedDocuments(int xFlag, string xNumberHarvestGuide)
        {
            int resul;
            var reader = SqlHelper.ExecuteDataReader(this
               , "TasReceptionSurveillance_V"
               , SqlHelper.SqlParameter("@xFlag", xFlag)
               , SqlHelper.SqlParameter("@xCriterio", xNumberHarvestGuide)
            );
            resul = ObjContext.Translate<int>(reader).FirstOrDefault();
            return resul;


        }

        public int TasReceptionValidatedHarvestedCots(int xFlag, string xHarvestNumberProgramming)
        {
            int resul;
            var reader = SqlHelper.ExecuteDataReader(this
               , "TasReceptionSurveillance_V"
               , SqlHelper.SqlParameter("@xFlag", xFlag)
               , SqlHelper.SqlParameter("@xCriterio", xHarvestNumberProgramming)
            );
            resul = ObjContext.Translate<int>(reader).FirstOrDefault();
            return resul;


        }

        #endregion

        #region Reception Surveillance - Paginated
        public DataTableAdapter TasReceptionSurveillance_P(DataTableRequest dt)
        {
            //TasReceptionSurveillanceCE filter = dt.GetFilter<TasReceptionSurveillanceCE>();
            TasReceptionSurveillanceFilter obj = dt.GetFilter<TasReceptionSurveillanceFilter>();
            //if (obj.cState == 2) { obj.cState = 0; }

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasReceptionSurveillance_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("xTypeServiceID", obj.cTypeServiceID)
                , SqlHelper.SqlParameter("xDateInitial", obj.cDateInitial)
                , SqlHelper.SqlParameter("xDateFinal", obj.cDateFin)
                , SqlHelper.SqlParameter("xDestinyID", obj.cDestiny)
                , SqlHelper.SqlParameter("xState", obj.cState)
                , SqlHelper.SqlParameter("TcrID", obj.TcrID)
                , SqlHelper.SqlParameter("TptEnrollment", obj.TptEnrollment)
                , SqlHelper.SqlParameter("FrmID", obj.FrmID) 
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<TasReceptionSurveillanceCE> list = ObjContext.Translate<TasReceptionSurveillanceCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public DataTable TasReceptionSurveillance_R(TasReceptionSurveillanceFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "TasReceptionSurveillance_R"
               , SqlHelper.SqlParameter("Search", obj.searchText)
               , SqlHelper.SqlParameter("xTypeServiceID", obj.cTypeServiceID)
               , SqlHelper.SqlParameter("xDateInitial", obj.cDateInitial)
               , SqlHelper.SqlParameter("xDateFinal", obj.cDateFin)
               , SqlHelper.SqlParameter("xDestinyID", obj.cDestiny)
               , SqlHelper.SqlParameter("xState", obj.cState)
               , SqlHelper.SqlParameter("TcrID", obj.TcrID)
               , SqlHelper.SqlParameter("TptEnrollment", obj.TptEnrollment)
               , SqlHelper.SqlParameter("FrmID", obj.FrmID)
           );
            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }
        #endregion

        #endregion

        #region Reception Surveillance - Gang
        public List<TasReceptionSurveillanceGangCE> TasReceptionSurveillanceGang_S(TasReceptionSurveillanceGangCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "TasReceptionSurveillanceGang_S"
                , SqlHelper.SqlParameter("HvsID", obj.HvsID)
            );

            return ObjContext.Translate<TasReceptionSurveillanceGangCE>(reader).ToList();
        }

        public List<TasReceptionSurveillanceGangCE> ListReceptionSurveillanceGang(int HvsID)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "TasReceptionSurveillanceGang_S"
                , SqlHelper.SqlParameter("HvsID", HvsID)
            );

            return ObjContext.Translate<TasReceptionSurveillanceGangCE>(reader).ToList();
        }



        #endregion

        #region Reception Surveillance - Transport
        public List<TasReceptionSurveillanceTransportCE> TasReceptionSurveillanceTransport_S(TasReceptionSurveillanceTransportCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "TasReceptionSurveillanceTransport_S"
                , SqlHelper.SqlParameter("HvsID", obj.HvsID)
            );

            return ObjContext.Translate<TasReceptionSurveillanceTransportCE>(reader).ToList();
        }
        #endregion

        #region Reception Surveillance - TasReceptionSurveillance_CertGlobal
        public bool TasReceptionSurveillance_CertGlobal(int FltID)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "TasReceptionSurveillance_CertGlobal"
                , SqlHelper.SqlParameter("FltID", FltID)
            );
            return ObjContext.Translate<bool>(reader).FirstOrDefault();
        }
        #endregion
        #region Reception Surveillance - TasReceptionSurveillance_CertRainForest
        public bool TasReceptionSurveillance_CertRainForest(int FltID)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "TasReceptionSurveillance_CertRainForest"
                , SqlHelper.SqlParameter("FltID", FltID)
            );
            return ObjContext.Translate<bool>(reader).FirstOrDefault();
        }
        #endregion
    }
}
