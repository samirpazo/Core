using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;


namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceContext
    {
        #region HmnBiometricWorker_listWorkersByBiometric
        public List<HmnBiometricWorkerCE> HmnBiometricWorker_listWorkersByBiometric(int BieID)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                   "HmnBiometricWorker_listWorkersByBiometric"
               , SqlHelper.SqlParameter("BieID", BieID)
               );
            List<HmnBiometricWorkerCE> list = ObjContext.Translate<HmnBiometricWorkerCE>(reader).ToList();

            return list;
        }
        #endregion
        #region HmnBiometricWorker_CheckBiometricWorkerExists
        public bool HmnBiometricWorker_CheckBiometricWorkerExists(int WkrID, int BieID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "HmnBiometricWorker_CheckBiometricWorkerExists"
                    , SqlHelper.SqlParameter("WkrID", WkrID)
                    , SqlHelper.SqlParameter("BieID", BieID)
                );
            bool rt = ObjContext.Translate<bool>(reader).FirstOrDefault();
            return rt;
        }
        #endregion
        #region HmnBiometricWorker_P
        public DataTableAdapter HmnBiometricWorker_P(DataTableRequest dtr)
        {
            var filter = dtr.GetFilter<HmnBiometricWorkerFilter>();
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "HmnBiometricWorker_P",
                    SqlHelper.SqlParameter("length", dtr.length),
                    SqlHelper.SqlParameter("Start", dtr.start),
                    SqlHelper.SqlParameter("Column", dtr.orderColumn),
                    SqlHelper.SqlParameter("Dir", dtr.orderDir),
                    SqlHelper.SqlParameter("Search", dtr.searchText),
                    SqlHelper.SqlParameter("BieID", filter.BieID)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<HmnBiometricWorkerCE> list = ObjContext.Translate<HmnBiometricWorkerCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;


        }
        #endregion

        #region HmnBiometricWorkerFingerPrint_L
        public List<HmnBiometricWorkerFingerPrintCE> HmnBiometricWorkerFingerPrint_L(int NtpID)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                   "HmnBiometricWorkerFingerPrint_L"
               , SqlHelper.SqlParameter("NtpID", NtpID)
               );
            List<HmnBiometricWorkerFingerPrintCE> list = ObjContext.Translate<HmnBiometricWorkerFingerPrintCE>(reader).ToList();

            return list;
        }
        #endregion

        #region HmnBiometricWorker_ChangeStatusBiometricWorker
        public bool HmnBiometricWorker_ChangeStatusBiometricWorker(int WkrID, int BieID, int UsrCreateID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "HmnBiometricWorker_ChangeStatusBiometricWorker"
                    , SqlHelper.SqlParameter("WkrID", WkrID)
                    , SqlHelper.SqlParameter("BieID", BieID)
                    , SqlHelper.SqlParameter("UsrCreateID", UsrCreateID)
                );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            bool result = rt > 0 ? true : false;

            return result;
        }
        #endregion
    }
}
