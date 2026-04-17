using System.Collections.Generic;
using System.Data;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.ServiceInterface
{
    public partial interface ITechnicalAssistanceService
    {

        #region Reception Surveillance

        #region Reception Surveillance - Paginated
        DataTableAdapter TasReceptionSurveillance_P(DataTableRequest dt);
        DataTable TasReceptionSurveillance_R(TasReceptionSurveillanceFilter obj);
        #endregion

        #region Reception Surveillance - Save
        TasReceptionSurveillance TasReceptionSurveillance_I(TasReceptionSurveillance obj);
        #endregion

        #region Reception Surveillance - Gang
        List<TasReceptionSurveillanceGangCE> TasReceptionSurveillanceGang_S(TasReceptionSurveillanceGangCE obj);
        List<TasReceptionSurveillanceGangCE> ListReceptionSurveillanceGang(int HvsID);
        #endregion

        #region Reception Surveillance - Transport
        List<TasReceptionSurveillanceTransportCE> TasReceptionSurveillanceTransport_S(TasReceptionSurveillanceTransportCE obj);
        #endregion

        #region Reception Surveillance - Driver
        List<TasReceptionSurveillanceDriverCE> TasReceptionSurveillanceDriver_S(TasReceptionSurveillanceDriverCE obj);
        #endregion
        #region Reception Surveillance - TasReceptionSurveillance_CertGlobalCE
        bool TasReceptionSurveillance_CertGlobal(int FltID);
        #endregion

        #region Reception Surveillance - TasReceptionSurveillance_CertRainForest
        bool TasReceptionSurveillance_CertRainForest(int FltID);
        #endregion

        #endregion
    }
}
