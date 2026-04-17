using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Security.Domain;

namespace SunExpert.Security.Repository
{
    internal sealed class SecOptionTransactionConfiguration : EntityTypeConfiguration<SecOptionTransaction>
    {
        public SecOptionTransactionConfiguration() : this("dbo") { }
        public SecOptionTransactionConfiguration(string schema)
        {
            ToTable("SecOptionTransaction", schema);
            HasKey(x => x.OttID);
            Property(x => x.OttID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            //HasMany(e => e.SecUserOptionTransaction).WithRequired(e => e.SecOptionTransaction);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
              x.Insert(i =>
                  i.HasName("dbo.SecOptionTransaction_I")
                  .Parameter(p => p.OptID, "OptID")
                  .Parameter(p => p.TypeOperation, "TypeOperation")
                  .Parameter(p => p.UsrCreateID, "UsrCreateID")
              )
              .Update(u =>
                  u.HasName("dbo.SecOptionTransaction_U")
                  .Parameter(p => p.OttID, "OttID")
                  .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                  .Parameter(p => p.SecStatus, "SecStatus")
              ));
        }
    }
}
