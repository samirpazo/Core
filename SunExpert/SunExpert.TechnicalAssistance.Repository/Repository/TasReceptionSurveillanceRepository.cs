using System.Collections.Generic;
using System.Data;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceRepository
    {

        #region Reception Surveillance

        #region ValidatedReceptionSurveillance
        public int TasReceptionValidatedDocuments(int xFlag, string xNumberHarvestGuide)
        {
            return _DbContext.TasReceptionValidatedDocuments(xFlag, xNumberHarvestGuide);
        }

        public int TasReceptionValidatedHarvestedCots(int xFlag, string xHarvestNumberProgramming)
        {
            return _DbContext.TasReceptionValidatedHarvestedCots(xFlag, xHarvestNumberProgramming);
        }
        #endregion

        #region Paginated
        public DataTableAdapter TasReceptionSurveillance_P(DataTableRequest dt)
        {
            return _DbContext.TasReceptionSurveillance_P(dt);
        }
        public DataTable TasReceptionSurveillance_R(TasReceptionSurveillanceFilter obj)
        {
            return _DbContext.TasReceptionSurveillance_R(obj);
        }
        #endregion

        #endregion

        #region Reception Surveillance - Gang
        public List<TasReceptionSurveillanceGangCE> TasReceptionSurveillanceGang_S(TasReceptionSurveillanceGangCE obj)
        {
            return _DbContext.TasReceptionSurveillanceGang_S(obj);
        }

        public List<TasReceptionSurveillanceGangCE> ListReceptionSurveillanceGang(int HvsID)
        {
            return _DbContext.ListReceptionSurveillanceGang(HvsID);
        }

        #endregion

        #region Reception Surveillance - Transport
        public List<TasReceptionSurveillanceTransportCE> TasReceptionSurveillanceTransport_S(TasReceptionSurveillanceTransportCE obj)
        {
            return _DbContext.TasReceptionSurveillanceTransport_S(obj);
        }
        #endregion

        #region Reception Surveillance - Driver
        public List<TasReceptionSurveillanceDriverCE> TasReceptionSurveillanceDriver_S(TasReceptionSurveillanceDriverCE obj)
        {
            return _DbContext.TasReceptionSurveillanceDriver_S(obj);
        }
        #endregion

        #region Reception Surveillance - TasReceptionSurveillance_CertGlobal
        public bool TasReceptionSurveillance_CertGlobal(int FltID)
        {
            return _DbContext.TasReceptionSurveillance_CertGlobal(FltID);
        }
        #endregion
        #region Reception Surveillance - TasReceptionSurveillance_CertRainForest
        public bool TasReceptionSurveillance_CertRainForest(int FltID)
        {
            return _DbContext.TasReceptionSurveillance_CertRainForest(FltID);
        }
        #endregion
    }
}
