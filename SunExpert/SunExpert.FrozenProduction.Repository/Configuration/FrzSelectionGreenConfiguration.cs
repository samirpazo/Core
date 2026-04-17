using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    public class FrzSelectionGreenConfiguration : EntityTypeConfiguration<FrzSelectionGreen>
    {
        public FrzSelectionGreenConfiguration() : this("dbo") { }

        public FrzSelectionGreenConfiguration(string shema)
        {
            ToTable("FrzSelectionGreen", shema);
            HasKey(x => x.FsgID);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("FrzSelectionGreen_I")
               ).Update(u => u.HasName("FrzSelectionGreen_U")));
        }
    }
}
