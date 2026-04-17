using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.SafetyHealthAtWork.Domain;

namespace SunExpert.SafetyHealthAtWork.Repository
{
    internal sealed class MedicalEvaluationHistoryConfiguration : EntityTypeConfiguration<HmnMedicalEvaluationHistory>
    {
        public MedicalEvaluationHistoryConfiguration() : this("dbo") { }
        public MedicalEvaluationHistoryConfiguration(string schema)
        {
            string table = "HmnMedicalEvaluationHistory";
            ToTable(table, schema);
            HasKey(x => x.MevID);

            MapToStoredProcedures(x =>
                    x.Insert(i =>
                      i.HasName("dbo." + table + "_I")
                    )
                    .Update(u =>
                      u.HasName("dbo." + table + "_U")
                    ));
        }
    }
}
