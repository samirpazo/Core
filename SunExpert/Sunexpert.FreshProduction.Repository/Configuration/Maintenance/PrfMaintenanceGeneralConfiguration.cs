using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Repository.Configuration
{
    internal sealed class PrfMaintenanceGeneralConfiguration : EntityTypeConfiguration<PrfMaintenanceGeneral>
    {
        public PrfMaintenanceGeneralConfiguration() : this("dbo") { }

        public PrfMaintenanceGeneralConfiguration(string schema)
        {
            ToTable("PrfMaintenanceGeneral", schema);
            HasKey(x => x.PrmID);
            Property(x => x.PrmID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);


            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.PrfMaintenanceGeneral_I")
                )

                .Update(u =>
                    u.HasName("dbo.PrfMaintenanceGeneral_U")
                )
            );
        }
    }
}
