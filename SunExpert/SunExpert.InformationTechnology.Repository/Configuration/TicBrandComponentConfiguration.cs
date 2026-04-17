using System.Data.Entity.ModelConfiguration;
using SunExpert.InformationTechnology.Domain.Entity;

namespace SunExpert.InformationTechnology.Repository.Configuration
{
    internal sealed class TicBrandComponentConfiguration : EntityTypeConfiguration<TicBrandComponent>
    {
        public TicBrandComponentConfiguration() : this("dbo") { }

        public TicBrandComponentConfiguration(string schema)
        {
            ToTable("TicBrandComponent", schema);
            HasKey(x => x.TbcID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("TicBrandComponent_I")
                )

                .Update(u =>
                    u.HasName("TicBrandComponent_U")
                )
            );
        }
    }
}
