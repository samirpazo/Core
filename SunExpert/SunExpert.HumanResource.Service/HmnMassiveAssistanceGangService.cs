using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.RepositoryInterface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.HumanResource.Service
{
    public partial class HumanResourceService
    {
        public DataTableAdapter HmnMassiveAssistanceGang_P(DataTableRequest dt)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    var abp = uow.HumanResourceRepository.HmnMassiveAssistanceGang_P(dt);
                    return abp;
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }

        public List<HmnMarking> HmnMassiveAssistanceGang_S(List<HmnMarking> obj)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj != null)
                    {
                        foreach (var item in obj)
                        {
                            item.BieID = 1;
                            if (item.MrkID == 0)
                            {
                                uow.HumanResourceRepository.Add<HmnMarking>(item);
                            }
                            else
                            {
                                uow.HumanResourceRepository.Attach<HmnMarking>(item);
                            }
                        }
                    }
                    uow.SaveChangesTransaction();
                    return obj;
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }

        public List<HmnMassiveAssistanceGangCE> HmnMassiveAssistanceGang_L(HmnMassiveAssistanceGangCE obj)
        {

            List<HmnMassiveAssistanceGangCE> list = new List<HmnMassiveAssistanceGangCE>();
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.HumanResourceRepository.HmnMassiveAssistanceGang_L(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
    }
}
