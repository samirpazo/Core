using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.HumanResource.Domain.Entity;

namespace SunExpert.HumanResource.Repository
{
    internal sealed class HmnRequirementApprovalConfiguration : EntityTypeConfiguration<HmnRequirementApproval>
    {
        public HmnRequirementApprovalConfiguration() : this("dbo") { }
        public HmnRequirementApprovalConfiguration(string schema)
        {
            ToTable("HmnRequirementApproval", schema);
            HasKey(x => x.RapID);
            Property(x => x.RapID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.HmnRequirementApproval_I"))            
             .Update(u =>
                u.HasName("dbo.HmnRequirementApproval_U"))
            );
        }
    }
}