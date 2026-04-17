using System.Data.Entity.ModelConfiguration;
using SunExpert.General.Domain;

namespace SunExpert.General.Repository
{
    internal sealed class GenPushNotificationsCollaboratorConfiguration: EntityTypeConfiguration<GenPushNotificationsCollaborator>
    {
        public GenPushNotificationsCollaboratorConfiguration() : this("dbo") { }

        public GenPushNotificationsCollaboratorConfiguration(string schema)
        {
            ToTable("GenPushNotificationsCollaborators", schema);
            HasKey(x => x.PnotID);

            MapToStoredProcedures(x =>
                x.Insert(i => i.HasName("GenPushNotificationsCollaborator_I"))
                //.Update(u => u.HasName("GenPushNotificationsCollaborator_U"))
            );
        }
    }
}
