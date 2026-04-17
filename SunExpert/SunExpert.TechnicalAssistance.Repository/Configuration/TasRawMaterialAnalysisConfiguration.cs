using SunExpert.TechnicalAssistance.Domain;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.TechnicalAssistance.Repository
{
    internal sealed class TasRawMaterialAnalysisConfiguration : EntityTypeConfiguration<TasRawMaterialAnalysis>
    {
        public TasRawMaterialAnalysisConfiguration() : this("dbo") { }
        public TasRawMaterialAnalysisConfiguration(string schema)
        {
            ToTable("TasRawMaterialAnalysis", schema);
            HasKey(x => x.RmnID);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.TasRawMaterialAnalysis_I"))

            .Update(u =>
                u.HasName("dbo.TasRawMaterialAnalysis_U"))
            );
        }
    }
}
