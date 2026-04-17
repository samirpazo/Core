using System;
using SunExpert.Management.Domain.Customize;
using SunExpert.Management.Domain.Entity;
using SunExpert.Management.Repository;


namespace SunExpert.Management.Service
{
    public partial class ManagementService
    {
        //
        public MngOperation MngOperationInsert(MngOperation det, int usrCreate)
        {
            det.UsrCreateID = usrCreate;

            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Add<MngOperation>(det);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }

            return det;
        }
        public MngOperationCE MngDetractionCE_Validation(int DocumentNumber, int Operation)
        {
            MngOperationCE dta = new MngOperationCE();

            using (IManagementUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.ManagementRepository.MngDetractionCE_Validation(DocumentNumber, Operation);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }

    }
}
