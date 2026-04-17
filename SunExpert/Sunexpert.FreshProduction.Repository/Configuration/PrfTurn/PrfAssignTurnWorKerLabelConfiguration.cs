using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Repository.Configuration
{
    internal sealed class PrfAssignTurnWorKerLabelConfiguration : EntityTypeConfiguration<PrfAssignTurnWorKerLabel>
    {
        public PrfAssignTurnWorKerLabelConfiguration() : this("dbo") { }

        public PrfAssignTurnWorKerLabelConfiguration(string schema)
        {
            ToTable("PrfAssignTurnWorKerLabel", schema);
            HasKey(x => x.AdwID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("PrfAssignTurnWorKerLabel_I")
                )
            );
        }
    }
}
