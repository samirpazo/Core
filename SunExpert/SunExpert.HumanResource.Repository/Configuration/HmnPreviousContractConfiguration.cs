using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;
using System.Data.Entity.ModelConfiguration;

namespace SunExpert.HumanResource.Repository
{
    public class HmnPreviousContractConfiguration : EntityTypeConfiguration<HmnPreviousContractCE>
    {
        public HmnPreviousContractConfiguration() : this("dbo") {}

        public HmnPreviousContractConfiguration(string schema)
        {
            ToTable("HmnPreviousContract", schema);
            HasKey(x => x.PrvcID);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("dbo.HmnPreviousContract_I"))
                .Update(u => u.HasName("dbo.HmnPreviousContract_U"))
            );
        }

    }
}
