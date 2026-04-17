using System.Data.Entity.ModelConfiguration;
using SunExpert.InformationTechnology.Domain.Entity;

namespace SunExpert.InformationTechnology.Repository.Configuration
{
    internal sealed class TicPhysicalItemDetailConfiguration : EntityTypeConfiguration<TicPhysicalItemDetail>
    {

        public TicPhysicalItemDetailConfiguration() : this("dbo") { }

        public TicPhysicalItemDetailConfiguration(string schema)
        {
            ToTable("TicPhysicalItemDetail", schema);
            HasKey(x => x.PidID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.TicPhysicalItemDetail_I")
                )

                .Update(u =>
                    u.HasName("dbo.TicPhysicalItemDetail_U")
                )
            );
        }

    }
}
