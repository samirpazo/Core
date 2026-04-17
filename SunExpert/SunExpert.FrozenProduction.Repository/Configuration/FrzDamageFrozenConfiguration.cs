using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    public sealed class FrzDamageFrozenConfiguration : EntityTypeConfiguration<FrzDamageFrozen>
    {
        public FrzDamageFrozenConfiguration() : this("dbo") { }

        public FrzDamageFrozenConfiguration(string schema)
        {
            ToTable("FrzDamageFrozen", schema);
            HasKey(x => x.FdfID);
            Property(x => x.FdfID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            HasRequired(b => b.FrzfrozenSampling).WithMany(a => a.DataDamageFrozen).HasForeignKey(b => b.FfsID);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.FrzDamageFrozen_I")

                    )

                .Update(u =>
                    u.HasName("dbo.FrzDamageFrozen_U")
                )

            );
        }
    }
}
