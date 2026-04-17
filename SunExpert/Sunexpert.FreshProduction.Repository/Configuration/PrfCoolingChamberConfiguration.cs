using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Repository
{
    internal sealed class PrfCoolingChamberConfiguration : EntityTypeConfiguration<PrfCoolingChamber>
    {

        public PrfCoolingChamberConfiguration() : this("dbo") { }

        public PrfCoolingChamberConfiguration(string schema)
        {
            ToTable("PrfCoolingChamber", schema);
            HasKey(x => x.CocID);
            Property(x => x.CocID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);
            //  Ignore(x => x.CocDateBegin);
            Ignore(x => x.CocDateEnd);


            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.PrfCoolingChamber_I")
                    .Parameter(p => p.PltID, "PltID")
                    .Parameter(p => p.ChaID, "ChaID")
                    .Parameter(p => p.CocStatus, "CocStatus")
                    .Parameter(p => p.SecStatus, "SecStatus")
                    .Parameter(p => p.UsrCreateID, "UsrCreateID")
                    .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                )
                .Update(u =>
                    u.HasName("dbo.PrfCoolingChamber_U")
                    .Parameter(p => p.CocID, "CocID")
                    .Parameter(p => p.PltID, "PltID")
                    .Parameter(p => p.ChaID, "ChaID")
                    .Parameter(p => p.CocStatus, "CocStatus")
                    .Parameter(p => p.SecStatus, "SecStatus")
                    .Parameter(p => p.UsrCreateID, "UsrCreateID")
                    .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                   )

            );
        }


    }
}
