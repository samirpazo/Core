using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    public class FrzCtnProcessContainersConfiguration : EntityTypeConfiguration<FrzCtnProcessContainers>
    {
        public FrzCtnProcessContainersConfiguration() : this("dbo") { }

        public FrzCtnProcessContainersConfiguration(string shema)
        {
            ToTable("FrzCtnProcessContainers", shema);
            HasKey(x => x.FpcID);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("FrzCtnProcessContainers_I")
                )
                .Update(u =>
                    u.HasName("FrzCtnProcessContainers_U")
                )
            );
        }
    }
}
