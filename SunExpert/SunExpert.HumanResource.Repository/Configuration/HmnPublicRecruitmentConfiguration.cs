using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.HumanResource.Domain.Entity;

namespace SunExpert.HumanResource.Repository
{
    internal sealed class HmnPublicRecruitmentConfiguration : EntityTypeConfiguration<HmnPublicRecruitment>
    {
        public HmnPublicRecruitmentConfiguration() : this("dbo") { }
        public HmnPublicRecruitmentConfiguration(string schema)
        {
            ToTable("HmnPublicRecruitment", schema);
            HasKey(x => x.PmaID);
            Property(x => x.PmaID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.HmnPublicRecruitment_I"))
             .Update(u =>
                u.HasName("dbo.HmnPublicRecruitment_U"))
            );
        }
    }
}