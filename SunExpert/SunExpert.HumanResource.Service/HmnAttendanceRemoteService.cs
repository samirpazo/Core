using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.RepositoryInterface;
using SunExpert.Logger;
using SunExpert.Security.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.HumanResource.Service
{
    public partial class HumanResourceService
    {
        public DataTableAdapter HmnAttendanceRemote_P(DataTableRequest dt)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    var abp = uow.HumanResourceRepository.HmnAttendanceRemote_P(dt);
                    return abp;
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }

        public List<HmnRemoteWorkCE> HmnAttendanceRemote_List(HmnRemoteWorkCE obj)
        {

            List<HmnRemoteWorkCE> list = new List<HmnRemoteWorkCE>();
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.HumanResourceRepository.HmnAttendanceRemote_List(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }

        public HmnAttendanceRemote HmnAttendanceRemote_S(HmnAttendanceRemote obj)
        {

            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.TdrID != 0)
                    {
                        uow.HumanResourceRepository.Attach<HmnAttendanceRemote>(obj);
                    }
                    else
                    {
                        uow.HumanResourceRepository.Add<HmnAttendanceRemote>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }

                return obj;
            }
        }
        public List<HmnRemoteWorkCE> HmnAttendanceRemote_ListValidation(HmnRemoteWorkCE obj)
        {

            List<HmnRemoteWorkCE> list = new List<HmnRemoteWorkCE>();
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.HumanResourceRepository.HmnAttendanceRemote_ListValidation(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        public List<HmnRemoteWorkCE> HmnAttendanceRemote_ListApproval(HmnRemoteWorkCE obj)
        {

            List<HmnRemoteWorkCE> list = new List<HmnRemoteWorkCE>();
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.HumanResourceRepository.HmnAttendanceRemote_ListApproval(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        public List<HmnAttendanceRemoteCE> HmnAttendanceRemote_ListMarking(HmnAttendanceRemoteCE obj)
        {

            List<HmnAttendanceRemoteCE> list = new List<HmnAttendanceRemoteCE>();
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.HumanResourceRepository.HmnAttendanceRemote_ListMarking(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        public List<HmnRemoteWorkCE> HmnAttendanceRemote_SeeValidations(HmnRemoteWorkCE obj)
        {
           
            List<HmnRemoteWorkCE> list = new List<HmnRemoteWorkCE>();
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.HumanResourceRepository.HmnAttendanceRemote_SeeValidations(obj);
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
