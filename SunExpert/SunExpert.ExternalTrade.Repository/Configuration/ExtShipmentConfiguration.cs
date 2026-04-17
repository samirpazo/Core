using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.ExternalTrade.Domain.Entity;

namespace SunExpert.ExternalTrade.Repository
{
    internal sealed class ExtShipmentConfiguration : EntityTypeConfiguration<ExtShipment>
    {
        public ExtShipmentConfiguration() : this("dbo") { }


        public ExtShipmentConfiguration(string schema)
        {
            ToTable("ExtShipment", schema);
            HasKey(x => x.EspID);
            Property(x => x.EspID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                        i.HasName("dbo.ExtShipment_I")
                    )
                .Update(u =>
                        u.HasName("dbo.ExtShipment_U")
                    )
            );
        }
    }
}
