using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.HumanResource.Domain;

namespace SunExpert.HumanResource.Repository
{
    internal sealed class HmnContractPrintedConfiguration : EntityTypeConfiguration<HmnContractPrinted>
    {
        public HmnContractPrintedConfiguration() : this("dbo") { }
        public HmnContractPrintedConfiguration(string schema)
        {
            ToTable("HmnContractPrinted", schema);
            HasKey(x => x.CtPID);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.HmnContractPrinted_I"))
             .Update(u =>
                u.HasName("dbo.HmnContractPrinted_U"))
            );
        }
    }
}






