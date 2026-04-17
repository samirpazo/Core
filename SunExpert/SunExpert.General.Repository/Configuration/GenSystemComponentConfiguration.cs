using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.General.Domain.Entity;

namespace SunExpert.General.Repository.Configuration
{
    public class GenSystemComponentConfiguration : EntityTypeConfiguration<GenSystemComponent>
    {
        public GenSystemComponentConfiguration() : this("dbo") { }
        public GenSystemComponentConfiguration(string schema)
        {
            ToTable("GenGenSystemComponent", schema);
            HasKey(x => x.ComID);
            Property(x => x.ComID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);


            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.GenSystemComponent_I")
                .Parameter(p => p.ComCode, "ComCode")
                .Parameter(p => p.ComName, "ComName")
                .Parameter(p => p.SysID, "SysID")
                .Parameter(p => p.ComStatus, "ComStatus")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID"))
            .Update(u =>
                u.HasName("dbo.GenSystemComponent_U")
                 .Parameter(p => p.ComID, "ComID")
                  .Parameter(p => p.ComCode, "ComCode")
                .Parameter(p => p.ComName, "ComName")
                .Parameter(p => p.SysID, "SysID")
                .Parameter(p => p.ComStatus, "ComStatus")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                ));
        }
    }
}