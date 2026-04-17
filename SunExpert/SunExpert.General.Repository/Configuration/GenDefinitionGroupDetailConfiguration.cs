using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.General.Domain;

namespace SunExpert.General.Repository
{
    internal sealed class GenDefinitionGroupDetailConfiguration : EntityTypeConfiguration<GenDefinitionGroupDetail>
    {
        public GenDefinitionGroupDetailConfiguration() : this("dbo") { }
        public GenDefinitionGroupDetailConfiguration(string schema)
        {
            ToTable("GenDefinitionGroupDetail", schema);
            HasKey(x => x.DgdID);
            Property(x => x.DgdID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);



            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.GenDefinitionGroupDetail_I")
                .Parameter(p => p.DgrID, "DgrID")
                .Parameter(p => p.DedID, "DedID")
                .Parameter(p => p.SecStatus, "SecStatus")
                 .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
            )
            .Update(u =>
                u.HasName("dbo.GenDefinitionGroupDetail_U")
                .Parameter(p => p.DgdID, "DgdID")
                .Parameter(p => p.DgrID, "DgrID")
                .Parameter(p => p.DedID, "DedID")
                .Parameter(p => p.SecStatus, "SecStatus")
                 .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
            )
        );
        }
    }
}
