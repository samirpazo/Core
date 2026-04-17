using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Security.Domain;

namespace SunExpert.Security.Repository
{
    internal sealed class SecUserOptionPayrollConfiguration : EntityTypeConfiguration<SecUserOptionPayroll>
    {
        public SecUserOptionPayrollConfiguration() : this("dbo") { }
        public SecUserOptionPayrollConfiguration(string schema)
        {
            ToTable("SecUserOptionPayroll", schema);
            HasKey(x => x.UopID);
            Property(x => x.UopID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                 x.Insert(i =>
                     i.HasName("dbo.SecUserOptionPayroll_I")
                     .Parameter(p => p.UsoID, "UsoID")
                     .Parameter(p => p.TypePayroll, "TypePayroll")
                     .Parameter(p => p.UsrCreateID, "UsrCreateID")
                 )
                 .Update(u =>
                     u.HasName("dbo.SecUserOptionPayroll_U")
                     .Parameter(p => p.UopID, "UopID")
                     .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                     .Parameter(p => p.SecStatus, "SecStatus")
                 ));
        }
    }
}
