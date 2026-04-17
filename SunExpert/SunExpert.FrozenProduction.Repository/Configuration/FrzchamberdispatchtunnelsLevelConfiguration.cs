using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    public sealed class FrzchamberdispatchtunnelsLevelConfiguration : EntityTypeConfiguration<FrzchamberdispatchtunnelsLevel>
    {
        public FrzchamberdispatchtunnelsLevelConfiguration() : this("dbo")
        {

        }

        public FrzchamberdispatchtunnelsLevelConfiguration(string schema)
        {
            ToTable("FrzchamberdispatchtunnelsLevel", schema);
            HasKey(x => x.CdlID);



            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("FrzchamberdispatchtunnelsLevel_I")
                )
            .Update(u => u.HasName("FrzchamberdispatchtunnelsLevel_U"))
            );
        }
    }
}
