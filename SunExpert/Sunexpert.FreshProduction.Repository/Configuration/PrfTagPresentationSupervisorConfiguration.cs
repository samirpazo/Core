using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Repository
{
    internal sealed class PrfTagPresentationSupervisorConfiguration : EntityTypeConfiguration<PrfTagPresentationSupervisor>
    {

        public PrfTagPresentationSupervisorConfiguration() : this("dbo") { }

        public PrfTagPresentationSupervisorConfiguration(string schema)
        {
            ToTable("PrfTagPresentationSupervisor", schema);
            HasKey(x => x.TpsID);
            Property(x => x.TpsID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);
            Ignore(x => x.TpsImageName);

            MapToStoredProcedures(x =>
                x.Update(u =>
                    u.HasName("PrfTagPresentationSupervisor_U")
                )
            );

        }

    }
}
