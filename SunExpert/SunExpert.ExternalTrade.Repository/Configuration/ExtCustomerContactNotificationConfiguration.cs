using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.ExternalTrade.Domain.Entity;

namespace SunExpert.ExternalTrade.Repository
{
    internal sealed class ExtCustomerContactNotificationConfiguration : EntityTypeConfiguration<ExtCustomerContactNotification>
    {
        public ExtCustomerContactNotificationConfiguration() : this("dbo") { }

        public ExtCustomerContactNotificationConfiguration(string schema)
        {
            ToTable("ExtCustomerContactNotification", schema);
            HasKey(x => x.CcnID);
            Property(x => x.CcnID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            HasRequired(b => b.ExtCustomerContact).WithMany(b => b.ExtCustomerContactNotifications).HasForeignKey(b => b.CctID);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(
                    i => i.HasName("ExtCustomerContactNotification_I")
                    )
                    .Update(u => u.HasName("ExtCustomerContactNotification_U"))
            );
        }
    }
}
