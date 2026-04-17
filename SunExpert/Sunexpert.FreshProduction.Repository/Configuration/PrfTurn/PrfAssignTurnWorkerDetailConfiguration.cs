using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Repository.Configuration
{
    internal sealed class PrfAssignTurnWorkerDetailConfiguration : EntityTypeConfiguration<PrfAssignTurnWorKerDetail>
    {
        public PrfAssignTurnWorkerDetailConfiguration() : this("dbo") { }

        public PrfAssignTurnWorkerDetailConfiguration(string schema)
        {
            ToTable("PrfAssignTurnWorkerDetail", schema);
            HasKey(x => x.AgdID);
            Property(x => x.AgdID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("PrfAssignTurnWorkerDetail_I")
                )
                .Update(u =>
                    u.HasName("PrfAssignTurnWorKerDetail_U")
                )
            );
        }
    }
}

