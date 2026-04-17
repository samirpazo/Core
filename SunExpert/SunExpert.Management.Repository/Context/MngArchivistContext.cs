using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.Management.Domain.Customize;
using SunExpert.Management.Domain.Filter;

namespace SunExpert.Management.Repository
{
    public partial class ManagementContext
    {
        public DataTableAdapter Archivist_P(DataTableRequest dt)
        {
            MngArchivistCE obj = dt.GetFilter<MngArchivistCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "MngArchivist_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("DateBegin", obj.DateBegin)
                , SqlHelper.SqlParameter("DateEnd", obj.DateEnd)
                , SqlHelper.SqlParameter("typeDocumentsSap ", obj.typeDocumentsSap)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<MngArchivistCE> list = ObjContext.Translate<MngArchivistCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);

            return dta;
        }
        public List<MngArchivistCE> Archivist_SaveCabecera(MngArchivistFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "Archivist_SaveCabecera",
                    SqlHelper.SqlParameter("typeDocumentsSap", obj.typeDocumentsSap),
                    SqlHelper.SqlParameter("MrcAdjunto1", obj.MrcAdjunto1),
                    SqlHelper.SqlParameter("MrcAdjunto2", obj.MrcAdjunto2),
                    SqlHelper.SqlParameter("MrcAdjunto3", obj.MrcAdjunto3),
                    SqlHelper.SqlParameter("MrcAdjunto4", obj.MrcAdjunto4),
                    SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)
                );

            List<MngArchivistCE> list = ObjContext.Translate<MngArchivistCE>(reader).ToList();

            return list;
        }
        public List<MngArchivistDetailCE> Archivist_DetailByMrcID(MngArchivistDetailFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "MngArchivistDetailByMrcID",
                    SqlHelper.SqlParameter("MrcID", obj.MrcID)
                );

            List<MngArchivistDetailCE> list = ObjContext.Translate<MngArchivistDetailCE>(reader).ToList();

            return list;
        }
        public List<MngArchivistDetailCE> Archivist_SaveDetail(MngArchivistDetailFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "Archivist_SaveDetail",
                    SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID),
                    SqlHelper.SqlParameter("McdNumDocument", obj.McdNumDocument),
                    SqlHelper.SqlParameter("MrcID", obj.MrcID)
                );

            List<MngArchivistDetailCE> list = ObjContext.Translate<MngArchivistDetailCE>(reader).ToList();

            return list;
        }
        public List<MngArchivistDetailCE> Archivist_updateStatuDetail(MngArchivistDetailFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "MngArchivistDetail_U",
                    SqlHelper.SqlParameter("UsrUpdateID", obj.UsrUpdateID),
                    SqlHelper.SqlParameter("McdID", obj.McdID)
                );

            List<MngArchivistDetailCE> list = ObjContext.Translate<MngArchivistDetailCE>(reader).ToList();

            return list;
        }
        public List<MngArchivistDetailCE> Archivist_uploadSap(MngOpdnFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "UploadinSap_U",
                    SqlHelper.SqlParameter("U_syp_anexo1", obj.U_syp_anexo1),
                    SqlHelper.SqlParameter("U_syp_anexo2", obj.U_syp_anexo2),
                    SqlHelper.SqlParameter("U_syp_anexo3", obj.U_syp_anexo3),
                    SqlHelper.SqlParameter("U_syp_anexo4", obj.U_syp_anexo4),
                    SqlHelper.SqlParameter("DocNum", obj.DocNum),
                    SqlHelper.SqlParameter("tipoDocumento", obj.tipoDocumento),
                    SqlHelper.SqlParameter("MrcId", obj.MrcID)
                );

            List<MngArchivistDetailCE> list = ObjContext.Translate<MngArchivistDetailCE>(reader).ToList();

            return list;
        }

    }
}
