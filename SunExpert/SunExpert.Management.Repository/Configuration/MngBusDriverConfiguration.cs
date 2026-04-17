using System.Data.Entity.ModelConfiguration;
using SunExpert.Management.Domain.Entity;

namespace SunExpert.Management.Repository.Configuration
{
    internal sealed class MngBusDriverConfiguration : EntityTypeConfiguration<MngBusDriver>
    {
        public MngBusDriverConfiguration() : this("dbo")
        {

        }

        public MngBusDriverConfiguration(string schema)
        {
            ToTable("MngBusDriver", schema);
            HasKey(x => x.BdrID);
            MapToStoredProcedures(x =>
           x.Insert(i => i.HasName("dbo.MngBusDriver_I"))
           .Update(u => u.HasName("dbo.MngBusDriver_U")));
        }
    }
}
