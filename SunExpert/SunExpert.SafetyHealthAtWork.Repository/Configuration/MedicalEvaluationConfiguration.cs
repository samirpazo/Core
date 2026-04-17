using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.SafetyHealthAtWork.Domain;

namespace SunExpert.SafetyHealthAtWork.Repository
{
    internal sealed class MedicalEvaluationConfiguration : EntityTypeConfiguration<HmnMedicalEvaluation>
    {
        public MedicalEvaluationConfiguration() : this("dbo") { }
        public MedicalEvaluationConfiguration(string schema)
        {
            string table = "HmnMedicalEvaluation";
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
