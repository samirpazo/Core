using System.Data.Entity.ModelConfiguration;
using SunExpert.Management.Domain.Entity;

namespace SunExpert.Management.Repository.Configuration
{
    internal sealed class MngMonitoringBusConfiguration : EntityTypeConfiguration<MngMonitoringBus>
    {
        public MngMonitoringBusConfiguration() : this("dbo")
        {

        }

        public MngMonitoringBusConfiguration(string schema)
        {
            ToTable("MngMonitoringBus", schema);
            HasKey(x => x.BscID);
            MapToStoredProcedures(x =>
           x.Insert(i => i.HasName("dbo.MngMonitoringBus_I"))
           .Update(u => u.HasName("dbo.MngMonitoringBus_U")));
        }
    }
}
