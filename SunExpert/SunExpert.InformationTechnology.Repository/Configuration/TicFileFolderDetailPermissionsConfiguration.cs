using System.Data.Entity.ModelConfiguration;
using SunExpert.InformationTechnology.Domain.Entity;

namespace SunExpert.InformationTechnology.Repository.Configuration
{
    internal sealed class TicFileFolderDetailPermissionsConfiguration : EntityTypeConfiguration<TicFileFolderDetailPermissions>
    {
        public TicFileFolderDetailPermissionsConfiguration() : this("dbo") { }

        public TicFileFolderDetailPermissionsConfiguration(string schema)
        {
            ToTable("TicFileFolderDetailPermissions", schema);
            HasKey(x => x.FdpID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.TicFileFolderDetailPermissions_I")
                 )

                .Update(u =>
                    u.HasName("dbo.TicFileFolderDetailPermissions_U")
                )
            );

        }
    }
}
