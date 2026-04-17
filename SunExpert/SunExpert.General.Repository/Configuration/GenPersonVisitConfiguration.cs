using System.Data.Entity.ModelConfiguration;
using SunExpert.General.Domain;

namespace SunExpert.General.Repository.Configuration
{
    internal sealed class GenPersonVisitConfiguration : EntityTypeConfiguration<GenPersonVisit>
    {
        public GenPersonVisitConfiguration() : this("dbo") { }

        public GenPersonVisitConfiguration(string schema)
        {
            ToTable("GenPersonVisit", schema);
            HasKey(x => x.PrvID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.GenPersonVisit_I")
                 )

                .Update(u =>
                    u.HasName("dbo.GenPersonVisit_U")
                )
            );
        }
    }
}
