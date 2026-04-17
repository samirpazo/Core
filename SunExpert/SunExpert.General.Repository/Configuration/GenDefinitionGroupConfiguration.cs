using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.General.Domain;

namespace SunExpert.General.Repository
{
    internal sealed class GenDefinitionGroupConfiguration : EntityTypeConfiguration<GenDefinitionGroup>
    {
        public GenDefinitionGroupConfiguration() : this("dbo") { }
        public GenDefinitionGroupConfiguration(string schema)
        {
            ToTable("GenDefinitionGroup", schema);
            HasKey(x => x.DgrID);
            Property(x => x.DgrID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.GenDefinitionGroup_I")
                .Parameter(p => p.DgrDescription, "DgrDescription")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
            )
            .Update(u =>
                u.HasName("dbo.GenDefinitionGroup_U")
                .Parameter(p => p.DgrID, "DgrID")
                .Parameter(p => p.DgrDescription, "DgrDescription")
                .Parameter(p => p.SecStatus, "SecStatus")
                 .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
            )
        );
        }
    }
}
