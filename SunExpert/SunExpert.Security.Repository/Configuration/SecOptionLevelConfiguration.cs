using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Security.Domain;

namespace SunExpert.Security.Repository
{
    internal sealed class SecOptionLevelConfiguration : EntityTypeConfiguration<SecOptionLevel>
    {
        public SecOptionLevelConfiguration() : this("dbo") { }
        public SecOptionLevelConfiguration(string schema)
        {
            ToTable("SecOptionLevel", schema);
            HasKey(x => x.OlvID);
            Property(x => x.OlvID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            //HasMany(e => e.SecUserOptionLevel).WithRequired(e => e.SecOptionLevel).HasForeignKey(e => e.OlvID);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.SecOptionLevel_I")
                .Parameter(p => p.OptID, "OptID")
                .Parameter(p => p.TypeLevel, "TypeLevel")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
            )
            .Update(u =>
                u.HasName("dbo.SecOptionLevel_U")
                .Parameter(p => p.OlvID, "OlvID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                .Parameter(p => p.SecStatus, "SecStatus")
            ));
        }
    }
}
