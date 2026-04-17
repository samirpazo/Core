using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Logistics.Domain.Entity;

namespace SunExpert.Logistics.Repository.Configuration
{
    public class LgsRequirementDetailReleasedConfiguration : EntityTypeConfiguration<LgsRequirementDetailReleased>
    {
        public LgsRequirementDetailReleasedConfiguration() : this("dbo") { }
        public LgsRequirementDetailReleasedConfiguration(string schema)
        {
            ToTable("LgsRequirementDetailReleased", schema);
            HasKey(x => x.RdrID);
            Property(x => x.RdrID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);


            //HasRequired(b => b.Requirement).WithMany(a => a.Details).HasForeignKey<int>(b => (int)b.ReqID);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.LgsRequirementDetailReleased_I")
                .Parameter(p => p.ReqID, "ReqID")


                )
            .Update(u =>
                u.HasName("dbo.LgsRequirementDetailReleased_U")

                ));
        }
    }
}
