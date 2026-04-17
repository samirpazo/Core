using System.Collections.Generic;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.HumanResource.ServiceInterface
{
    public partial interface IHumanResourceService
    {
        List<HmnContractList> HmnContractList_List(string PrsDocumentNumber);
        List<HmnContractListCE> HmnContractList_ListData(HmnContractListCE filter);
        List<HmnContractListCE> HmnContractList_ListConstant(HmnContractListCE filter);
        List<HmnContractListCertificated> HmnContractList_ListCertificated(int AgcID);
        List<HmnContractListDataCE> HmnContractList_Save(ref HmnContractListData data);
        List<HmnContractListDataCE> HmnContractList_validateGroup(string contractIds, byte TypeLaborDocument);

    }
}
