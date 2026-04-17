using System;
using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;

namespace SunExpert.HumanResource.ServiceInterface
{
    public partial interface IHumanResourceService
    {
        List<HmnVacationsListCE> HmnVacations_L(string textSearch, byte isAdmin, int NtpID, int PstID);
        List<HmnVacationsDetailExcelCE> HmnVacations_LSD(int? PstBossID, DateTime? VcdBeginDate, DateTime? VcdEndDate);
        List<HmnVacationsExcelCE> HmnVacations_LS(HmnVacationsReportFilter filter);
        List<HmnVacationsListEventCE> HmnVacations_LE(DateTime firstFormattedDate, DateTime lastFormattedDate, int isAdmin, int PstID);
        DataTableAdapter HmnVacations_P(DataTableRequest dtr);
        HmnVacations HmnVacations_S(HmnVacations obj);
    }
}
