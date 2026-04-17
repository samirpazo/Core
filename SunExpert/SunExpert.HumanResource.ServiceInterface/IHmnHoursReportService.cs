using System;
using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Domain.Customize;

namespace SunExpert.HumanResource.ServiceInterface
{
    public partial interface IHumanResourceService
    {
        DataTableAdapter HmnHoursReport_P(DataTableRequest obj);
        HmnHoursReport HmnHoursReport_Save(HmnHoursReport obj);

        List<HmnHoursReportCE> HmnHoursReport_L(HmnHoursReportFilter filter);
        List<HmnHoursReportExcelCE> HmnHoursReport_LD(string HrtDocument, DateTime? HrtBeginDate, DateTime? HrtEndDate);
    }
}
