using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    internal sealed class FrzColorFrozenConfiguration : EntityTypeConfiguration<FrzColorFrozen>
    {
        public FrzColorFrozenConfiguration() : this("dbo") { }

        public FrzColorFrozenConfiguration(string schema)
        {
            ToTable("FrzColorFrozen", schema);
            HasKey(x => x.FcfID);
            Property(x => x.FcfID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            HasRequired(b => b.FrzfrozenSampling).WithMany(a => a.DataColorFrozen).HasForeignKey(b => b.FfsID);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.FrzColorFrozen_I")
                    )

                .Update(u =>
                    u.HasName("dbo.FrzColorFrozen_U")
                )

            );
        }
    }
}
