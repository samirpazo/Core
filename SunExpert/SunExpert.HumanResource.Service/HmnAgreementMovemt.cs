using System;
using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.Domain.Filter;
using SunExpert.HumanResource.RepositoryInterface;
using SunExpert.Logger;



namespace SunExpert.HumanResource.Service
{
    public partial class HumanResourceService
    {
        public bool HmnAgreementMovemt_S(HmnAgreementMovemts ntp, int usrCreate)
        {
            ntp.UsrCreateID = usrCreate;
            ntp.UsrUpdateID = usrCreate;
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    bool save = uow.HumanResourceRepository.HmnAgreementMovemt_Edit(ntp);
                    return save;
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }

        }
    }
}
