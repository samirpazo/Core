using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    internal sealed class FrzPackingWorkStationRolesDetailConfiguration : EntityTypeConfiguration<FrzPackingWorkStationRolesDetail>
    {
        public FrzPackingWorkStationRolesDetailConfiguration() : this("dbo") { }

        public FrzPackingWorkStationRolesDetailConfiguration(string schema)
        {
            ToTable("FrzPackingWorkStationRolesDetail", schema);
            HasKey(x => x.SrdID);
            HasRequired(b => b.FrzPackingWorkStationRoles).WithMany(a => a.FrzPackingWorkStationRolesDetail).HasForeignKey<int>(b => (int)b.WsrID);


            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("FrzPackingWorkStationRolesDetail_I")
                )
                .Update(u =>
                    u.HasName("FrzPackingWorkStationRolesDetail_U")
                )
            );
        }
    }
}
