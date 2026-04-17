using System.Data.Entity.ModelConfiguration;
using SunExpert.InformationTechnology.Domain.Entity;

namespace SunExpert.InformationTechnology.Repository.Configuration
{
    internal sealed class TicTaskFileConfiguration : EntityTypeConfiguration<TicTaskFile>
    {
        public TicTaskFileConfiguration() : this("dbo") { }

        public TicTaskFileConfiguration(string schema)
        {
            ToTable("TicTaskFile", schema);
            HasKey(x => x.TtfID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.TicTaskFile_I")
                 )
                .Update(u =>
                    u.HasName("dbo.TicTaskFile_U")
                )
            );
        }
    }
}
