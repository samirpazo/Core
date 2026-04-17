using System;
using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.RepositoryInterface;

namespace SunExpert.HumanResource.Service
{
    public partial class HumanResourceService
    {
        public HmnAssignBusPerson HmnAssignBusPerson_Save(HmnAssignBusPerson entity)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (entity.AbpID != 0)
                    {
                        uow.Attach<HmnAssignBusPerson>(entity);
                    }
                    else
                    {
                        uow.Add<HmnAssignBusPerson>(entity);
                    }

                    uow.SaveChangesTransaction();
                return entity;
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }

        public DataTableAdapter HmnAssignBusPerson_P(DataTableRequest dt)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    var abp = uow.HumanResourceRepository.HmnAssignBusPerson_P(dt);
                    return abp;
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }

        public List<HmnAssignBusPersonCE> HmnAssignBusPerson_ExportToExcel(HmnAssignBusPerson dt)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    var abp = uow.HumanResourceRepository.HmnAssignBusPerson_ExportToExcel(dt);
                    return abp;
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
    }
}
