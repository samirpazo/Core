using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.ExternalTrade.Domain.Entity;

namespace SunExpert.ExternalTrade.Repository
{
    internal sealed class ExtCustomerContactEmailConfiguration : EntityTypeConfiguration<ExtCustomerContactEmail>
    {
        public ExtCustomerContactEmailConfiguration() : this("dbo") { }

        public ExtCustomerContactEmailConfiguration(string schema)
        {
            ToTable("ExtCustomerContactEmail");
            HasKey(x => x.CceID);
            Property(x => x.CceID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            HasRequired(b => b.ExtCustomerContact).WithMany(b => b.ExtCustomerContactEmails).HasForeignKey(b => b.CctID);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("ExtCustomerContactEmail_I")
                )
                .Update(u =>
                    u.HasName("ExtCustomerContactEmail_U")
                )
            );
        }
    }
}
