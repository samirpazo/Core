using System.Data.Entity.ModelConfiguration;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository.Configuration
{
    internal sealed class TasGroupZonConfiguration : EntityTypeConfiguration<TasGroupZon>
    {

        public TasGroupZonConfiguration() : this("dbo") { }
        public TasGroupZonConfiguration(string schema)
        {
            ToTable("TasGroupZon", schema);
            HasKey(x => x.GznID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.TasGroupZon_I")
                )
                .Update(u =>
                    u.HasName("dbo.TasGroupZon_U")
                )
            );
        }
    }
}
