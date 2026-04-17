using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.RepositoryInterface;
using SunExpert.Security.Domain;
using SunExpert.Logger;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.HumanResource.Service
{
    public partial class HumanResourceService
    {
        public DataTableAdapter HmnUtilities_P(DataTableRequest dtr)
        {
            try
            {
                using (IHumanResourceUoW uow = GetUoWInstance())
                {
                    var answer = uow.HumanResourceRepository.HmnUtilities_P(dtr);
                    return answer;
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw ex;
            }
        }

        public bool HmnUtilities_ChangeState(SecUtilitiesRegistrationCE entity)
        {
            try
            {
                using (IHumanResourceUoW uow = GetUoWInstance())
                {
                    var answer = uow.HumanResourceRepository.HmnUtilities_ChangeState(entity);
                    uow.SaveChanges();
                    return answer;
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw ex;
            }
        }
    }
}
