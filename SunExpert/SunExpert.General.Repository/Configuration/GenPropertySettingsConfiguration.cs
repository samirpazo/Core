using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.General.Domain;

namespace SunExpert.General.Repository
{
    internal sealed class GenPropertySettingsConfiguration : EntityTypeConfiguration<GenPropertySettings>
    {
        public GenPropertySettingsConfiguration() : this("dbo") { }
        public GenPropertySettingsConfiguration(string schema)
        {
            ToTable("GenPropertySettings", schema);
            HasKey(x => x.ProID);
            Property(x => x.ProID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);


            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.GenPropertySettings_I")
                .Parameter(p => p.ObjectType, "ObjectType")
                .Parameter(p => p.ProTableName, "ProTableName")
                .Parameter(p => p.ProName, "ProName")
                .Parameter(p => p.TypeValue, "TypeValue")
                .Parameter(p => p.ProDescription, "ProDescription")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID"))
            .Update(u =>
                u.HasName("dbo.GenPropertySettings_U")
                 .Parameter(p => p.ProID, "ProID")
                .Parameter(p => p.ObjectType, "ObjectType")
                .Parameter(p => p.ProTableName, "ProTableName")
                .Parameter(p => p.ProName, "ProName")
                .Parameter(p => p.TypeValue, "TypeValue")
                .Parameter(p => p.ProDescription, "ProDescription")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")));
        }
    }
}
