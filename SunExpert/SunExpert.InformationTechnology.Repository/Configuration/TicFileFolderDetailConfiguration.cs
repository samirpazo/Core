using System.Data.Entity.ModelConfiguration;
using SunExpert.InformationTechnology.Domain.Entity;

namespace SunExpert.InformationTechnology.Repository.Configuration
{
    internal sealed class TicFileFolderDetailConfiguration : EntityTypeConfiguration<TicFileFolderDetail>
    {
        public TicFileFolderDetailConfiguration() : this("dbo") { }

        public TicFileFolderDetailConfiguration(string schema)
        {
            ToTable("TicFileFolderDetail", schema);
            HasKey(x => x.FdlID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.TicFileFolderDetail_I")
                 )

                .Update(u =>
                    u.HasName("dbo.TicFileFolderDetail_U")
                )
            );
        }
    }
}
