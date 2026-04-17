using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    internal sealed class FrzMaturationStateConfiguration : EntityTypeConfiguration<FrzMaturationState>
    {
        public FrzMaturationStateConfiguration() : this("dbo") { }

        public FrzMaturationStateConfiguration(string schema)
        {
            ToTable("FrzMaturationState");
            HasKey(x => x.MtsID);
            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("FrzMaturationState_I")
                )
            .Update(u =>
                u.HasName("FrzMaturationState_U")
               )
            );
        }
    }
}
