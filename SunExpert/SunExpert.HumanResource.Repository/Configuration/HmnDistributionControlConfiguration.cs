using SunExpert.HumanResource.Domain.Entity;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace SunExpert.HumanResource.Repository.Configuration
{
    internal sealed class HmnDistributionControlConfiguration : EntityTypeConfiguration<HmnDistributionControl>
    {
        public HmnDistributionControlConfiguration() : this("dbo") { }
        public HmnDistributionControlConfiguration(string schema)
        {
            ToTable("HmnDistributionControl", schema);
            HasKey(x => x.DscID);
            Property(x => x.DscID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            Property(x => x.DscHourQuantity).HasPrecision(5, 2);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.HmnDistributionControl_I"))
             .Update(u =>
                u.HasName("dbo.HmnDistributionControl_U"))
            );
        }

    }
}
