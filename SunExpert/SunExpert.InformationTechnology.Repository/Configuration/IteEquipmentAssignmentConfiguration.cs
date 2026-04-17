using System.Data.Entity.ModelConfiguration;
using SunExpert.InformationTechnology.Domain.Entity;

namespace SunExpert.InformationTechnology.Repository
{
    internal sealed class IteEquipmentAssignmentConfiguration : EntityTypeConfiguration<IteEquipmentAssignment>
    {

        public IteEquipmentAssignmentConfiguration() : this("dbo") { }

        public IteEquipmentAssignmentConfiguration(string schema)
        {
            ToTable("IteEquipmentAssignment", schema);
            HasKey(x => x.TeaID);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.IteEquipmentAssignment_I")
                 )

                .Update(u =>
                    u.HasName("dbo.IteEquipmentAssignment_U")
                )

            );
        }

    }
}
