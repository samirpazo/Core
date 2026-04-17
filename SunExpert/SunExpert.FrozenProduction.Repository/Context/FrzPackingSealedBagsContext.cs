using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.General.Domain;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public DataTableAdapter FrzPackingSealedBags_P(DataTableRequest dt)
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzPackingSealedBags_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
            , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<FrzPackingSealedBagsCE> list = ObjContext.Translate<FrzPackingSealedBagsCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public List<FrzPackingSealedBagsCE> FrzPackingSealedBags_L(FrzPackingSealedBags obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "FrzPackingSealedBags_L", SqlHelper.SqlParameter("PlpID", obj.PlpID));

            return ObjContext.Translate<FrzPackingSealedBagsCE>(reader).ToList();
        }

        public List<FrzIncomePalletRepackingCE> FrzPackingSealedBags_L_Reempaque()
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "FrzPackingSealedBags_L_Reempaque"
                , SqlHelper.SqlParameter("PlpID", 0));

            var items = ObjContext.Translate<FrzIncomePalletRepackingCE>(reader).ToList();

            foreach (var item in items)
            {
                if (item.PipID > 0)
                {
                    var result = getPeriodo((int)item.PipID);
                    var typePacking = getTypePacking((int)item.TypePacking);
                    if (result != null)
                    {
                        item.Period = result;
                    }
                    if (typePacking != null)
                    {
                        item.TypePackingObject = typePacking;
                    }
                }
            }
            return items;
        }
        public FrzPackingLineInPeriodsCE getPeriodo(int PipID)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "FrzPackingPeriodo_L",
                SqlHelper.SqlParameter("PipID", PipID));

            var item = ObjContext.Translate<FrzPackingLineInPeriodsCE>(reader).FirstOrDefault();

            return item;
        }
        public GenDefinitionDetailCE getTypePacking(int DedValue)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "getTypePacking_L",
                SqlHelper.SqlParameter("DefID", 1435),
                SqlHelper.SqlParameter("DedValue", DedValue));

            var item = ObjContext.Translate<GenDefinitionDetailCE>(reader).FirstOrDefault();

            return item;
        }
    }
}
