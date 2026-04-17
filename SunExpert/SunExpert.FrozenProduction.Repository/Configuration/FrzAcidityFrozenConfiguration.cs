using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    internal sealed class FrzAcidityFrozenConfiguration : EntityTypeConfiguration<FrzAcidityFrozen>
    {
        public FrzAcidityFrozenConfiguration() : this("dbo")
        {

        }

        public FrzAcidityFrozenConfiguration(string schema)
        {
            ToTable("FrzAcidityFrozen", schema);
            HasKey(x => x.FafID);
            Property(x => x.FafID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            HasRequired(b => b.FrzfrozenSampling).WithMany(a => a.DataAcidityFrozen).HasForeignKey(b => b.FfsID);


            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.FrzAcidityFrozen_I")
                 )

                .Update(u =>
                    u.HasName("dbo.FrzAcidityFrozen_U")
                )

            );
        }
    }
}
