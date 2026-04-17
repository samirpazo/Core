using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository.Configuration
{
    internal sealed class FrzPackingLinesProcessPauseConfiguration : EntityTypeConfiguration<FrzPackingLinesProcessPause>
    {
        public FrzPackingLinesProcessPauseConfiguration() : this("dbo")
        {

        }

        public FrzPackingLinesProcessPauseConfiguration(string schema)
        {
            ToTable("FrzPackingLinesProcessStop", schema);
            HasKey(x => x.LpsID);
            Property(x => x.LpsID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);


            MapToStoredProcedures(x =>
                x.Insert(i =>
                    i.HasName("dbo.FrzPackingLinesProcessStop_I")
                 )

                .Update(u =>
                    u.HasName("dbo.FrzPackingLinesProcessStop_U")
                )

            );
        }


    }
}
