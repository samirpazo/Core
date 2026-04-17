using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.Management.Domain;

namespace SunExpert.Management.ServiceInterface
{
    public partial interface IManagementService
    {
        #region MngFuelVoucher
        DataTableAdapter MngFuelVoucherCEPagination(DataTableRequest dt);
        void MngFuelVouchersInsert(List<MngFuelVoucher> iss, int usrCreate);
        MngFuelVoucher MngFuelVoucherInsert(MngFuelVoucher iss, int usrCreate);
        MngFuelVoucher MngFuelVoucherUpdate(MngFuelVoucher iss, int usrUpdate);
        MngFuelVoucherCE MngFuelVoucherCERecord(MngFuelVoucherCE obj);

        #endregion
    }
}
