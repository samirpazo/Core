using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.General.Domain.Entity;

namespace SunExpert.General.Repository.Configuration
{
    public class GenZoneCompanyConfiguration : EntityTypeConfiguration<GenZoneCompany>
    {
        public GenZoneCompanyConfiguration() : this("dbo") { }
        public GenZoneCompanyConfiguration(string schema)
        {
            ToTable("GenZoneCompany", schema);
            HasKey(x => x.ZncID);
            Property(x => x.ZncID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);


            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.GenZoneCompany_I")
                .Parameter(p => p.ZncCode, "ZncCode")
                .Parameter(p => p.ZncName, "ZncName")
                .Parameter(p => p.ZncStatus, "ZncStatus")
                .Parameter(p => p.CceID, "CceID")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID"))
            .Update(u =>
                u.HasName("dbo.GenZoneCompany_U")
                 .Parameter(p => p.ZncID, "ZncID")
                   .Parameter(p => p.ZncCode, "ZncCode")
                .Parameter(p => p.ZncName, "ZncName")
                .Parameter(p => p.ZncStatus, "ZncStatus")
                 .Parameter(p => p.CceID, "CceID")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                ));
        }
    }
}