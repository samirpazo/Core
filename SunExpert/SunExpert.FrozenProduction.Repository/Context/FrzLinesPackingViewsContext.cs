using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {

        public List<FrzPackingLinesOutProcessCE> FrzPackingLines_L(FrzPackingLinesOutProcessCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
               this
                /*, "FrzPackingLinesOutAll_L"*/
                , "FrzPackingLinesOut_L"

               //, SqlHelper.SqlParameter("PlpdateProcess", obj.PlpdateProcess)
               //, SqlHelper.SqlParameter("TypeTurn", obj.TypeTurn)
               //, SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive)
               , SqlHelper.SqlParameter("NtpID", obj.NtpID)
               , SqlHelper.SqlParameter("TrnID", obj.TrnID)
               );

            List<FrzPackingLinesOutProcessCE> listFajas = ObjContext.Translate<FrzPackingLinesOutProcessCE>(reader).ToList();

            if (listFajas != null)
            {
                foreach (var item in listFajas)
                {
                    item.ListSealers = getSealersByLineOutProcess(item.PlpID, item.NtpID.Value);
                }
            }

            return listFajas;
        }

        private List<FrzPackingSealersBagProccessCE> getSealersByLineOutProcess(int plpID, int? NtpID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this

               , "getSealersByLineOutProcess"
               , SqlHelper.SqlParameter("PlpID", plpID)
               , SqlHelper.SqlParameter("NtpID", NtpID)



           );

            return ObjContext.Translate<FrzPackingSealersBagProccessCE>(reader).ToList();
        }

        public FrzPackingLinesOutProcessCE FrzProductionLineInitial(FrzPackingLinesOutProcessCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this

           , "FrzPackingLineProcessInitial"
           , SqlHelper.SqlParameter("PlpdateProcess", obj.PlpdateProcess)
           , SqlHelper.SqlParameter("TypeTurn", obj.TypeTurn)
           , SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive)
           , SqlHelper.SqlParameter("PloID", obj.PloID)
           , SqlHelper.SqlParameter("TrnID", obj.TrnID)
           , SqlHelper.SqlParameter("PggID", obj.PggID)

           );

            FrzPackingLinesOutProcessCE processCE = ObjContext.Translate<FrzPackingLinesOutProcessCE>(reader).FirstOrDefault();

            List<FrzPackingSealersBagCE> sealersBag = getPackingSealerBag(obj.PloID);
            foreach (var item in sealersBag)
            {
                CreateCreatePackingSealersBagProcess(item, processCE.PlpID);
            }
            return processCE;
        }

        public void CreateCreatePackingSealersBagProcess(FrzPackingSealersBagCE item, int PlpID)
        {
            var reader = SqlHelper.ExecuteDataReader(
               this
            , "PackingSealersBagProcess_I"
          , SqlHelper.SqlParameter("PlpID", PlpID)
          , SqlHelper.SqlParameter("PsbID", item.PsbID)

          );
        }

        private List<FrzPackingSealersBagCE> getPackingSealerBag(int? ploID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this

           , "getPackingSealerBag"
           , SqlHelper.SqlParameter("ploID", ploID)

           );

            return ObjContext.Translate<FrzPackingSealersBagCE>(reader).ToList();
        }

        public FrzPackingLinesOutProcessCE FrzPackingLineProcessEnd(FrzPackingLinesOutProcessCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this

           , "FrzPackingLineProcessEnd"
           , SqlHelper.SqlParameter("PlpID", obj.PlpID)
           , SqlHelper.SqlParameter("UsrUpdateID", obj.UsrUpdateID)

           );

            return ObjContext.Translate<FrzPackingLinesOutProcessCE>(reader).FirstOrDefault();
        }


        public FrzPackingLinesOutProcessCE FrzPackingLineEnd_L(FrzPackingLinesOutProcessCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this

           , "FrzPackingLineEnd_L"
           , SqlHelper.SqlParameter("PlpID", obj.PlpID)

           );

            return ObjContext.Translate<FrzPackingLinesOutProcessCE>(reader).FirstOrDefault();
        }

        public List<FrzPackingSealersBagProccessCE> Returnbagsprocess(FrzPackingSealersBagProccessCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this

           , "ReturnbagsprocessOut"
           , SqlHelper.SqlParameter("PlpID", obj.PlpId)

           );

            return ObjContext.Translate<FrzPackingSealersBagProccessCE>(reader).ToList();
        }

        public List<FrzPackingSealersBagProccessLCE> getSealersByLineOutProcess_L(FrzPackingSealersBagProccessLCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this

           //, "getSealersByLineOutProcess"

           , "FrzPackingSealersBagProccess_LST"
           , SqlHelper.SqlParameter("PlpID", obj.PlpId)
           , SqlHelper.SqlParameter("PrlID", obj.PrlID)

           );

            return ObjContext.Translate<FrzPackingSealersBagProccessLCE>(reader).ToList();
        }

        public List<FrzPackingSealersBagProccessCE> FrzPackingLinesOutByID_L(FrzPackingSealersBagProccessCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this

           , "FrzPackingLinesOutByID_L"
           , SqlHelper.SqlParameter("PlpID", obj.PlpId)

           );

            return ObjContext.Translate<FrzPackingSealersBagProccessCE>(reader).ToList();
        }

    }
}
