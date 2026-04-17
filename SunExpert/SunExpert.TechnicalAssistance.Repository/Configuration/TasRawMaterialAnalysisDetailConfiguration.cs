using SunExpert.TechnicalAssistance.Domain;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.TechnicalAssistance.Repository.Configuration
{
    internal sealed class TasRawMaterialAnalysisDetailConfiguration : EntityTypeConfiguration<TasRawMaterialAnalysisDetail>
    {
        public TasRawMaterialAnalysisDetailConfiguration() : this("dbo") { }
        public TasRawMaterialAnalysisDetailConfiguration(string schema)
        {
            ToTable("TasRawMaterialAnalysisDetail", schema);
            HasKey(x => x.RmdID);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.TasRawMaterialAnalysisDetail_I"))

            .Update(u =>
                u.HasName("dbo.TasRawMaterialAnalysisDetail_U"))
            );
        }
    }
}
