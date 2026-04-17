using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.Domain.Filter;

namespace SunExpert.HumanResource.ServiceInterface
{
    public partial interface IHumanResourceService
    {
        DataTableAdapter HmnAgreement_P(DataTableRequest dt);
        int CreateWorkerInsert(HmnWorkert ntp, int usrCreate);
        HmnWorkertCE HmnworkerPersonCE_ByWkrID(int WkrID, int AgtID);       
        HmnContractPrinted HmnAgreement_SaveI(HmnContractPrinted obj);
        List<HmnPositionCE> HmnPosition_List(HmnPositionFilter obj);
        HmnAgreementCE HmnContractByWkrID(int WkrID);
        void HmnWorkerFingerprint_S(HmnWorkerFingerprint obj, int requestID);
        int HmnWorkerFingerprintTemp_S(HmnWorkerFingerprintTemp obj, int requestID);
        List<HmnWorkerFingerprintTemp> HmnWorkerFingerprintTemp_L(string document);
        List<HmnWorkerFingerprint> HmnWorkerFingerprint_List(int NtpID);
        List<HmnAgreementCE> HmnAgreement_PI(int AgtID);
        HmnUserIPConfig HmnUserIPConfig_L(int UsrID);
        int? HmnUserIPConfig_S(HmnUserIPConfig obj, int requestID);
        


    }
}
