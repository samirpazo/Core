using System;
using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.RepositoryInterface;

namespace SunExpert.HumanResource.Service
{
    public partial class HumanResourceService
    {
        public DataTableAdapter HmnCardByPagination(DataTableRequest dtr, HmnCardCE obj)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.HumanResourceRepository.HmnCardByPagination(dtr, obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }

        public List<HmnCard> HmnCardSave(List<HmnCard> list)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {


                    uow.Add<HmnCard>(list);

                    uow.SaveChangesTransaction();


                    return list;
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }




    }
}
