using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    internal sealed class FrzCtnLinesProcessResponsibleDetailConfiguration : EntityTypeConfiguration<FrzCtnLinesProcessResponsibleDetail>
    {
        public FrzCtnLinesProcessResponsibleDetailConfiguration() : this("dbo") { }

        public FrzCtnLinesProcessResponsibleDetailConfiguration(string schema)
        {
            ToTable("FrzCtnLinesProcessResponsible", schema);
            HasKey(x => x.LprID);
            HasRequired(b => b.FrzCtnLinesProcess).WithMany(a => a.FrzCtnLinesProcessResponsibleDetail).HasForeignKey<int>(b => (int)b.ClpID);


            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("FrzCtnLinesProcessResponsible_I")
                )
                .Update(u =>
                    u.HasName("FrzCtnLinesProcessResponsible_U")
                )
            );
        }
    }
}
