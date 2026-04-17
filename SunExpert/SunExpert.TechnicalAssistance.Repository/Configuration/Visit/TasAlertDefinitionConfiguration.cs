using SunExpert.TechnicalAssistance.Domain.Entity;
using System.Data.Entity.ModelConfiguration;

namespace SunExpert.TechnicalAssistance.Repository
{
    internal sealed class TasAlertDefinitionConfiguration : EntityTypeConfiguration<TasAlertDefinition>
    {
        public TasAlertDefinitionConfiguration() : this("dbo") { }
        public TasAlertDefinitionConfiguration(string schema)
        {
            ToTable("TasAlertDefinition", schema);
            HasKey(x => x.AldID);

            // Explicit mapping to stored procedures and parameters
            MapToStoredProcedures(m =>
              m.Insert(i => i.HasName("TasAlertDefinition_I")
                .Parameter(p => p.AldName, "AldName")
                .Parameter(p => p.AldRelatedTable, "AldRelatedTable")
                .Parameter(p => p.AldRelatedField, "AldRelatedField")
                .Parameter(p => p.TypeCondition, "TypeCondition")
                .Parameter(p => p.FltID, "FltID")
                .Parameter(p => p.AldValue, "AldValue")
                .Parameter(p => p.AldFormula, "AldFormula")
                .Parameter(p => p.AldFormulaSql, "AldFormulaSql")
                .Parameter(p => p.SecStatus, "SecStatus")
                .Parameter(p => p.UsrCreateID, "UsrCreateID")
                .Result(p => p.AldID, "AldID")
                )
              .Update(u => u.HasName("TasAlertDefinition_U")
                .Parameter(p => p.AldID, "AldID")
                .Parameter(p => p.AldName, "AldName")
                .Parameter(p => p.AldRelatedTable, "AldRelatedTable")
                .Parameter(p => p.AldRelatedField, "AldRelatedField")
                .Parameter(p => p.TypeCondition, "TypeCondition")
                .Parameter(p => p.AldValue, "AldValue")
                .Parameter(p => p.AldFormula, "AldFormula")
                .Parameter(p => p.AldFormulaSql, "AldFormulaSql")
                .Parameter(p => p.FltID, "FltID")
                .Parameter(p => p.SecStatus, "SecStatus")
                // No UsrUpdateID property available in entity; SP default handles NULL
                )
              );
        }
    }
}
