using System.Data.Entity.ModelConfiguration;
using SunExpert.InformationTechnology.Domain.Entity;

namespace SunExpert.InformationTechnology.Repository.Configuration
{
    internal sealed class TicPhysicalItemConfiguration : EntityTypeConfiguration<TicPhysicalItem>
    {

        public TicPhysicalItemConfiguration() : this("dbo") { }

        public TicPhysicalItemConfiguration(string schema)
        {
            ToTable("TicPhysicalItem");
            HasKey(x => x.PheID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("TicPhysicalItem_I")
                )
                .Update(u =>
                    u.HasName("TicPhysicalItem_U")
                )
            );
        }

    }
}
