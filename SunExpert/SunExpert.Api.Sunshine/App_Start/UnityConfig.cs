using SunExpert.Accounting.Service;
using SunExpert.Accounting.ServiceInterface;
using SunExpert.Api.Sunshine.App_Start.Jobs;
using SunExpert.Crm.Service;
using SunExpert.Crm.ServiceInterface;
using SunExpert.ExternalTrade.Service;
using SunExpert.ExternalTrade.ServiceInterface;
using SunExpert.FreshProduction.Service;
using SunExpert.FreshProduction.ServiceInterface;
using SunExpert.FrozenProduction.Service;
using SunExpert.FrozenProduction.ServiceInterface;
using SunExpert.General.Service;
using SunExpert.General.ServiceInterface;
using SunExpert.HelpDesk.Service;
using SunExpert.HelpDesk.ServiceInterface;
using SunExpert.Helper.Service;
using SunExpert.Helper.ServiceInterface;
using SunExpert.HumanResource.Service;
using SunExpert.HumanResource.ServiceInterface;
using SunExpert.InformationTechnology.Service;
using SunExpert.InformationTechnology.ServiceInterface;
using SunExpert.Logger;
using SunExpert.Logistics.Service;
using SunExpert.Logistics.ServiceInterface;
using SunExpert.Management.Service;
using SunExpert.Management.ServiceInterface;
using SunExpert.Quality.Service;
using SunExpert.Quality.ServiceInterface;
using SunExpert.QueryManager.Service;
using SunExpert.QueryManager.ServiceInterface;
using SunExpert.SafetyHealthAtWork.Service;
using SunExpert.SafetyHealthAtWork.ServiceInterface;
using SunExpert.Sale.Service;
using SunExpert.Sale.ServiceInterface;
using SunExpert.Security.Service;
using SunExpert.Security.ServiceInterface;
using SunExpert.SupplyChain.Service;
using SunExpert.SupplyChain.ServiceInterface;
using SunExpert.TechnicalAssistance.Service;
using SunExpert.TechnicalAssistance.ServiceInterface;
using SunExpert.Treasury.Service;
using SunExpert.Treasury.ServiceInterface;
using SunExpert.Utility.Service;
using SunExpert.Utility.ServiceInterface;
using System.Web.Http;
using Unity;
using Unity.WebApi;

namespace SunExpert.Api.Sunshine
{
    public static class UnityConfig
    {
        private static IUnityContainer _container;
        public static void RegisterComponents()
        {
            _container = new UnityContainer();

            _container.RegisterType<IGenParameterSystemService, GenParameterSystemService>();
            _container.RegisterType<IGeneralService, GeneralService>();
            _container.RegisterType<ISecurityService, SecurityService>();
            _container.RegisterType<IManagementService, ManagementService>();
            _container.RegisterType<ILogisticsService, LogisticsService>();
            _container.RegisterType<ISafetyHealthAtWorkService, SafetyHealthAtWorkService>();
            _container.RegisterType<IHumanResourceService, HumanResourceService>();
            _container.RegisterType<ITechnicalAssistanceService, TechnicalAssistanceService>();
            _container.RegisterType<IFreshProductionService, FreshProductionService>();
            _container.RegisterType<ILogService, LogService>();
            _container.RegisterType<IExternalTradeService, ExternalTradeService>();
            _container.RegisterType<ISaleService, SaleService>();

            _container.RegisterType<IFrozenProductionService, FrozenProductionService>();
            _container.RegisterType<IQueryManagerService, QueryManagerService>(); //
            _container.RegisterType<IAccountingService, AccountingService>();
            _container.RegisterType<IInformationTechnologyService, InformationTechnologyService>();
            _container.RegisterType<IHelpDeskService, HelpDeskService>();
            _container.RegisterType<ITreasuryService, TreasuryService>();
            _container.RegisterType<DailyBirthdayJob>();
            _container.RegisterType<ChangeTypeJob>();
            _container.RegisterType<HouseholdAllowanceDailyReportJob>();
            _container.RegisterType<WhatsAppTemplateMetaSendJob>();
            _container.RegisterType<IUtilityService, UtilityService>();

            _container.RegisterType<ISupplyChainService, SupplyChainService>();
            _container.RegisterType<IQualityService, QualityService>();
            _container.RegisterType<ICrmService, CrmService>();

            _container.RegisterType<CountingBoxesPresentationJob>();
            //container.RegisterInstance<IContextDbContext>(new ContextDbContext(SunExpertConnection.GetConnectionApp()));
            GlobalConfiguration.Configuration.DependencyResolver = new UnityDependencyResolver(_container);
        }

        public static IUnityContainer GetContainer()
        {
            return _container;
        }
    }
}