using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain.Entity.Maintenance;

namespace Sunexpert.FreshProduction.Repository.Configuration.Maintenance
{
    internal sealed class MaintenanceZonLocationConfiguration : EntityTypeConfiguration<MaintenanceZonLocation>
    {
        public MaintenanceZonLocationConfiguration() : this("dbo") { }

        public MaintenanceZonLocationConfiguration(string schema)
        {
            ToTable("MaintenanceZonLocation", schema);
            HasKey(x => x.ZliID);
            Property(x => x.ZliID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);


            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.MaintenanceZonLocation_I")
                )

                .Update(u =>
                    u.HasName("dbo.MaintenanceZonLocation_U")
                )
            );
        }
    }
}
