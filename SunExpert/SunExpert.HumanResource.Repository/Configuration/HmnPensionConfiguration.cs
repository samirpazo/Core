using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.HumanResource.Domain;

namespace SunExpert.HumanResource.Repository
{
    internal sealed class HmnPensionConfiguration : EntityTypeConfiguration<HmnPension>
    {
        public HmnPensionConfiguration() : this("dbo") { }
        public HmnPensionConfiguration(string schema)
        {
            ToTable("HmnPension", schema);
            HasKey(x => x.PsnID);
            Property(x => x.PsnID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.HmnPension_I"))
            .Update(u =>
                u.HasName("dbo.HmnPension_U"))
            );
        }
    }
}




