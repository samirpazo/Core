using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Management.Domain;

namespace SunExpert.Management.Repository
{
    internal sealed class MngInstructionConfiguration : EntityTypeConfiguration<MngInstruction>
    {
        public MngInstructionConfiguration() : this("dbo") { }
        public MngInstructionConfiguration(string schema)
        {
            ToTable("MngInstruction", schema);
            HasKey(x => x.InsID);
            Property(x => x.InsID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);


            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.MngInstruction_I")
                .Parameter(p => p.InsTotalTime, "InsTotalTime")
                .Parameter(p => p.InsObservation, "InsObservation")
                .Parameter(p => p.InsDate, "InsDate")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID"))
            .Update(u =>
                u.HasName("dbo.MngInstruction_U")
                .Parameter(p => p.InsID, "InsID")
                .Parameter(p => p.InsTotalTime, "InsTotalTime")
                .Parameter(p => p.InsObservation, "InsObservation")
                .Parameter(p => p.InsDate, "InsDate")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                ));
        }
    }
}
