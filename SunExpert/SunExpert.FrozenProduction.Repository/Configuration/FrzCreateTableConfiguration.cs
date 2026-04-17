using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    internal class FrzCreateTableConfiguration : EntityTypeConfiguration<FrzCreateTable>
    {
        public FrzCreateTableConfiguration() : this("dbo") { }

        public FrzCreateTableConfiguration(string schema)
        {
            ToTable("FrzCreateTable", schema);
            HasKey(x => x.CttID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("FrzCreateTable_I")
                )
                .Update(u =>
                    u.HasName("FrzCreateTable_U")
                )
            );
        }
    }
}
