using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    internal sealed class FrzBrixFrozenConfiguration : EntityTypeConfiguration<FrzBrixFrozen>
    {
        public FrzBrixFrozenConfiguration() : this("dbo") { }

        public FrzBrixFrozenConfiguration(string schema)
        {
            ToTable("FrzBrixFrozen", schema);
            HasKey(x => x.FbfID);
            Property(x => x.FbfID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            HasRequired(b => b.FrzfrozenSampling).WithMany(a => a.DataBrixFrozen).HasForeignKey(b => b.FfsID);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.FrzBrixFrozen_I")

                    )

                .Update(u =>
                    u.HasName("dbo.FrzBrixFrozen_U")
                )

            );
        }
    }
}
