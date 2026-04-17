using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.General.Domain;

namespace SunExpert.General.Repository
{
    internal sealed class GenDefinitionConfiguration : EntityTypeConfiguration<GenDefinition>
    {
        public GenDefinitionConfiguration() : this("dbo") { }
        public GenDefinitionConfiguration(string schema)
        {
            ToTable("GenDefinition", schema);
            HasKey(x => x.DefID);
            Property(x => x.DefID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            HasMany(e => e.GenDefinitionDetail).WithRequired(e => e.GenDefinition);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.GenDefinition_I")
                .Parameter(p => p.DefDescription, "DefDescription")
                 .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
            )
            .Update(u =>
                u.HasName("dbo.GenDefinition_U")
                .Parameter(p => p.DefID, "DefID")
                .Parameter(p => p.DefDescription, "DefDescription")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
            )
        );
        }
    }
}
