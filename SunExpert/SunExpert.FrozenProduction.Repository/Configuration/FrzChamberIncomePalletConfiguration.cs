using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    internal sealed class FrzChamberIncomePalletConfiguration : EntityTypeConfiguration<FrzChamberIncomePallet>
    {
        public FrzChamberIncomePalletConfiguration() : this("dbo") { }
        public FrzChamberIncomePalletConfiguration(string schema)
        {
            ToTable("FrzChamberIncomePallet", schema);
            HasKey(x => x.CipID);


            //Ignore(x => x.SecCreate);
            //Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.FrzChamberIncomePallet_I")
                 )

                .Update(u =>
                    u.HasName("dbo.FrzChamberIncomePallet_U")
                )

            );
        }



    }
}
