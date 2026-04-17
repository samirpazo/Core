using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.Management.Domain.Customize;
using SunExpert.Management.Domain.Filter;

namespace SunExpert.Management.ServiceInterface
{
    public partial interface IManagementService
    {
        DataTableAdapter Archivist_P(DataTableRequest dt);
        List<MngArchivistCE> Archivist_SaveCabecera(MngArchivistFilter obj);
        List<MngArchivistDetailCE> Archivist_SaveDetail(MngArchivistDetailFilter obj);
        List<MngArchivistDetailCE> Archivist_updateStatuDetail(MngArchivistDetailFilter obj);
        List<MngArchivistDetailCE> Archivist_uploadSap(MngOpdnFilter obj);
        List<MngArchivistDetailCE> Archivist_DetailByMrcID(MngArchivistDetailFilter obj);

    }
}
