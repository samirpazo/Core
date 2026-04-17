using System;
using System.Collections.Generic;
using SunExpert.General.Domain;
using SunExpert.General.Domain.Customize;
using SunExpert.General.RepositoryInterface;

namespace SunExpert.General.Service
{
    public partial class GeneralService
    {
        public List<GenGenericTypeCE> GenCompanyComponent(int SisID)
        {
            List<GenGenericTypeCE> list = new List<GenGenericTypeCE>();

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.GeneralRepository.GenCompanyComponent(SisID);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
            return list;

        }
        public List<GenGenericTypeCE> GenTransaction(string search)
        {
            List<GenGenericTypeCE> list = new List<GenGenericTypeCE>();

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.GeneralRepository.GenTransaction(search);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
            return list;

        }
        public List<GenGenericTypeCE> GenCompanySituation()
        {
            List<GenGenericTypeCE> list = new List<GenGenericTypeCE>();

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.GeneralRepository.GenCompanySituation();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
            return list;

        }
        public List<GenGenericTypeCE> GenCompanySystem(int SitID)
        {
            List<GenGenericTypeCE> list = new List<GenGenericTypeCE>();

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.GeneralRepository.GenCompanySystem(SitID);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
            return list;

        }

        public List<GenGenericTypeCE> GenGenericType_ArticlesGroup()
        {
            List<GenGenericTypeCE> list = new List<GenGenericTypeCE>();

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.GeneralRepository.GenGenericType_ArticlesGroup();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
            return list;

        }
        //ingrid rubro de articulos
        public List<GenGenericTypeCE> GenGenericType_ArticlesItems()
        {
            List<GenGenericTypeCE> list = new List<GenGenericTypeCE>();

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.GeneralRepository.GenGenericType_ArticlesItems();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
            return list;

        }
        //fin ingrid rubro de articulos
        public List<GenGenericTypeCE> GenProjects()
        {
            List<GenGenericTypeCE> list = new List<GenGenericTypeCE>();

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.GeneralRepository.GenProjects();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
            return list;
        }
        public List<GenGenericTypeCE> GenCampaigns()
        {
            List<GenGenericTypeCE> list = new List<GenGenericTypeCE>();

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.GeneralRepository.GenCampaigns();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
            return list;
        }
        public List<GenGenericTypeCE> GenCampaignsSe()
        {
            List<GenGenericTypeCE> list = new List<GenGenericTypeCE>();

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.GeneralRepository.GenCampaignsSe();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
            return list;
        }
        public List<GenGenericTypeCE> GenCampaignsArea(byte TypeArea, byte TypeCultive)
        {
            List<GenGenericTypeCE> list = new List<GenGenericTypeCE>();

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.GeneralRepository.GenCampaignsArea(TypeArea, TypeCultive);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
            return list;
        }
        public List<GenGenericTypeCE> GenSearchPosition(string search,int AreID)
        {
            List<GenGenericTypeCE> list = new List<GenGenericTypeCE>();

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.GeneralRepository.GenSearchPosition(search,AreID);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        public List<GenGenericTypeCE> GenSearchBusinessLine(GenGenericTypeFilterCE filter)
        {
            List<GenGenericTypeCE> list = new List<GenGenericTypeCE>();

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.GeneralRepository.GenSearchBusinessLine(filter);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        public List<GenGenericTypeCE> GenSearchCenterCost(string search, byte TypeCost)
        {
            List<GenGenericTypeCE> list = new List<GenGenericTypeCE>();

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.GeneralRepository.GenSearchCenterCost(search, TypeCost);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        public List<GenGenericTypeCE> GenZone()
        {
            List<GenGenericTypeCE> list = new List<GenGenericTypeCE>();

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.GeneralRepository.GenZone();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        public List<GenGenericTypeCE> GenDepartment()
        {
            List<GenGenericTypeCE> list = new List<GenGenericTypeCE>();

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.GeneralRepository.GenDepartment();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        public List<GenGenericTypeCE> GenDistrict(string province, string SearchText)
        {
            List<GenGenericTypeCE> list = new List<GenGenericTypeCE>();

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    province = province == null ? "" : province;
                    list = uow.GeneralRepository.GenDistrict(province, SearchText);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        public List<GenGenericTypeCE> GenProvince(string department, string SearchText)
        {
            List<GenGenericTypeCE> list = new List<GenGenericTypeCE>();

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    department = department == null ? "" : department;
                    list = uow.GeneralRepository.GenProvince(department, SearchText);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        public List<GenGenericTypeCE> GenNationality()
        {
            List<GenGenericTypeCE> list = new List<GenGenericTypeCE>();

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.GeneralRepository.GenNationality();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        public List<GenGenericTypeCE> GenSearchArea(byte TypeArea, string search)
        {
            List<GenGenericTypeCE> list = new List<GenGenericTypeCE>();

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.GeneralRepository.GenSearchArea(TypeArea, search);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        public List<GenGenericTypeCE> GenAreaScire(string search)
        {
            List<GenGenericTypeCE> list = new List<GenGenericTypeCE>();

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.GeneralRepository.GenAreaScire(search);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        public List<GenGenericTypeCE> GenPropertySettings(string search)
        {
            List<GenGenericTypeCE> list = new List<GenGenericTypeCE>();

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.GeneralRepository.GenPropertySettings(search);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        public List<GenGenericTypeCE> GenPropertySettingsTables()
        {
            List<GenGenericTypeCE> list = new List<GenGenericTypeCE>();

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.GeneralRepository.GenPropertySettingsTables();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        public List<GenGenericTypeCE> GenPropertySettingsParameters(string search)
        {
            List<GenGenericTypeCE> list = new List<GenGenericTypeCE>();

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.GeneralRepository.GenPropertySettingsParameters(search);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        public List<GenGenericTypeCE> GenLocation(bool isPrimary, string search)
        {
            List<GenGenericTypeCE> list = new List<GenGenericTypeCE>();

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.GeneralRepository.GenLocation(search, isPrimary);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
            return list;

        }

        public List<GenGenericTypeCE> GenAssignedProject(int TkpID, string search)
        {
            List<GenGenericTypeCE> list = new List<GenGenericTypeCE>();

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.GeneralRepository.GenAssignedProject(TkpID, search);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }

        public GenCampaignDatesCE GenCampaignDates(int CmpID)
        {
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.GeneralRepository.GenCampaignDates(CmpID);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }


     

    }
}
