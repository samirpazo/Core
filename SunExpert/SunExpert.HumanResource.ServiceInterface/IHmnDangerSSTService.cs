using SunExpert.Helper.Plugin;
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
        DataTableAdapter HmnDangerSST_P(DataTableRequest dtr);
        HmnDangerSST HmnDangerSST_S(HmnDangerSST obj);
        DataTableAdapter HmnDangerSSTDetail_P(DataTableRequest dtr);
        HmnDangerSSTDetail HmnDangerSSTDetail_S(HmnDangerSSTDetail obj);
        DataTableAdapter HmnDangerSSTRecommendation_P(DataTableRequest dtr);
        HmnDangerSSTRecommendation HmnDangerSSTRecommendation_S(HmnDangerSSTRecommendation obj);
        HmnDangerSSTDataCE HmnDangerSST_L(HmnDangerSSTDataCE obj);
        HmnDangerSST HmnDangerSST_Duplicate(HmnDangerSST obj);
    }
}
