using System.Collections.Generic;
using System.Data;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.RepositoryInterface
{
    public partial interface ITechnicalAssistanceRepository
    {

        #region Reception Surveillance

        #region ValidatedReceptionSurveillance
        int TasReceptionValidatedDocuments(int xFlag, string xNumberHarvestGuide);
        int TasReceptionValidatedHarvestedCots(int xFlag, string xHarvestNumberProgramming);
        #endregion

        #region TasReception Surveillance - Paginated
        DataTableAdapter TasReceptionSurveillance_P(DataTableRequest dt);
        DataTable TasReceptionSurveillance_R(TasReceptionSurveillanceFilter obj);
        #endregion

        #endregion

        #region Reception Surveillance - Gang
        List<TasReceptionSurveillanceGangCE> TasReceptionSurveillanceGang_S(TasReceptionSurveillanceGangCE obj);
        List<TasReceptionSurveillanceGangCE> ListReceptionSurveillanceGang(int HvsID);

        #endregion

        #region Reception Surveillance Transport
        List<TasReceptionSurveillanceTransportCE> TasReceptionSurveillanceTransport_S(TasReceptionSurveillanceTransportCE obj);
        #endregion

        #region Reception Surveillance - Driver
        List<TasReceptionSurveillanceDriverCE> TasReceptionSurveillanceDriver_S(TasReceptionSurveillanceDriverCE obj);
        #endregion

        #region Reception Surveillance - TasReceptionSurveillance_CertGlobal
        bool TasReceptionSurveillance_CertGlobal(int FltID);
        #endregion
        #region Reception Surveillance - TasReceptionSurveillance_CertRainForest
        bool TasReceptionSurveillance_CertRainForest(int FltID);
        #endregion
    }
}
