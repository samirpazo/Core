using SunExpert.General.Domain;
using SunExpert.General.Domain.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.General.Repository.Configuration
{
    internal class GenParameterPermissionUserConfiguration : EntityTypeConfiguration<GenParameterPermissionUser>
    {
        public GenParameterPermissionUserConfiguration() : this("dbo") { }
        public GenParameterPermissionUserConfiguration(string schema)
        {
            ToTable("GenParameterPermissionUser");
            HasKey(x => x.PpsID);

            MapToStoredProcedures(x =>
            x.Insert(i =>
                i.HasName("GenParameterPermissionUser_I")
                )
            .Update(u =>
                u.HasName("GenParameterPermissionUser_U")
               )
            );
        }
    }
}
