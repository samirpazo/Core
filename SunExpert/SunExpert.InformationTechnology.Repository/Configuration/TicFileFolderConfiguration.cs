using System.Data.Entity.ModelConfiguration;
using SunExpert.InformationTechnology.Domain.Entity;

namespace SunExpert.InformationTechnology.Repository.Configuration
{
    internal sealed class TicFileFolderConfiguration : EntityTypeConfiguration<TicFileFolder>
    {
        public TicFileFolderConfiguration() : this("dbo") { }

        public TicFileFolderConfiguration(string schema)
        {
            ToTable("TicFileFolder", schema);
            HasKey(x => x.FdrID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.TicFileFolder_I")
                 )

                .Update(u =>
                    u.HasName("dbo.TicFileFolder_U")
                )
            );
        }
    }
}
