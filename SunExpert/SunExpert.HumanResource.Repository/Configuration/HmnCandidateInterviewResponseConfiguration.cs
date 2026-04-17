using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.HumanResource.Domain.Entity;

namespace SunExpert.HumanResource.Repository
{
    internal sealed class HmnCandidateInterviewResponseConfiguration : EntityTypeConfiguration<HmnCandidateInterviewResponse>
    {
        public HmnCandidateInterviewResponseConfiguration() : this("dbo") { }
        public HmnCandidateInterviewResponseConfiguration(string schema)
        {
            ToTable("HmnCandidateInterviewResponse", schema);
            HasKey(x => x.CirID);
            Property(x => x.CirID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
        }
    }
}
