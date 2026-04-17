using System.Data.Entity.ModelConfiguration;
using SunExpert.HelpDesk.Domain.Entity;

namespace SunExpert.HelpDesk.Repository
{
    internal sealed class HdkTicketConfiguration : EntityTypeConfiguration<HdkTicket>
    {
        public HdkTicketConfiguration() : this("dbo") { }

        public HdkTicketConfiguration(string schema)
        {
            ToTable("HdkTicket", schema);
            HasKey(x => x.TckID);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("HdkTicket_I"))
                .Update(u => u.HasName("HdkTicket_U"))
            );
        }
    }
}
