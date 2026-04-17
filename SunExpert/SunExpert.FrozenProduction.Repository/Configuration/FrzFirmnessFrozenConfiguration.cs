using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    public sealed class FrzFirmnessFrozenConfiguration : EntityTypeConfiguration<FrzFirmnessFrozen>
    {
        public FrzFirmnessFrozenConfiguration() : this("dbo") { }

        public FrzFirmnessFrozenConfiguration(string schema)
        {
            ToTable("FrzFirmnessFrozen", schema);
            HasKey(x => x.FffID);
            Property(x => x.FffID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            HasRequired(b => b.FrzfrozenSampling).WithMany(a => a.DataFirmnessFrozen).HasForeignKey(b => b.FfsID);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.FrzFirmnessFrozen_I")

                    )

                .Update(u =>
                    u.HasName("dbo.FrzFirmnessFrozen_U")
                )

            );
        }
    }
}
