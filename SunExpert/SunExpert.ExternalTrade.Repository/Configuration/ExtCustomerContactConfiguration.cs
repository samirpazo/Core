using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.ExternalTrade.Domain.Entity;

namespace SunExpert.ExternalTrade.Repository
{
    internal sealed class ExtCustomerContactConfiguration : EntityTypeConfiguration<ExtCustomerContact>
    {
        public ExtCustomerContactConfiguration() : this("dbo") { }

        public ExtCustomerContactConfiguration(string schema)
        {

            ToTable("ExtCustomerContact", schema);
            HasKey(x => x.CctID);
            Property(x => x.CctID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(
                    i => i.HasName("ExtCustomerContact_I")
                    )
                    .Update(u => u.HasName("ExtCustomerContact_U"))
            );

        }
    }
}
