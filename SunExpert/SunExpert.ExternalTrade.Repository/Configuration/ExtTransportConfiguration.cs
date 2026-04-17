using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.ExternalTrade.Domain.Entity;

namespace SunExpert.ExternalTrade.Repository
{
    internal sealed class ExtShipConfiguration : EntityTypeConfiguration<ExtTransport>
    {

        public ExtShipConfiguration() : this("dbo") { }

        public ExtShipConfiguration(string schema)
        {
            ToTable("ExtTransport", schema);
            HasKey(x => x.TrpID);
            Property(x => x.TrpID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            Property(x => x.TrpName).HasMaxLength(128);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                        i.HasName("dbo.ExtTransport_I")
                    )
                .Update(u =>
                        u.HasName("dbo.ExtTransport_U")
                    )
            );
        }

    }
}
