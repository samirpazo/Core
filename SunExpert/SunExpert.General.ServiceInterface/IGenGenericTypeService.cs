using System.Collections.Generic;
using SunExpert.General.Domain;
using SunExpert.General.Domain.Customize;

namespace SunExpert.General.ServiceInterface
{
    public partial interface IGeneralService
    {
        List<GenGenericTypeCE> GenCompanyComponent(int SisID);
        List<GenGenericTypeCE> GenCompanySystem(int SitID);
        List<GenGenericTypeCE> GenCompanySituation();
        List<GenGenericTypeCE> GenProjects();
        List<GenGenericTypeCE> GenSearchArea(byte TypeArea, string search);
        List<GenGenericTypeCE> GenAreaScire(string search);
        List<GenGenericTypeCE> GenSearchCenterCost(string search, byte TypeCost);
        List<GenGenericTypeCE> GenNationality();
        List<GenGenericTypeCE> GenZone();
        List<GenGenericTypeCE> GenDepartment();
        List<GenGenericTypeCE> GenSearchBusinessLine(GenGenericTypeFilterCE filter);
        List<GenGenericTypeCE> GenProvince(string DepartmentUbigeo, string SearchText);
        List<GenGenericTypeCE> GenDistrict(string ProvinceUbigeo, string SearchText);
        List<GenGenericTypeCE> GenSearchPosition(string search, int AreID);
        List<GenGenericTypeCE> GenCampaigns();
        List<GenGenericTypeCE> GenCampaignsSe();
        List<GenGenericTypeCE> GenCampaignsArea(byte TypeArea, byte TypeCultive);
        List<GenGenericTypeCE> GenPropertySettings(string search);
        List<GenGenericTypeCE> GenPropertySettingsTables();
        List<GenGenericTypeCE> GenPropertySettingsParameters(string search);
        List<GenGenericTypeCE> GenGenericType_ArticlesGroup();
        //ingrid rubro articulos
        List<GenGenericTypeCE> GenGenericType_ArticlesItems();
        //fin rubro articulos
        List<GenGenericTypeCE> GenLocation(bool isPrimary, string search);
        List<GenGenericTypeCE> GenTransaction(string search);
        List<GenGenericTypeCE> GenAssignedProject(int TkpID, string search);
        GenCampaignDatesCE GenCampaignDates(int CmpID);
    }
}
