using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    internal sealed class FrzMaturityFrozenConfiguration : EntityTypeConfiguration<FrzMaturityFrozen>
    {
        public FrzMaturityFrozenConfiguration() : this("dbo") { }

        public FrzMaturityFrozenConfiguration(string schema)
        {
            ToTable("FrzMaturityFrozen", schema);
            HasKey(x => x.FmfID);
            Property(x => x.FmfID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            HasRequired(b => b.FrzfrozenSampling).WithMany(a => a.DataMaturityFrozen).HasForeignKey(b => b.FfsID);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.FrzMaturityFrozen_I")
                    )

                .Update(u =>
                    u.HasName("dbo.FrzMaturityFrozen_U")
                )

            );
        }
    }
}
