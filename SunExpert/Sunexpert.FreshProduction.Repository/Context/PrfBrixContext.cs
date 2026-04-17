using System.Collections.Generic;
using System.Linq;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.Framework.Sql;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {
        #region Cargar calibre por tipo cultivo
        public List<PrfBrixCE> PrfBrixColorVariety_L(int VrtID)
        {

            var reader = SqlHelper.ExecuteDataReader(this,
                    "PrfBrixColorVariety_L",
                    SqlHelper.SqlParameter("VrtID", VrtID)
                );

            List<PrfBrixCE> list = ObjContext.Translate<PrfBrixCE>(reader).ToList();

            return list;
        }
        #endregion

        #region Brix - Cargar Guia de Cosecha
        public List<PrfWeighedByBatchGuideCE> PrBrixGuide_L(PrfWeighedByBatchFilter obj)
        {

            var reader = SqlHelper.ExecuteDataReader(this,
                    "PrfBrixGuide_L"
                );

            List<PrfWeighedByBatchGuideCE> list = ObjContext.Translate<PrfWeighedByBatchGuideCE>(reader).ToList();

            return list;
        }
        #endregion

        public PrfBrix PrfBrixGetByForeman_L(int rcfID, int ntpIDForeman)
        {

            var reader = SqlHelper.ExecuteDataReader(this,
                    "PrfBrixGetByForeman_L",
                    SqlHelper.SqlParameter("rcfID", rcfID),
                    SqlHelper.SqlParameter("ntpIDForeman", ntpIDForeman)
                );

            PrfBrix obj = ObjContext.Translate<PrfBrix>(reader).FirstOrDefault();

            return obj;
        }
    }
}
