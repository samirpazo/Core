using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    public sealed class FrzPhFrozenConfiguration : EntityTypeConfiguration<FrzPhFrozen>
    {
        public FrzPhFrozenConfiguration() : this("dbo") { }

        public FrzPhFrozenConfiguration(string schema)
        {
            ToTable("FrzPhFrozen", schema);
            HasKey(x => x.FpfID);
            Property(x => x.FpfID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            HasRequired(b => b.FrzfrozenSampling).WithMany(a => a.DataPhFrozen).HasForeignKey(b => b.FfsID);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.FrzPhFrozen_I")

                    )

                .Update(u =>
                    u.HasName("dbo.FrzPhFrozen_U")
                )

            );
        }
    }
}
