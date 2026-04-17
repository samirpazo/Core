using System;
using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;

namespace SunExpert.HumanResource.ServiceInterface
{
    public partial interface IHumanResourceService
    {
        #region hmnBiometricWorker_P
        DataTableAdapter HmnBiometricWorker_P(DataTableRequest dtr);
        #endregion

        #region HmnBiometricWorker_listWorkersByBiometric
        List<HmnBiometricWorkerCE> HmnBiometricWorker_listWorkersByBiometric(int BieID);
        #endregion

        #region HmnBiometricWorkerFingerPrint_L
        List<HmnBiometricWorkerFingerPrintCE> HmnBiometricWorkerFingerPrint_L(int NtpID);
        #endregion

        #region HmnBiometricWorker_S
        HmnBiometricWorker HmnBiometricWorker_S(HmnBiometricWorker obj);
        #endregion

        #region HmnBiometricWorker_removeWorkerOfBiometric
        HmnBiometricWorker HmnBiometricWorker_removeWorkerOfBiometric(HmnBiometricWorker obj);
        #endregion

        #region HmnBiometricWorker_CheckBiometricWorkerExists
        Boolean HmnBiometricWorker_CheckBiometricWorkerExists(int WkrID, int BieID);
        #endregion

        #region ChangeStatusBiometricWorker
        bool HmnBiometricWorker_ChangeStatusBiometricWorker(int WkrID, int BieID, int UsrUpdate);
        #endregion
    }
}
