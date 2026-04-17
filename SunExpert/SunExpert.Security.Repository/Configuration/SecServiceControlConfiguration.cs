using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Security.Domain;

namespace SunExpert.Security.Repository
{
    internal sealed class SecServiceControlConfiguration : EntityTypeConfiguration<SecServiceControl>
    {
        public SecServiceControlConfiguration() : this("dbo") { }
        public SecServiceControlConfiguration(string schema)
        {
            ToTable("SecServiceControl", schema);
            HasKey(x => x.SrvID);
            Property(x => x.SrvID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.SecServiceControl_I")
                .Parameter(p => p.SrvName, "SrvName")
            )
            .Update(u =>
                u.HasName("dbo.SecServiceControl_U")
                 .Parameter(p => p.SrvName, "SrvName")
            ));
        }
    }
}
