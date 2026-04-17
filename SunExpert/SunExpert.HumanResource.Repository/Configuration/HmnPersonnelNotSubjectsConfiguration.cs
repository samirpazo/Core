using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.HumanResource.Domain;

namespace SunExpert.HumanResource.Repository
{
    public class HmnPersonnelNotSubjectsConfiguration : EntityTypeConfiguration<HmnPersonnelNotSubjects>
    {
        public HmnPersonnelNotSubjectsConfiguration() : this("dbo") { }
        public HmnPersonnelNotSubjectsConfiguration(string schema)
        {
            ToTable("HmnPersonnelNotSubjects", schema);
            HasKey(x => x.PnsID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("HmnPersonnelNotSubjects_I")
                )

                .Update(u =>
                    u.HasName("HmnPersonnelNotSubjects_U")
                )
            );
        }
    }
}
