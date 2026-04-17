using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.HumanResource.Domain.Entity;

namespace SunExpert.HumanResource.Repository
{
    internal sealed class HmnCandidateProcessConfiguration : EntityTypeConfiguration<HmnCandidateProcess>
    {
        public HmnCandidateProcessConfiguration() : this("dbo") { }
        public HmnCandidateProcessConfiguration(string schema)
        {
            ToTable("HmnCandidateProcess", schema);
            HasKey(x => x.CprID);
            Property(x => x.CprID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.HmnCandidateProcess_I"))            
             .Update(u =>
                u.HasName("dbo.HmnCandidateProcess_U"))
            );
        }
    }
}
