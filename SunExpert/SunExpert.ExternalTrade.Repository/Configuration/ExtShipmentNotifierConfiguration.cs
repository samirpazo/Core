using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.ExternalTrade.Domain.Entity;

namespace SunExpert.ExternalTrade.Repository
{
    internal sealed class ExtShipmentNotifierConfiguration : EntityTypeConfiguration<ExtShipmentNotifier>
    {
        public ExtShipmentNotifierConfiguration() : this("dbo") { }

        public ExtShipmentNotifierConfiguration(string schema)
        {
            ToTable("ExtShipmentNotifier", schema);
            HasKey(x => x.EsnID);
            Property(x => x.EsnID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            HasRequired(b => b.ExtShipmentData).WithMany(a => a.dataNotifiers).HasForeignKey(b => b.EspID);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                        i.HasName("dbo.ExtShipmentNotifier_I")
                    )
                .Update(u =>
                        u.HasName("dbo.ExtShipmentNotifier_U")
                    )
            );
        }
    }
}
