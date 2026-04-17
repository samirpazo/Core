using System.Collections.Generic;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Entity;
using SunExpert.InformationTechnology.Domain.Filter;

namespace SunExpert.InformationTechnology.ServiceInterface
{
    public partial interface IInformationTechnologyService
    {
        #region Guardar
        TicFileFolder TicSunDrive_Save(TicFileFolder obj);
        #endregion
        List<TicFileFolderCE> TicFileFolderList(TicFileFolderCE obj);
        List<TicFileFolderDetailCE> TicFileFolderDetailList(TicFileFolderDetailCE obj);
        List<TicFileFolderDetailCE> TicFileFolderDetailListShare(TicFileFolderDetailFilter obj);
        TicFileFolderDetail TicFileFolderDetail_Save(TicFileFolderDetail obj);
        TicFileFolderDetailPermissions TicFileFolderDetailPermissions_Save(TicFileFolderDetailPermissions obj);
        List<TicFileFolderDetailPermissions> SaveFDetailPermissions(TicFileFolderDetailPermissionsFilter obj);
    }
}
