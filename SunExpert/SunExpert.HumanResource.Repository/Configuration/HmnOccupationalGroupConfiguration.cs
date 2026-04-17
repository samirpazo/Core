using SunExpert.HumanResource.Domain.Entity;
using System.Data.Entity.ModelConfiguration;

namespace SunExpert.HumanResource.Repository
{
    public class HmnOccupationalGroupConfiguration : EntityTypeConfiguration<HmnOccupationalGroup>
    {
        public HmnOccupationalGroupConfiguration() : this("dbo") { }

        public HmnOccupationalGroupConfiguration(string schema)
        {
            ToTable("HmnOccupationalGroup", schema);
            HasKey(x => x.OgrID);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("dbo.HmnOccupationalGroup_I"))
                .Update(u => u.HasName("dbo.HmnOccupationalGroup_U"))
            );
        }
    }
}
