using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    public sealed class FrzTasteFrozenConfiguration : EntityTypeConfiguration<FrzTasteFrozen>
    {
        public FrzTasteFrozenConfiguration() : this("dbo") { }

        public FrzTasteFrozenConfiguration(string schema)
        {
            ToTable("FrzTasteFrozen", schema);
            HasKey(x => x.FtfID);
            Property(x => x.FtfID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            HasRequired(b => b.FrzfrozenSampling).WithMany(a => a.DataTasteFrozen).HasForeignKey(b => b.FfsID);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.FrzTasteFrozen_I")

                    )

                .Update(u =>
                    u.HasName("dbo.FrzTasteFrozen_U")
                )

            );
        }
    }
}
