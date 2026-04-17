using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    public class FrzCtnPermissionsPersonByGroupConfiguration : EntityTypeConfiguration<FrzCtnPermissionsPersonByGroup>
    {
        public FrzCtnPermissionsPersonByGroupConfiguration() : this("dbo") { }

        public FrzCtnPermissionsPersonByGroupConfiguration(string schema)
        {
            ToTable("FrzCtnPermissionsPerson", schema);
            HasKey(x => x.PpgID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("FrzCtnPermissionsPersonByGroup_I")
                )
                .Update(u =>
                    u.HasName("FrzCtnPermissionsPersonByGroup_U")
                )
            );
        }
    }
}
