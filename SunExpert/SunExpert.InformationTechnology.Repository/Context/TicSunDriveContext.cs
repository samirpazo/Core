using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Entity;
using SunExpert.InformationTechnology.Domain.Filter;

namespace SunExpert.InformationTechnology.Repository
{
    public partial class InformationTechnologyContext
    {
        #region slist folder
        public List<TicFileFolderCE> TicFileFolderList(TicFileFolderCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "TicFileFolder_L",
                    SqlHelper.SqlParameter("TypeFileDrive", obj.TypeFileDrive),
                    SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)
                );

            List<TicFileFolderCE> list = ObjContext.Translate<TicFileFolderCE>(reader).ToList();

            return list;
        }
        #endregion
        #region slist folderDetail
        public List<TicFileFolderDetailCE> TicFileFolderDetailList(TicFileFolderDetailCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "TicFileFolderDetail_L",
                    SqlHelper.SqlParameter("TypeFileDrive", obj.TypeFileDrive),
                    SqlHelper.SqlParameter("FdrID", obj.FdrID),
                    SqlHelper.SqlParameter("UsrCreateID ", obj.UsrCreateID)
                );

            List<TicFileFolderDetailCE> list = ObjContext.Translate<TicFileFolderDetailCE>(reader).ToList();

            return list;
        }
        #endregion     
        #region slist folderDetail
        public List<TicFileFolderDetailCE> TicFileFolderDetailListShare(TicFileFolderDetailFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "TicFileFolderDetail_ListShare",
                    SqlHelper.SqlParameter("Folders", obj.Folders),
                    SqlHelper.SqlParameter("FdpUserID", obj.FdpUserID)
                );

            List<TicFileFolderDetailCE> list = ObjContext.Translate<TicFileFolderDetailCE>(reader).ToList();

            return list;
        }
        #endregion

        #region guardar permisos
        public List<TicFileFolderDetailPermissions> SaveFDetailPermissions(TicFileFolderDetailPermissionsFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "TicFileFolderDetailPermissions_In",
                    //  SqlHelper.SqlParameter("FdpID", obj.FdpID),
                    //SqlHelper.SqlParameter("FdlID", obj.FdlID),
                    SqlHelper.SqlParameter("FdpUserID", obj.FdpUserID),
                    SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID),
                    SqlHelper.SqlParameter("UsrUpdateID", obj.UsrUpdateID),
                    SqlHelper.SqlParameter("SecStatus", obj.SecStatus),
                    SqlHelper.SqlParameter("tFdlID", obj.tFdlID),
                    SqlHelper.SqlParameter("fFdlID", obj.fFdlID)
                );

            List<TicFileFolderDetailPermissions> list = ObjContext.Translate<TicFileFolderDetailPermissions>(reader).ToList();

            return list;
        }
        #endregion
    }
}
