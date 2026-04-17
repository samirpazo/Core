using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using SunExpert.Sale.Domain.Customize;
using SunExpert.Sale.Domain.Entity;
using SunExpert.Sale.RepositoryInterface.UoW;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SunExpert.Sale.Service
{
    public partial class SaleService
    {
        public DataTableAdapter SleSaleProgram_P(DataTableRequest dtr)
        {
            DataTableAdapter dta = new DataTableAdapter();
            using (ISaleUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.SaleRepository.SleSaleProgram_P(dtr);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return dta;
        }


        public List<SleSaleProgramCE> SleSaleProgram_L(int SpgWeek)
        {
            List<SleSaleProgramCE> list;
            using (ISaleUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.SaleRepository.SleSaleProgram_L(SpgWeek);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return list;
        }


        public SleSaleProgram SleSaleProgram_S(SleSaleProgram obj)
        {
            using (ISaleUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.SpgID != 0)
                    {
                        if (obj.SleSaleProgramDetails != null)
                        {
                            List<SleSaleProgramDetail> listAdd = obj.SleSaleProgramDetails.Where(x => x.SpdID == 0 || x.SpdID == null).ToList();
                            List<SleSaleProgramDetail> listEdit = obj.SleSaleProgramDetails.Where(x => x.SpdID != 0 && x.SpdID != null).ToList();
                            if (listAdd.Count > 0)
                                uow.SaleRepository.Add<SleSaleProgramDetail>(listAdd);
                            if (listEdit.Count > 0)
                                uow.SaleRepository.Attach<SleSaleProgramDetail>(listEdit);
                        }
                        obj.SleSaleProgramDetails = null;

                        uow.SaleRepository.Attach<SleSaleProgram>(obj);
                    }
                    else
                    {
                        uow.SaleRepository.Add<SleSaleProgram>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw;
                }
            }

            return obj;
        }
    }
}
