using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.HumanResource.Domain.Entity;

namespace SunExpert.HumanResource.Repository
{
    internal sealed class HmnStaffingRequirementConfiguration : EntityTypeConfiguration<HmnStaffingRequirement>
    {
        public HmnStaffingRequirementConfiguration() : this("dbo") { }
        public HmnStaffingRequirementConfiguration(string schema)
        {
            ToTable("HmnStaffingRequirement", schema);
            HasKey(x => x.ReqID);
            Property(x => x.ReqID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.HmnStaffingRequirement_I"))            
             .Update(u =>
                u.HasName("dbo.HmnStaffingRequirement_U"))
            );
        }
    }
}