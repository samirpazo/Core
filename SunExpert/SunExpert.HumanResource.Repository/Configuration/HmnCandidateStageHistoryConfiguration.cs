using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.HumanResource.Domain.Entity;

namespace SunExpert.HumanResource.Repository
{
    internal sealed class HmnCandidateStageHistoryConfiguration : EntityTypeConfiguration<HmnCandidateStageHistory>
    {
        public HmnCandidateStageHistoryConfiguration() : this("dbo") { }
        public HmnCandidateStageHistoryConfiguration(string schema)
        {
            ToTable("HmnCandidateStageHistory", schema);
            HasKey(x => x.CshID);
            Property(x => x.CshID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
        }
    }
}
