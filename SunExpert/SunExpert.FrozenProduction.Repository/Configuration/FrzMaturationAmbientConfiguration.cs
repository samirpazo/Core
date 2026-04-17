using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    public sealed class FrzMaturationAmbientConfiguration : EntityTypeConfiguration<FrzMaturationAmbient>
    {
        public FrzMaturationAmbientConfiguration() : this("dbo") { }

        public FrzMaturationAmbientConfiguration(string schema)
        {
            ToTable("FrzAmbientMaturation");
            HasKey(x => x.MamID);
            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("FrzAmbientMaturation_I")
                )
            .Update(u =>
                u.HasName("FrzAmbientMaturation_U")
               )
            );
        }
    }
}
