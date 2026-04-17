using System.Collections.Generic;
using System.Linq;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;



namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {
        public DataTableAdapter PrfLotProductionByPagination(DataTableRequest dt)
        {
            PrfLotProductionFilterCE usr = dt.GetFilter<PrfLotProductionFilterCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfLotProduction_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                // , SqlHelper.SqlParameter("dato", usr.Dato)
                //, SqlHelper.SqlParameter("indicador", usr.Indicador)
                );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();
            List<PrfLotProductionFilterCE> list = ObjContext.Translate<PrfLotProductionFilterCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        public List<PrfLotProductionFilterCE> PrfLotProductionByFilter(DataTableRequest dt)
        {
            PrfLotProductionFilterCE usr = dt.GetFilter<PrfLotProductionFilterCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfLotProduction_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                );
            return ObjContext.Translate<PrfLotProductionFilterCE>(reader).ToList();


        }
        public List<PrfBoardingScheduleCE> BoardingSchedule_List()
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                 "PrfBoardingSchedule_List"
                );
            List<PrfBoardingScheduleCE> list = ObjContext.Translate<PrfBoardingScheduleCE>(reader).ToList();
            return list;
        }
        public List<PrfMaterialReceptionCE> MaterialReceptionList_List(string MarNumberReferralGuide)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                 "PrfMaterialReception_List"
                  , SqlHelper.SqlParameter("MarNumberReferralGuide", MarNumberReferralGuide)
                );
            List<PrfMaterialReceptionCE> list = ObjContext.Translate<PrfMaterialReceptionCE>(reader).ToList();
            return list;
        }

        //esta es pata cc
        public List<PrfMaterialReceptionCE> LotDetailList_List(int lote)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                 "PrfLotProductionDetail_List"
                  , SqlHelper.SqlParameter("loteprod", lote)
                );
            List<PrfMaterialReceptionCE> list = ObjContext.Translate<PrfMaterialReceptionCE>(reader).ToList();
            return list;
        }
    }
}
