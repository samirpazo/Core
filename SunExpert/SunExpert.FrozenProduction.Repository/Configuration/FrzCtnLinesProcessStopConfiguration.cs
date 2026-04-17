using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    internal sealed class FrzCtnLinesProcessStopConfiguration : EntityTypeConfiguration<FrzCtnLinesProcessStop>
    {
        public FrzCtnLinesProcessStopConfiguration() : this("dbo")
        {

        }

        public FrzCtnLinesProcessStopConfiguration(string schema)
        {
            ToTable("FrzCtnLinesProcessStop", schema);
            HasKey(x => x.LpsID);
            Property(x => x.LpsID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);


            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.FrzCtnLinesProcessStop_I")
                 )

                .Update(u =>
                    u.HasName("dbo.FrzCtnLinesProcessStop_U")
                )

            );
        }
    }
}
