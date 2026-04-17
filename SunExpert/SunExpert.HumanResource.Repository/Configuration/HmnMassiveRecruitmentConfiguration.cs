using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.HumanResource.Domain.Entity;

namespace SunExpert.HumanResource.Repository
{
    internal sealed class HmnMassiveRecruitmentConfiguration : EntityTypeConfiguration<HmnMassiveRecruitment>
    {
        public HmnMassiveRecruitmentConfiguration() : this("dbo") { }
        public HmnMassiveRecruitmentConfiguration(string schema)
        {
            ToTable("HmnMassiveRecruitment", schema);
            HasKey(x => x.MrcID);
            Property(x => x.MrcID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.HmnMassiveRecruitment_I"))            
             .Update(u =>
                u.HasName("dbo.HmnMassiveRecruitment_U"))
            );
        }
    }
}
