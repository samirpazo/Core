using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    internal sealed class FrzProcessRegistrationConfiguration : EntityTypeConfiguration<FrzProcessRegistration>
    {
        public FrzProcessRegistrationConfiguration() : this("dbo") { }

        public FrzProcessRegistrationConfiguration(string schema)
        {
            ToTable("FrzProcessRegistration", schema);
            HasKey(x => x.FprID);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);


            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.FrzProcessRegistration_I")
                )
            .Update(u =>
                u.HasName("dbo.FrzProcessRegistration_U")
               )
            );
        }
    }
}
