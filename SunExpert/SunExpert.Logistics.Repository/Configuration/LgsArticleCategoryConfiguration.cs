using SunExpert.Logistics.Domain;
using SunExpert.Logistics.Domain.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Logistics.Repository
{
  internal sealed class LgsArticleCategoryConfiguration : EntityTypeConfiguration<LgsArticleCategory>
    {
        public LgsArticleCategoryConfiguration() : this("dbo") { }
        public LgsArticleCategoryConfiguration(string schema)
        {
            ToTable("LgsArticleCategory", schema);
            HasKey(x => x.ArcID);
            Property(x => x.ArcID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Ignore(x => x.SecCreate);
            Ignore(x => x.SecUpdate);

            MapToStoredProcedures(x =>
               x.Insert(i =>
                   i.HasName("dbo.LgsArticleCategory_I")
                   .Parameter(p => p.ArcDescription, "ArcDescription")
                   .Parameter(p => p.ArcStatus, "ArcStatus")
                   .Parameter(p => p.SecStatus, "SecStatus")
                   .Parameter(p => p.UsrCreateID, "UsrCreateID")
                   .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                   
               )
               .Update(u =>
                   u.HasName("dbo.LgsArticleCategory_U")
                   .Parameter(p => p.ArcID, "ArcID")
                   .Parameter(p => p.ArcDescription, "ArcDescription")
                   .Parameter(p => p.ArcStatus, "ArcStatus")
                   .Parameter(p => p.SecStatus, "SecStatus")
                   .Parameter(p => p.UsrUpdateID, "UsrUpdateID")
                   
               )
           );


        }
    }
}