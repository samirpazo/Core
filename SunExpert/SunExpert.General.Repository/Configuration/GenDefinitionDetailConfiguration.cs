using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.General.Domain;

namespace SunExpert.General.Repository
{
    internal sealed class GenDefinitionDetailConfiguration : EntityTypeConfiguration<GenDefinitionDetail>
    {
        public GenDefinitionDetailConfiguration() : this("dbo") { }
        public GenDefinitionDetailConfiguration(string schema)
        {
            ToTable("GenDefinitionDetail", schema);
            HasKey(x => x.DedID);
            Property(x => x.DedID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.GenDefinitionDetail_I")
                .Parameter(p => p.DefID, "DefID")
                .Parameter(p => p.DedValue, "DedValue")
                .Parameter(p => p.DedDescription, "DedDescription")
                .Parameter(p => p.DedAbbreviation, "DedAbbreviation")
                .Parameter(p => p.DedHelper, "DedHelper")
            //    .Parameter(p => p.DedObservation, "DedObservation")
                .Parameter(p => p.DedFormat, "DedFormat")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                .Parameter(p => p.DedHelper2, "DedHelper2")
            )
            .Update(u =>
                u.HasName("dbo.GenDefinitionDetail_U")
                .Parameter(p => p.DedID, "DedID")
                .Parameter(p => p.DefID, "DefID")
                .Parameter(p => p.DedValue, "DedValue")
                .Parameter(p => p.DedDescription, "DedDescription")
                .Parameter(p => p.DedAbbreviation, "DedAbbreviation")
                .Parameter(p => p.DedHelper, "DedHelper")
                //      .Parameter(p => p.DedObservation, "DedObservation")
                .Parameter(p => p.DedFormat, "DedFormat")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                .Parameter(p => p.DedHelper2, "DedHelper2")
            )
        );
        }
    }
}
