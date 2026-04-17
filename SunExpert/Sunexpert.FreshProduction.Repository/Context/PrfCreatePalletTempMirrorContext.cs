using System.Collections.Generic;
using System.Linq;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Framework.Sql;

namespace Sunexpert.FreshProduction.Repository
{
    //class PrfCreatePalletTempMirrorContext
    public partial class FreshProductionContext
    {
        public List<PrfCreatePalletTempMirrorListCE> PrfCreatePalletTempMirrorList(PrfCreatePalletTempMirrorListCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this,
                "PrfFsmaChange_L"
                , SqlHelper.SqlParameter("DateBegin", obj.DateBegin)
                , SqlHelper.SqlParameter("DateEnd", obj.DateEnd)
                );

            List<PrfCreatePalletTempMirrorListCE> list = ObjContext.Translate<PrfCreatePalletTempMirrorListCE>(reader).ToList();

            return list;
        }
    }
}
