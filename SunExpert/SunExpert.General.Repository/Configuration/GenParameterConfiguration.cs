using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.General.Domain;

namespace SunExpert.General.Repository
{
    internal sealed class GenParameterConfiguration : EntityTypeConfiguration<GenParameter>
    {
        public GenParameterConfiguration() : this("dbo") { }
        public GenParameterConfiguration(string schema)
        {
            ToTable("GenParameter", schema);
            HasKey(x => x.PrmID);
            Property(x => x.PrmID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.GenParameter_I")
                .Parameter(p => p.PrmName, "PrmName")
                .Parameter(p => p.PrmDescription, "PrmDescription")
                .Parameter(p => p.TypeValue, "TypeValue")
                .Parameter(p => p.PrmValue, "PrmValue")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
            )
            .Update(u =>
                u.HasName("dbo.GenParameter_U")
                .Parameter(p => p.PrmID, "PrmID")
                .Parameter(p => p.PrmName, "PrmName")
                .Parameter(p => p.PrmDescription, "PrmDescription")
                .Parameter(p => p.TypeValue, "TypeValue")
                .Parameter(p => p.PrmValue, "PrmValue")
                 .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
            )
        );
        }
    }
}
