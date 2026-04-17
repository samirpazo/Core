using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    internal sealed class FrzBoardingChamberConfiguration : EntityTypeConfiguration<FrzBoardingChamber>
    {
        public FrzBoardingChamberConfiguration() : this("dbo") { }

        public FrzBoardingChamberConfiguration(string schema)
        {
            ToTable("FrzBoardingChamber", schema);
            HasKey(x => x.FbcID);


            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.FrzBoardingChamber_I")
                 )

                .Update(u =>
                    u.HasName("dbo.FrzBoardingChamber_U")
                )

            );
        }
    }
}
