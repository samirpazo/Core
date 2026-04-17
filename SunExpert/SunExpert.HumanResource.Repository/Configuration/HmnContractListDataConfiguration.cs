using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.HumanResource.Domain;

namespace SunExpert.HumanResource.Repository
{
    internal sealed class HmnContractListDataConfiguration : EntityTypeConfiguration<HmnContractListData>
    {
        public HmnContractListDataConfiguration() : this("dbo") { }
        public HmnContractListDataConfiguration(string schema)
        {
            ToTable("HmnAgreementCertificated", schema);
            HasKey(x => x.AgcID);
            Property(x => x.AgcID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.HmnContractList_I"))
             .Update(u =>
                u.HasName("dbo.HmnContractList_U"))
            );
        }
    }
}






