using System.Collections.Generic;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Entity;
using SunExpert.InformationTechnology.Domain.Filter;

namespace SunExpert.InformationTechnology.Repository
{
    public partial class InformationTechnologyRepository
    {
        #region search folder
        public List<TicFileFolderCE> TicFileFolderList(TicFileFolderCE obj)
        {
            return _DbContext.TicFileFolderList(obj);
        }
        #endregion

        #region search folderdetail
        public List<TicFileFolderDetailCE> TicFileFolderDetailList(TicFileFolderDetailCE obj)
        {
            return _DbContext.TicFileFolderDetailList(obj);
        }
        #endregion
        #region search folderdetail
        public List<TicFileFolderDetailCE> TicFileFolderDetailListShare(TicFileFolderDetailFilter obj)
        {
            return _DbContext.TicFileFolderDetailListShare(obj);
        }
        #endregion

        public List<TicFileFolderDetailPermissions> SaveFDetailPermissions(TicFileFolderDetailPermissionsFilter obj)
        {
            return _DbContext.SaveFDetailPermissions(obj);
        }
    }
}
