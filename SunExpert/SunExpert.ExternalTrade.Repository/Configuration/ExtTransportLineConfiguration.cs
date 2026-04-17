using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.ExternalTrade.Domain.Entity;

namespace SunExpert.ExternalTrade.Repository
{
    internal sealed class ExtShippingConfiguration : EntityTypeConfiguration<ExtTransportLine>
    {

        public ExtShippingConfiguration() : this("dbo") { }

        public ExtShippingConfiguration(string schema)
        {
            ToTable("ExtTransportLine", schema);
            HasKey(x => x.TrlID);
            Property(x => x.TrlID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            Property(x => x.TrlName).HasMaxLength(128);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                        i.HasName("dbo.ExtTransportLine_I")
                    )
                .Update(u =>
                        u.HasName("dbo.ExtTransportLine_U")
                    )
            );
        }

    }
}
