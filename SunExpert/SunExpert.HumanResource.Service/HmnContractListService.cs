using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.RepositoryInterface;
using System;
using System.Collections.Generic;

namespace SunExpert.HumanResource.Service
{
    public partial class HumanResourceService
    {
        public List<HmnContractList> HmnContractList_List(string PrsDocumentNumber)
        {

            List<HmnContractList> list = new List<HmnContractList>();
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.HumanResourceRepository.HmnContractList_List(PrsDocumentNumber);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }

        public List<HmnContractListCE> HmnContractList_ListData(HmnContractListCE filter)
        {

            List<HmnContractListCE> list = new List<HmnContractListCE>();
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.HumanResourceRepository.HmnContractList_ListData(filter);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }

        public List<HmnContractListCE> HmnContractList_ListConstant(HmnContractListCE filter)
        {

            List<HmnContractListCE> list = new List<HmnContractListCE>();
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.HumanResourceRepository.HmnContractList_ListConstant(filter);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }

        public List<HmnContractListCertificated> HmnContractList_ListCertificated(int AgcID)
        {

            List<HmnContractListCertificated> list = new List<HmnContractListCertificated>();
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.HumanResourceRepository.HmnContractList_ListCertificated(AgcID);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }

        public List<HmnContractListDataCE> HmnContractList_Save(ref HmnContractListData data)
        {
            List<HmnContractListDataCE> result = new List<HmnContractListDataCE>();

            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    List<HmnContractListDataDetail> details = data.Detail;
                    data.Detail = null;

                    if (data.AgcID != 0)
                    {
                        uow.HumanResourceRepository.Attach(data);
                    }
                    else
                    {
                        uow.HumanResourceRepository.Add(data);
                    }

                    if (details != null)
                    {
                        foreach (var detail in details)
                        {
                            detail.AgcID = data.AgcID;

                            if (detail.AcdID == 0)
                            {
                                uow.HumanResourceRepository.Add(detail);
                            }
                            else
                            {
                                uow.HumanResourceRepository.Attach(detail);
                            }
                        }
                    }
                    uow.SaveChangesTransaction();
                    return result;
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }

        public List<HmnContractListDataCE> HmnContractList_validateGroup(string contractIds, byte TypeLaborDocument)
        {
            List<HmnContractListDataCE> list = new List<HmnContractListDataCE>();

            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.HumanResourceRepository.HmnContractList_validateGroup(contractIds, TypeLaborDocument);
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
