using System.Collections.Generic;
using System.Linq;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Framework.Sql;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {
        public List<PrfBrixDetailCE> PrfBrixDetail_ALL_L(int RcfID, int NtpIDForeman)
        {

            var reader = SqlHelper.ExecuteDataReader(this,
                    "PrfBrixDetail_ALL_L",
                      SqlHelper.SqlParameter("RcfID", RcfID),
                      SqlHelper.SqlParameter("NtpIDForeman", NtpIDForeman)
                      );

            return ObjContext.Translate<PrfBrixDetailCE>(reader).ToList();
        }

        public PrfSampleLotCE PrfSampleQuality_S(int RcfID, int NtpIDForeman, int isSample)
        {

            var reader = SqlHelper.ExecuteDataReader(this,
                    "PrfSampleReceptionFresh_S",
                      SqlHelper.SqlParameter("RcfID", RcfID),
                      SqlHelper.SqlParameter("NtpIDForeman", NtpIDForeman),
                      SqlHelper.SqlParameter("isSample", isSample)

                      );


            PrfSampleLotCE obj = new PrfSampleLotCE();

            if (isSample == 1)
            {
                obj.prfBrixCE = ObjContext.Translate<PrfBrixCE>(reader).FirstOrDefault();
                reader.NextResult();

                if (obj.prfBrixCE != null)
                {
                    obj.prfBrixCE.DataBrixDetail = ObjContext.Translate<PrfBrixDetailCE>(reader).ToList();
                    reader.NextResult();
                    obj.prfBrixCE.DataBrixColorDetail = ObjContext.Translate<PrfBrixColorDetailCE>(reader).ToList();
                    //reader.NextResult();

                    //obj.prfSampleQualityCE = ObjContext.Translate<PrfSampleQualityCE>(reader).FirstOrDefault();
                    //reader.NextResult();
                    //if (obj.prfSampleQualityCE != null)
                    //{
                    //    obj.prfSampleQualityCE.PrfSampleQualityDetail = ObjContext.Translate<PrfSampleQualityDetailCE>(reader).ToList();
                    //    reader.NextResult();
                    //    obj.prfSampleQualityCE.PrfSampleQualityDamage = ObjContext.Translate<PrfSampleQualityDamageCE>(reader).ToList();
                    //}

                }
            }

            if (isSample == 2)
            {

                obj.prfSampleQualityCE = ObjContext.Translate<PrfSampleQualityCE>(reader).FirstOrDefault();
                reader.NextResult();


                if (obj.prfSampleQualityCE != null)
                {
                    obj.prfSampleQualityCE.PrfSampleQualityDetail = ObjContext.Translate<PrfSampleQualityDetailCE>(reader).ToList();
                    reader.NextResult();
                    obj.prfSampleQualityCE.PrfSampleQualityDamage = ObjContext.Translate<PrfSampleQualityDamageCE>(reader).ToList();
                }
            }

            //if (isSample == 3)
            //{

            //    obj.prfBrixCE = ObjContext.Translate<PrfBrixCE>(reader).FirstOrDefault();
            //    reader.NextResult();

            //    obj.prfBrixCE.DataBrixDetail = ObjContext.Translate<PrfBrixDetailCE>(reader).ToList();
            //    reader.NextResult();

            //    obj.prfBrixCE.DataBrixColorDetail = ObjContext.Translate<PrfBrixColorDetailCE>(reader).ToList();
            //    reader.NextResult();

            //    obj.prfSampleQualityCE = ObjContext.Translate<PrfSampleQualityCE>(reader).FirstOrDefault();
            //    reader.NextResult();

            //    obj.prfSampleQualityCE.PrfSampleQualityDetail = ObjContext.Translate<PrfSampleQualityDetailCE>(reader).ToList();
            //    reader.NextResult();

            //    obj.prfSampleQualityCE.PrfSampleQualityDamage = ObjContext.Translate<PrfSampleQualityDamageCE>(reader).ToList();

            //}





            return obj;

        }

        public void PrfReceptionFreshTypeAlert_U(int RcfID)
        {

            SqlHelper.ExecuteSqlCommand(this,
                    "PrfReceptionFreshTypeAlert_U",
                      SqlHelper.SqlParameter("RcfID", RcfID)
            );
        }

        public void PrfSampleQuality_saveFooter(PrfSampleQuality obj)
        {
            SqlHelper.ExecuteSqlCommand(this,
                    "PrfSampleQuality_saveFooter"
                     , SqlHelper.SqlParameter("SquCorrectiveActions", obj.SquCorrectiveActions)
                     , SqlHelper.SqlParameter("SquObservation", obj.SquObservation)
                     , SqlHelper.SqlParameter("RcfID", obj.RcfID)
            );
        }

        public PrfSampleQuality PrfSampleQuality_Saveswitchv(PrfSampleQuality sq)
        {

            var reader = SqlHelper.ExecuteDataReader(this,
                    "PrfSampleQuality_Saveswitchv",
                      SqlHelper.SqlParameter("RcfID", sq.RcfID),
                      SqlHelper.SqlParameter("NtpIDForeman", sq.NtpIDForeman),
                      SqlHelper.SqlParameter("SquAwning", sq.SquAwning),
                      SqlHelper.SqlParameter("SquCleaning", sq.SquCleaning)
                      );

            return sq;
        }

        public PrfSampleQuality PrfSampleQuality_findSampleByRcfID(PrfSampleQuality sq)
        {

            var reader = SqlHelper.ExecuteDataReader(this,
                    "PrfSampleQuality_findSampleByRcfID",
                      SqlHelper.SqlParameter("RcfID", sq.RcfID),
                      SqlHelper.SqlParameter("NtpIDForeman", sq.NtpIDForeman)
                      );

            return ObjContext.Translate<PrfSampleQuality>(reader).FirstOrDefault();
        }

        public PrfSampleQualityBrixCE PrfSampleQuality_saveObsBrix(PrfSampleQualityBrixCE sq)
        {

            var reader = SqlHelper.ExecuteDataReader(this,
                    "PrfSampleQuality_saveObsBrix",
                      SqlHelper.SqlParameter("RcfID", sq.RcfID),
                      SqlHelper.SqlParameter("NtpIDForeman", sq.NtpIDForeman),
                      SqlHelper.SqlParameter("SquObservationBrix", sq.SquObservationBrix),
                      SqlHelper.SqlParameter("UsrCreateId", sq.UsrCreateId)


                      );

            return sq;
        }
    }
}
