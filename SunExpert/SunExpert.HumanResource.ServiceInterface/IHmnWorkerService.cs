using System.Collections.Generic;
using System.Data;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;

namespace SunExpert.HumanResource.ServiceInterface
{
    public partial interface IHumanResourceService
    {
        List<HmnWorkerCE> HmnWorkerCEByList(string workername, byte typepayroll);
        List<HmnWorkerCE> HmnWorkerCEBirthdayTodayMail(HmnWorkerCE obj);
        List<string> HmnWorkerCE_BirthdayEmailsToPstID(int PstID,int WkrID);
        DataTable HmnWorkerCEEmployeeBirthday(HmnWorkerCE obj);
        DataTableAdapter HmnWorkerByPagination(DataTableRequest dtr);
        HmnWorkertCE HmnWorkertByNtpID(int NtpID);
        int HmnWorkert_Save(HmnWorkert wkr, int usrCreate);

        string BankAccountCorrelative();
        bool HmnBiometricEquipment_HmnBiometricEquipmentByIP(string ip, int UsrConnect, bool isConnect);
        HmnAdmonitionCE HmnWorkerCE_DetailByWkrID(int WkrID);
        HmnAdmonitionCE HmnWorkerCE_DetailByNtpID(int NtpID);
        HmnScheduleWorkerDetailCE HmnWorkerCE_ScheduleByWkrID(int NtpID);
    }
}
