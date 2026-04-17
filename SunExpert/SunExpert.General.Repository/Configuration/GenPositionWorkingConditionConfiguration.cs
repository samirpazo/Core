using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.General.Domain;

namespace SunExpert.General.Repository
{
    internal sealed class GenPositionWorkingConditionConfiguration : EntityTypeConfiguration<GenPositionWorkingCondition>
    {
        public GenPositionWorkingConditionConfiguration() : this("dbo") { }
        public GenPositionWorkingConditionConfiguration(string schema)
        {
            ToTable("GenPositionWorkingCondition", schema);
            HasKey(x => x.PwcID);
            Property(x => x.PwcID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);


            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.GenPositionWorkingCondition_I")
                .Parameter(p => p.PstID, "PstID")
                .Parameter(p => p.TypeWorkingCondition, "TypeWorkingCondition")
                .Parameter(p => p.PwcDescription, "PwcDescription")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID"))
            .Update(u =>
                u.HasName("dbo.GenPositionWorkingCondition_U")
                .Parameter(p => p.PwcID, "PwcID")
               .Parameter(p => p.PstID, "PstID")
                .Parameter(p => p.TypeWorkingCondition, "TypeWorkingCondition")
                .Parameter(p => p.PwcDescription, "PwcDescription")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                ));
        }
    }
}
