using SunExpert.General.Domain.Entity;
using System.Data.Entity.ModelConfiguration;

namespace SunExpert.General.Repository.Configuration
{
    internal sealed class GenObjectAliasConfiguration : EntityTypeConfiguration<GenObjectAlias>
    {
        public GenObjectAliasConfiguration() : this("dbo") { }
        public GenObjectAliasConfiguration(string schema)
        {
            ToTable("GenObjectAlias", schema);
            HasKey(x => x.AlsID);
            //Property(x => x.AlsID).HasDatabaseGeneratedOption(System.ComponentModel.DataAnnotations.Schema.DatabaseGeneratedOption.Identity);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("GenObjectAlias_I"))
                .Update(u => u.HasName("GenObjectAlias_U"))
            );
        }
    }
}
