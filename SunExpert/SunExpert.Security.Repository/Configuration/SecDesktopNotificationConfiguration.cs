
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Security.Domain.Entity;

namespace SunExpert.Security.Repository.Configuration
{
    public class SecDesktopNotificationConfiguration : EntityTypeConfiguration<SecDesktopNotification>
    {
        public SecDesktopNotificationConfiguration() : this("dbo") { }
        public SecDesktopNotificationConfiguration(string schema)
        {
            ToTable("SecDesktopNotification", schema);
            HasKey(x => x.SdnID);
            Property(x => x.SdnID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("SecDesktopNotification_I")

            )
            .Update(u =>
                u.HasName("SecDesktopNotification_U")

            )
        );
        }
    }
}
