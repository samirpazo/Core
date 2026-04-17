using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Logistics.Domain.Entity;

namespace SunExpert.Logistics.Repository.Configuration
{
    public class LgsSupplierConfiguration : EntityTypeConfiguration<LgsSupplier>
    {
        public LgsSupplierConfiguration() : this("dbo") { }
        public LgsSupplierConfiguration(string schema)
        {
            ToTable("LgsSupplier", schema);
            HasKey(x => x.SupID);
            //  HasKey(x => x.SupCode);
            Property(x => x.SupID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            // Ignore(x => x.SecCreate);
            //  Ignore(x => x.SecUpdate);           
        }

    }
}
