using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    internal sealed class FrzDollTableConfiguration : EntityTypeConfiguration<FrzDollTable>
    {
        public FrzDollTableConfiguration() : this("dbo") { }

        public FrzDollTableConfiguration(string schema)
        {
            ToTable("FrzDollTable", schema);
            HasKey(x => x.DtbID);
            Property(x => x.DtbID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.FrzDollTable_I")

                    )

                .Update(u =>
                    u.HasName("dbo.FrzDollTable_U")
                )

            );
        }
    }
}
