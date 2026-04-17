using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.Management.Domain;

namespace SunExpert.Management.Repository
{
    internal sealed class MngInstructionSubjectConfiguration : EntityTypeConfiguration<MngInstructionSubject>
    {
        public MngInstructionSubjectConfiguration() : this("dbo") { }
        public MngInstructionSubjectConfiguration(string schema)
        {
            ToTable("MngInstructionSubject", schema);
            HasKey(x => x.IsbID);
            Property(x => x.IsbID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);


            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.MngInstructionSubject_I")
                .Parameter(p => p.IsbSubject, "IsbSubject ")
                .Parameter(p => p.IsbDescription, "IsbDescription")
                .Parameter(p => p.IsbDuration, "IsbDuration")
                .Parameter(p => p.AreID, "AreID")
                .Parameter(p => p.TypeInstruction, "TypeInstruction")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID"))
            .Update(u =>
                u.HasName("dbo.MngInstructionSubject_U")
                .Parameter(p => p.IsbID, "IsbID")
                 .Parameter(p => p.IsbSubject, "IsbSubject ")
                .Parameter(p => p.IsbDescription, "IsbDescription")
                .Parameter(p => p.IsbDuration, "IsbDuration")
                .Parameter(p => p.AreID, "AreID")
                .Parameter(p => p.TypeInstruction, "TypeInstruction")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                ));
        }
    }
}
