using System;
using System.Collections.Generic;
using System.Data;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.Domain.Filter;

namespace SunExpert.HumanResource.ServiceInterface
{
    public partial interface IHumanResourceService
    {
        DataTableAdapter HmnMarking_P(DataTableRequest dtr);
        HmnMarking HmnMarking_S(HmnMarking obj);
        HmnMarking HmnMarking_Duplicate(HmnMarking obj);
        bool HmnMarking_insertMarkingFromBiometric(int workerID, DateTime date,string ipAddress);
        List<HmnMarkingCE> HmnMarking_VerificationMarking(HmnMarkingFilter obj);
        DataTable HmnMarking_CalculateStatus(HmnMarkingFilter obj);
        List<HmnMarkingCE> HmnMarking_GetMarkingByWorkerAndDate(int WkrID, DateTime StarTime, DateTime EndDate);
        HmnMarkingCE HmnMarking_I(HmnMarkingInsertCE obj);

    }
}
