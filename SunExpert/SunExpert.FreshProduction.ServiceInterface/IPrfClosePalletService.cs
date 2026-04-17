using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.Helper.Plugin;
using SunExpert.Security.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {
        List<PrfClosePallet> PrfClosePallet_L(PrfClosePalletFilter obj);
        Task<bool> PrfClosePallet_S(PrfClosePalletSFilter obj, SecUserSAPCE userSAP);
    }
}