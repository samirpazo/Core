using SunExpert.TechnicalAssistance.Domain;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.TechnicalAssistance.Repository
{
    internal sealed class TasParamTypeMaterialConfiguration : EntityTypeConfiguration<TasParamTypeMaterial>
    {
        public TasParamTypeMaterialConfiguration() : this("dbo") { }

        public TasParamTypeMaterialConfiguration(string schema)
        {
            ToTable("TasParamTypeMaterials", schema);
            HasKey(x => x.PtmID);

            MapToStoredProcedures(x =>
            x.Insert(i => i.HasName("dbo.TasParamTypeMaterials_I"))
             .Update(u => u.HasName("dbo.TasParamTypeMaterials_U")));
        }
    }
}
