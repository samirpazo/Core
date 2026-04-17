using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    internal sealed class FrzCtnLinesProcessCutConfiguration : EntityTypeConfiguration<FrzCtnLinesProcessCut>
    {
        /* public FrzCtnLinesProcessCutConfiguration() : this("dbo") { }

         public FrzCtnLinesProcessCutConfiguration(string schema)
         {
             ToTable("FrzCtnLinesProcessCut", schema);
             HasKey(x => x.LpcID);
             Property(x => x.LpcID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

             MapToStoredProcedures(x =>
                 x.Insert(i =>
                     i.HasName("dbo.FrzCtnLinesProcessCut_I")

                     )

                 .Update(u =>
                     u.HasName("dbo.FrzCtnLinesProcessCut_U")
                 )

             );
         }*/
    }
}
