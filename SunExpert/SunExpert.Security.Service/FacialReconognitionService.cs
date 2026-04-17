using System;
using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Encrypt;
using SunExpert.Helper.Plugin;
using SunExpert.Security.Domain;
using SunExpert.Security.RepositoryInterface;

namespace SunExpert.Security.Service
{
    public partial class SecurityService
    {
        public List<FacialReconognitionCE> FacialReconognition_L(int areID)
        {
            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.SecurityRepository.FacialReconognition_L(areID);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
    }
}
