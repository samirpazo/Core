using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    public sealed class FrzTypeCutPackingConfiguration : EntityTypeConfiguration<FrzTypeCutPacking>
    {
        public FrzTypeCutPackingConfiguration() : this("dbo") { }

        public FrzTypeCutPackingConfiguration(string schem)
        {
            ToTable("FrzTypeCutPacking");
            HasKey(x => x.TcpID);
            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("FrzTypeCutPacking_I")
                )
            .Update(u =>
                u.HasName("FrzTypeCutPacking_U")
               )
            );
        }
    }
}
