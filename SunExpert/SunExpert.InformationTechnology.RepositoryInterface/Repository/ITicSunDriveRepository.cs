using System.Collections.Generic;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Entity;
using SunExpert.InformationTechnology.Domain.Filter;

namespace SunExpert.InformationTechnology.RepositoryInterface.Repository
{
    public partial interface IInformationTechnologyRepository
    {
        #region listfolder
        List<TicFileFolderCE> TicFileFolderList(TicFileFolderCE obj);
        #endregion
        #region listfolderDetail
        List<TicFileFolderDetailCE> TicFileFolderDetailList(TicFileFolderDetailCE obj);
        List<TicFileFolderDetailCE> TicFileFolderDetailListShare(TicFileFolderDetailFilter obj);
        List<TicFileFolderDetailPermissions> SaveFDetailPermissions(TicFileFolderDetailPermissionsFilter obj);
        #endregion
    }
}
