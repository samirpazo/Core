using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.General.Domain.Entity;

namespace SunExpert.General.Repository
{
    internal sealed class GenScrudConfiguration : EntityTypeConfiguration<GenScrud>
    {
        public GenScrudConfiguration() : this("dbo") { }

        public GenScrudConfiguration(string schema)
        {
            ToTable("GenScrud", schema);
            HasKey(x => x.SrdID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("GenScrud_I")
                )

                .Update(u =>
                    u.HasName("GenScrud_U")
                )
            );
        }
    }
}
