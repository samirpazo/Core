using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    internal sealed class FrzSizeFrozenConfiguration : EntityTypeConfiguration<FrzSizeFrozen>
    {
        public FrzSizeFrozenConfiguration() : this("dbo") { }

        public FrzSizeFrozenConfiguration(string schema)
        {
            ToTable("FrzSizeFrozen", schema);
            HasKey(x => x.SzfID);
            Property(x => x.SzfID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            HasRequired(b => b.FrzfrozenSampling).WithMany(a => a.DataSizeFrozen).HasForeignKey(b => b.FfsID);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.FrzSizeFrozen_I")

                    )

                .Update(u =>
                    u.HasName("dbo.FrzSizeFrozen_U")
                )

            );
        }
    }
}
