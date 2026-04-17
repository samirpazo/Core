using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.HumanResource.Domain.Entity;

namespace SunExpert.HumanResource.Repository
{
    internal sealed class HmnRecruitmentProcessConfiguration : EntityTypeConfiguration<HmnRecruitmentProcess>
    {
        public HmnRecruitmentProcessConfiguration() : this("dbo") { }
        public HmnRecruitmentProcessConfiguration(string schema)
        {
            ToTable("HmnRecruitmentProcess", schema);
            HasKey(x => x.RprID);
            Property(x => x.RprID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.HmnRecruitmentProcess_I"))            
             .Update(u =>
                u.HasName("dbo.HmnRecruitmentProcess_U"))
            );
        }
    }
}
