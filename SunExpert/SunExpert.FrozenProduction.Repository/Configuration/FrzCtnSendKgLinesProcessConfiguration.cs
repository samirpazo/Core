using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    public sealed class FrzCtnSendKgLinesProcessConfiguration : EntityTypeConfiguration<FrzCtnSendKgLinesProcess>
    {
        //public FrzCtnSendKgLinesProcessConfiguration() : this("dbo") { }
        //public FrzCtnSendKgLinesProcessConfiguration(string shema)
        //{
        //    ToTable("FrzCtnLinesProcessCut", shema);
        //    HasKey(x => x.LpcID);

        //    Ignore(x => x.SecCreate);
        //    Ignore(x => x.SecUpdate);

        //    MapToStoredProcedures(x =>
        //    x.Insert(i => i.HasName("FrzCtnSendKgLinesProcess_I"))
        //    .Update(u => u.HasName("FrzCtnSendKgLinesProcess_U")));
        //}
    }
}
