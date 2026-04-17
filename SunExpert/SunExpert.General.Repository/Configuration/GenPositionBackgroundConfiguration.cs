using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.General.Domain;

namespace SunExpert.General.Repository
{
    internal sealed class GenPositionBackgroundConfiguration : EntityTypeConfiguration<GenPositionBackground>
    {
        public GenPositionBackgroundConfiguration() : this("dbo") { }
        public GenPositionBackgroundConfiguration(string schema)
        {
            ToTable("GenPositionBackground", schema);
            HasKey(x => x.PbgID);
            Property(x => x.PbgID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);


            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.GenPositionBackground_I")
                .Parameter(p => p.PstID, "PstID")
                .Parameter(p => p.TypeBackground, "TypeBackground")
                .Parameter(p => p.PbgDescription, "PbgDescription")
                .Parameter(p => p.PbgPercentage, "PbgPercentage")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID"))
            .Update(u =>
                u.HasName("dbo.GenPositionBackground_U")
                .Parameter(p => p.PbgID, "PbgID")
                .Parameter(p => p.PstID, "PstID")
                .Parameter(p => p.TypeBackground, "TypeBackground")
                .Parameter(p => p.PbgDescription, "PbgDescription")
                .Parameter(p => p.PbgPercentage, "PbgPercentage")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                ));
        }
    }
}
