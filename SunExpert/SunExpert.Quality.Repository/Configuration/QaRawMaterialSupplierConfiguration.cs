using SunExpert.Quality.Domain.Entity;
using System.Data.Entity.ModelConfiguration;

namespace SunExpert.Quality.Repository.Configuration
{
    public class QaRawMaterialSupplierConfiguration : EntityTypeConfiguration<QaRawMaterialSupplier>
    {
        public QaRawMaterialSupplierConfiguration() : this("dbo") { }
        public QaRawMaterialSupplierConfiguration(string schema)
        {

            ToTable("QaRawMaterialSuppliers", schema);
            HasKey(x => x.RmsID);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("dbo.QaRawMaterialSuppliers_I"))
                .Update(u => u.HasName("dbo.QaRawMaterialSuppliers_U"))
            );

        }
    }
}
