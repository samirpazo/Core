using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    internal sealed class FrzCtnResponsibleStopDetailConfiguration : EntityTypeConfiguration<FrzCtnResponsibleStopDetail>
    {
        public FrzCtnResponsibleStopDetailConfiguration() : this("dbo") { }

        public FrzCtnResponsibleStopDetailConfiguration(string schema)
        {
            ToTable("FrzCtnResponsibleStopDetail", schema);
            HasKey(x => x.RsdID);
            HasRequired(b => b.FrzCtnResponsibleStop).WithMany(a => a.FrzCtnResponsibleStopDetail).HasForeignKey<int>(b => (int)b.CrpID);


            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("FrzCtnResponsibleStopDetail_I")
                )
                .Update(u =>
                    u.HasName("FrzCtnResponsibleStopDetail_U")
                )
            );
        }
    }
}
