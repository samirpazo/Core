using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Repository.Configuration
{
    internal sealed class PrfAssignCaliberPersonConfiguration : EntityTypeConfiguration<PrfAssignCaliberPerson>
    {
        public PrfAssignCaliberPersonConfiguration() : this("dbo") { }

        public PrfAssignCaliberPersonConfiguration(string schema)
        {
            ToTable("PrfAssignCaliberxPerson", schema);
            HasKey(x => x.AcpID);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("dbo.PrfAssignCaliberxPerson_I")).Update(u => u.HasName("PrfAssignCaliberxPerson_U"))
            );
        }
    }
}
