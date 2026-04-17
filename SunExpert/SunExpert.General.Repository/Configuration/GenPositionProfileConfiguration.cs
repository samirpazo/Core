using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.General.Domain;

namespace SunExpert.General.Repository
{
    internal sealed class GenPositionProfileConfiguration : EntityTypeConfiguration<GenPositionProfile>
    {
        public GenPositionProfileConfiguration() : this("dbo") { }
        public GenPositionProfileConfiguration(string schema)
        {
            ToTable("GenPositionProfile", schema);
            HasKey(x => x.PprID);
            Property(x => x.PprID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);


            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);


            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.GenPositionProfile_I")
                 .Parameter(p => p.PstID, "PstID")
                .Parameter(p => p.TypeProfile, "TypeProfile")
                .Parameter(p => p.PprDescription, "PprDescription")
                .Parameter(p => p.PprQualificationValue, "PprQualificationValue")
                .Parameter(p => p.PprQualificationDescription, "PprQualificationDescription")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID"))
            .Update(u =>
                u.HasName("dbo.GenPositionProfile_U")
                .Parameter(p => p.PprID, "PprID")
                 .Parameter(p => p.PstID, "PstID")
                .Parameter(p => p.TypeProfile, "TypeProfile")
                .Parameter(p => p.PprDescription, "PprDescription")
                .Parameter(p => p.PprQualificationValue, "PprQualificationValue")
                .Parameter(p => p.PprQualificationDescription, "PprQualificationDescription")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                ));
        }
    }
}
