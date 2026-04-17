using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.HumanResource.Domain.Entity;

namespace SunExpert.HumanResource.Repository
{
    internal sealed class HmnPublicRecruitmentContactEventConfiguration : EntityTypeConfiguration<HmnPublicRecruitmentContactEvent>
    {
        public HmnPublicRecruitmentContactEventConfiguration() : this("dbo") { }
        public HmnPublicRecruitmentContactEventConfiguration(string schema)
        {
            ToTable("HmnPublicRecruitmentContactEvent", schema);
            HasKey(x => x.EventID);
            Property(x => x.EventID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.HmnPublicRecruitmentContactEvent_I"))            
             .Update(u =>
                u.HasName("dbo.HmnPublicRecruitmentContactEvent_U"))
            );
        }
    }
}