using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.SafetyHealthAtWork.Domain;

namespace SunExpert.SafetyHealthAtWork.Repository
{
    internal sealed class MedicalHistoryConfiguration : EntityTypeConfiguration<MedicalHistory>
    {
        public MedicalHistoryConfiguration() : this("dbo") { }
        public MedicalHistoryConfiguration(string schema)
        {
            string table = "ShwMedicalHistory";
            ToTable(table, schema);
            HasKey(x => x.MhiID);
            Property(x => x.MhiID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            // HasRequired(b => b.MedicalEvaluation).WithOptional(a => a.MedicalHistory);
            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo." + table + "_I")
                   .Parameter(p => p.NtpID, "NtpID")
                      .Parameter(p => p.MevID, "MevID")
                         .Parameter(p => p.WkmID, "WkmID")

                     .Parameter(p => p.SecStatus, "SecStatus")
  .Parameter(p => p.UsrCreateID, "UsrCreateID")
  .Parameter(p => p.UsrUpdateID, "UsrUpdateID")




                )
            .Update(u =>
                u.HasName("dbo." + table + "_U")
                  .Parameter(p => p.MhiID, "MhiID")
                   .Parameter(p => p.NtpID, "NtpID")
                      .Parameter(p => p.MevID, "MevID")
                         .Parameter(p => p.WkmID, "WkmID")

                     .Parameter(p => p.SecStatus, "SecStatus")
  .Parameter(p => p.UsrCreateID, "UsrCreateID")
  .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                ));
        }
    }
}
