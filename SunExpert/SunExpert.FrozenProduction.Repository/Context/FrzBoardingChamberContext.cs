using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public DataTableAdapter FrzBoardingChamber_P(DataTableRequest dt)
        {
            FrzBoardingChamberCE usr = dt.GetFilter<FrzBoardingChamberCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzBoardingChamber_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)

                , SqlHelper.SqlParameter("DateBegin", usr.DateBegin)
                , SqlHelper.SqlParameter("DateEnd", usr.DateEnd)

                );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<FrzBoardingChamberCE> list = ObjContext.Translate<FrzBoardingChamberCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }


        public List<FrzBoardingChamberCE> FrzBoardingChamber_ListPalletOutput()
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzBoardingChamber_ListPalletOutput"
                );

            return ObjContext.Translate<FrzBoardingChamberCE>(reader).ToList();
        }


        public FrzBoardingChamberCE FrzBoardingChamber_Search(int ExpID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzBoardingChamber_Search",
                    SqlHelper.SqlParameter("ExpID", ExpID)
                );

            return ObjContext.Translate<FrzBoardingChamberCE>(reader).FirstOrDefault();
        }


        public List<FrzBoardingChamberCE> FrzBoardingChamber_ListChamber()
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzBoardingChamber_ListChamber"
                );

            return ObjContext.Translate<FrzBoardingChamberCE>(reader).ToList();
        }


        public List<FrzBoardingChamberCE> FrzBoardingChamber_L(FrzBoardingChamberCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzBoardingChamber_L",
                    SqlHelper.SqlParameter("TypeChamber", obj.TypeChamber)
                );

            return ObjContext.Translate<FrzBoardingChamberCE>(reader).ToList();
        }


        public List<FrzBoardingChamberCE> FrzBoardingChamber_PalletMovimientsList(FrzBoardingChamberCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzBoardingChamber_PalletMovimientsList",
                    SqlHelper.SqlParameter("ExpID", obj.ExpID)
                );

            return ObjContext.Translate<FrzBoardingChamberCE>(reader).ToList();
        }


    }
}
