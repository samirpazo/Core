using System.Collections.Generic;
using System.Data;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;

namespace SunExpert.HumanResource.ServiceInterface
{
    public partial interface IHumanResourceService
    {
        HmnVaccineCE HmnVaccineCERecord(HmnVaccineCE obj);
        DataTableAdapter HmnVaccineByPagination(DataTableRequest dtr, HmnVaccineCE obj);
        HmnVaccine HmnVaccineInsert(HmnVaccine vac, int usrCreate);
        HmnVaccine HmnVaccineUpdate(HmnVaccine vac, int usrUpdate);
        DataTable HmnVaccineReportReceive();

        void HmnVaccineSaveMassive(List<HmnVaccineMassive> obj);
    }
}
