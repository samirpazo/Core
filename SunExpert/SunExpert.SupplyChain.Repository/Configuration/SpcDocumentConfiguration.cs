using SunExpert.SupplyChain.Domain.Entity;
using System.Data.Entity.ModelConfiguration;

namespace SunExpert.SupplyChain.Repository.Configuration
{
    public class SpcDocumentConfiguration : EntityTypeConfiguration<SpcDocument>
    {
        public SpcDocumentConfiguration() : this("dbo") { }
        public SpcDocumentConfiguration(string schema)
        {
            ToTable("SpcDocuments", schema);
            HasKey(x => x.SpcdID);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("dbo.SpcDocuments_I"))
                .Update(u => u.HasName("dbo.SpcDocuments_U"))
            );
        }
    }
}
