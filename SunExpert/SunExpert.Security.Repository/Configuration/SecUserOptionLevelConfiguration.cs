using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Security.Domain;

namespace SunExpert.Security.Repository
{
    internal sealed class SecUserOptionLevelConfiguration : EntityTypeConfiguration<SecUserOptionLevel>
    {
        public SecUserOptionLevelConfiguration() : this("dbo") { }
        public SecUserOptionLevelConfiguration(string schema)
        {
            ToTable("SecUserOptionLevel", schema);
            HasKey(x => x.UolID);
            Property(x => x.UolID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
         x.Insert(i =>
             i.HasName("dbo.SecUserOptionLevel_I")
             .Parameter(p => p.UsoID, "UsoID")
             .Parameter(p => p.TypeLevel, "TypeLevel")
             .Parameter(p => p.UsrCreateID, "UsrCreateID")
         )
         .Update(u =>
             u.HasName("dbo.SecUserOptionLevel_U")
             .Parameter(p => p.UolID, "UolID")
             .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
             .Parameter(p => p.SecStatus, "SecStatus")
         ));
        }
    }
}
