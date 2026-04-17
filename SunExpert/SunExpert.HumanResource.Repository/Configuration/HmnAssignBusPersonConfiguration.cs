using System.Data.Entity.ModelConfiguration;
using SunExpert.HumanResource.Domain.Entity;

namespace SunExpert.HumanResource.Repository
{
    public class HmnAssignBusPersonConfiguration : EntityTypeConfiguration<HmnAssignBusPerson>
    {
        public HmnAssignBusPersonConfiguration() : this("dbo")
        {

        }

        public HmnAssignBusPersonConfiguration(string schema)
        {
            ToTable("HmnAssignBusPerson", schema);
            HasKey(x => x.AbpID);
            //Property(x => x.AcsID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("dbo.HmnAssignBusPerson_I"))
                .Update(u => u.HasName("dbo.HmnAssignBusPerson_U"))
            );
        }
    }
}
