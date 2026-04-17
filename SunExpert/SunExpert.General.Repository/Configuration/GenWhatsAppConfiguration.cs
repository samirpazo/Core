using System.Data.Entity.ModelConfiguration;
using SunExpert.General.Domain.Entity;

namespace SunExpert.General.Repository
{
    internal sealed class GenWhatsAppConfiguration : EntityTypeConfiguration<GenWhatsApp>
    {
        public GenWhatsAppConfiguration() : this("dbo") { }
        public GenWhatsAppConfiguration(string schema)
        {
            ToTable("GenSendMessage", schema);
            HasKey(x => x.MgsID);


            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("dbo.GenWhatsApp_I"))
            .Update(u =>
                u.HasName("dbo.GenWhatsApp_U")));
        }
    }
}
