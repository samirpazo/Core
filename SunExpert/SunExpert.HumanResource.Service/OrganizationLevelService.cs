using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.RepositoryInterface;
using System;
using System.Collections.Generic;

namespace SunExpert.HumanResource.Service
{
    public partial class HumanResourceService
    {
        public List<HmnOrganizationLevelCE> HmnOrganizationLevelList(HmnOrganizationLevelCE parent)
        {

            List<HmnOrganizationLevelCE> list = new List<HmnOrganizationLevelCE>();
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.HumanResourceRepository.HmnOrganizationLevel(parent);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        public DataTableAdapter HmnOrganizationNoLevel(DataTableRequest dtr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.HumanResourceRepository.HmnOrganizationNoLevel(dtr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        public HmnOrganizationLevelCE PositionsOrganizationGraphic(HmnOrganizationLevelCE dtr)
        {

            HmnOrganizationLevelCE list = new HmnOrganizationLevelCE();
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.HumanResourceRepository.PositionsOrganizationGraphic(dtr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        public int HmnOrganizationLevelSave(HmnOrganizationLevel obj, int usr)
        {
            obj.UsrCreateID = usr;
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.OrgID == 0)
                    {
                        uow.Add<HmnOrganizationLevel>(obj);
                        uow.SaveChangesTransaction();
                    }
                    else
                    {
                        uow.Attach<HmnOrganizationLevel>(obj);
                        uow.SaveChangesTransaction();
                    }
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
            return obj.OrgID;
        }


    }
}
