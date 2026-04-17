using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.HumanResource.Domain;

namespace SunExpert.HumanResource.Repository
{
    internal sealed class HmnHealthConfiguration : EntityTypeConfiguration<HmnHealth>
    {
        public HmnHealthConfiguration() : this("dbo") { }
        public HmnHealthConfiguration(string schema)
        {
            ToTable("HmnHealth", schema);
            HasKey(x => x.HthID);
            Property(x => x.HthID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.HmnHealth_I"))
            .Update(u =>
                u.HasName("dbo.HmnHealth_U"))
            );
        }
    }
}




