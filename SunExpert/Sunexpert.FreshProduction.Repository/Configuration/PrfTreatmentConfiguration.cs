using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain;

namespace Sunexpert.FreshProduction.Repository.Configuration
{
    internal sealed class PrfTreatmentConfiguration : EntityTypeConfiguration<PrfTank>
    {
        public PrfTreatmentConfiguration() : this("dbo") { }

        public PrfTreatmentConfiguration(string schema)
        {
            ToTable("PrfTank", schema);
            HasKey(x => x.TnkID);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("dbo.PrfTreatmentDet_I"))
                .Update(u => u.HasName("dbo.PrfTreatmentDet_U"))
            );
        }
    }
}
