using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    internal sealed class FrzConditioningRoleConfiguration : EntityTypeConfiguration<FrzConditioningRole>
    {
        public FrzConditioningRoleConfiguration() : this("dbo")
        {

        }

        public FrzConditioningRoleConfiguration(string schema)
        {
            ToTable("FrzConditioningRole", schema);
            HasKey(x => x.CrlID);
            Property(x => x.CrlID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.FrzConditioningRole_I")
                 )

                .Update(u =>
                    u.HasName("dbo.FrzConditioningRole_U")
                )

            );
        }
    }
}
