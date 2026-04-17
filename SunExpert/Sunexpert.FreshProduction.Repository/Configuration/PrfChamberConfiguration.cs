using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Repository
{
    internal sealed class PrfChamberConfiguration : EntityTypeConfiguration<PrfChamber>
    {

        public PrfChamberConfiguration() : this("dbo") { }

        public PrfChamberConfiguration(string schema)
        {
            ToTable("PrfChamber", schema);
            HasKey(x => x.ChaID);
            Property(x => x.ChaID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);


            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.PrfChamber_I")
                    .Parameter(p => p.ChaDescription, "ChaDescription")
                    .Parameter(p => p.ChaStatus, "ChaStatus")
                    .Parameter(p => p.SecStatus, "SecStatus")
                    .Parameter(p => p.UsrCreateID, "UsrCreateID")
                    .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                )
                .Update(u =>
                    u.HasName("dbo.PrfChamber_U")
                    .Parameter(p => p.ChaID, "ChaID")
                    .Parameter(p => p.ChaStatus, "ChaStatus")
                    .Parameter(p => p.ChaDescription, "ChaDescription")
                    .Parameter(p => p.SecStatus, "SecStatus")
                    .Parameter(p => p.UsrCreateID, "UsrCreateID")
                    .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                   )

            );
        }

    }
}
