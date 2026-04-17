using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.ExternalTrade.Domain.Entity;

namespace SunExpert.ExternalTrade.Repository
{
    internal sealed class ExtTypeTransportLineConfiguration : EntityTypeConfiguration<ExtTypeTransportLine>
    {

        public ExtTypeTransportLineConfiguration() : this("dbo") { }

        public ExtTypeTransportLineConfiguration(string schema)
        {
            ToTable("ExtTypeTransportLine", schema);
            HasKey(x => x.TtlID);
            Property(x => x.TtlID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            Property(x => x.TtlName).HasMaxLength(128);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                        i.HasName("dbo.ExtTypeTransportLine_I")
                    )
                .Update(u =>
                        u.HasName("dbo.ExtTypeTransportLine_U")
                    )
            );
        }

    }
}
