using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.General.Domain;

namespace SunExpert.General.Repository
{
    internal sealed class GenPositionReportConfiguration : EntityTypeConfiguration<GenPositionReport>
    {
        public GenPositionReportConfiguration() : this("dbo") { }
        public GenPositionReportConfiguration(string schema)
        {
            ToTable("GenPositionReport", schema);
            HasKey(x => x.RppID);
            Property(x => x.RppID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);


            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);


            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.GenPositionReport_I")
                .Parameter(p => p.RppDescription, "RppDescription")
                .Parameter(p => p.PstID, "PstID")
                .Parameter(p => p.RppUsers, "RppUsers")
                //.Parameter(p => p.PstFrequency, "PstFrequency")
                .Parameter(p => p.SecStatus, "SecStatus")
                   .Parameter(p => p.RppStatus, "RppStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID"))
            .Update(u =>
                u.HasName("dbo.GenPositionReport_U")
                .Parameter(p => p.RppID, "RppID")
                .Parameter(p => p.RppDescription, "RppDescription")
                .Parameter(p => p.PstID, "PstID")
                .Parameter(p => p.RppUsers, "RppUsers")
                //.Parameter(p => p.PstFrequency, "PstFrequency")
                .Parameter(p => p.SecStatus, "SecStatus")
                   .Parameter(p => p.RppStatus, "RppStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                ));
        }
    }
}
