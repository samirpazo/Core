using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Repository.Configuration
{
    internal sealed class PrIncidenceContainerConfiguration : EntityTypeConfiguration<PrfIncidenceContainer>
    {
        public PrIncidenceContainerConfiguration() : this("dbo") { }

        public PrIncidenceContainerConfiguration(string schema)
        {
            ToTable("PrIncidenceContainerConfiguration", schema);
            HasKey(x => x.IncID);
            Property(x => x.IncID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);



            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.PrfIncidenceContainer_I")

                )
            .Update(u =>
                u.HasName("dbo.PrfIncidenceContainer_U")

               )
            );
        }
    }
}

