using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Security.Domain;

namespace SunExpert.Security.Repository
{
    internal sealed class SecUserOptionAreaConfiguration : EntityTypeConfiguration<SecUserOptionArea>
    {
        public SecUserOptionAreaConfiguration() : this("dbo") { }
        public SecUserOptionAreaConfiguration(string schema)
        {
            ToTable("SecUserOptionArea", schema);
            HasKey(x => x.UoaID);
            Property(x => x.UoaID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                 x.Insert(i =>
                     i.HasName("dbo.SecUserOptionArea_I")
                     .Parameter(p => p.UsoID, "UsoID")
                     .Parameter(p => p.AreID, "AreID")
                     .Parameter(p => p.UsrCreateID, "UsrCreateID")
                 )
                 .Update(u =>
                     u.HasName("dbo.SecUserOptionArea_U")
                     .Parameter(p => p.UoaID, "UoaID")
                     .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                     .Parameter(p => p.SecStatus, "SecStatus")
                 ));
        }
    }
}
