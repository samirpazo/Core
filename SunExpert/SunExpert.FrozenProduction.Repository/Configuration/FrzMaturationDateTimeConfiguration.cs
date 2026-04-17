using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    public sealed class FrzMaturationDateTimeConfiguration : EntityTypeConfiguration<FrzMaturationDateTime>
    {
        public FrzMaturationDateTimeConfiguration() : this("dbo")
        {

        }

        public FrzMaturationDateTimeConfiguration(string schema)
        {
            ToTable("FrzMaturationDateTime", schema);
            HasKey(x => x.FdtID);
            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.FrzMaturationDateTime_I")
                 )

                .Update(u =>
                    u.HasName("dbo.FrzMaturationDateTime_U")
                )

            );
        }
    }
}
