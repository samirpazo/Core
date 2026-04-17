using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public List<FrzProcessSamplingDetailCE> FrzProcessSamplingDetail_L_ByID(FrzProcessSamplingDetailCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this,
                "FrzProcessSamplingDetail_L_ByID",
                SqlHelper.SqlParameter("PcsID", obj.PcsID)
            );

            // Primer resultado: detalles
            var details = ObjContext.Translate<FrzProcessSamplingDetailCE>(reader).ToList();

            // Segundo resultado: defectos
            if (reader.NextResult())
            {
                var defects = ObjContext.Translate<FrzProcessSamplingDefectsCE>(reader).ToList();

                // Asociar defectos a sus detalles
                foreach (var detail in details)
                {
                    detail.FrzProcessSamplingDefects = defects
                        .Where(d => d.PsgID == detail.PsgID)
                        .ToList();
                }
            }

            return details;
        }

    }
}
