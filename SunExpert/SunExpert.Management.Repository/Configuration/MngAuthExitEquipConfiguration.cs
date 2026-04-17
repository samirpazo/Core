using System.Data.Entity.ModelConfiguration;
using SunExpert.Management.Domain;

namespace SunExpert.Management.Repository.Configuration
{
    internal sealed class MngAuthExitEquipConfiguration : EntityTypeConfiguration<MngAuthorizedExitEquipment>
    {
        public MngAuthExitEquipConfiguration() : this("dbo")
        {

        }

        public MngAuthExitEquipConfiguration(string schema)
        {
            ToTable("MngAuthorizedExitEquipment", schema);
            HasKey(x => x.AtqID);
            MapToStoredProcedures(x =>
           x.Insert(i => i.HasName("dbo.MngAuthorizedExitEquipment_I"))
           .Update(u => u.HasName("dbo.MngAuthorizedExitEquipment_U")));
        }
    }
}


