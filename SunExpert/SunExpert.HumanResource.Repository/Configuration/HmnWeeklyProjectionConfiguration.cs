using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.HumanResource.Domain.Entity;

namespace SunExpert.HumanResource.Repository
{
    internal sealed class HmnWeeklyProjectionConfiguration : EntityTypeConfiguration<HmnWeeklyProjection>
    {
        public HmnWeeklyProjectionConfiguration() : this("dbo") { }
        public HmnWeeklyProjectionConfiguration(string schema)
        {
            ToTable("HmnWeeklyProjection", schema);
            HasKey(x => x.WprID);
            Property(x => x.WprID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.HmnWeeklyProjection_I"))            
             .Update(u =>
                u.HasName("dbo.HmnWeeklyProjection_U"))
            );
        }
    }
}