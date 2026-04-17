using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Security.Domain;

namespace SunExpert.Security.Repository
{
    internal sealed class SecUserOptionTransactionConfiguration : EntityTypeConfiguration<SecUserOptionTransaction>
    {
        public SecUserOptionTransactionConfiguration() : this("dbo") { }
        public SecUserOptionTransactionConfiguration(string schema)
        {
            ToTable("SecUserOptionTransaction", schema);
            HasKey(x => x.UotID);
            Property(x => x.UotID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                 x.Insert(i =>
                     i.HasName("dbo.SecUserOptionTransaction_I")
                     .Parameter(p => p.UsoID, "UsoID")
                     .Parameter(p => p.TypeOperation, "TypeOperation")
                     .Parameter(p => p.UsrCreateID, "UsrCreateID")
                 )
                 .Update(u =>
                     u.HasName("dbo.SecUserOptionTransaction_U")
                     .Parameter(p => p.UotID, "UotID")
                     .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                     .Parameter(p => p.SecStatus, "SecStatus")
                 ));
        }
    }
}
