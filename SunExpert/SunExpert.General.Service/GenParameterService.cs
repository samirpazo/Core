using SunExpert.General.Domain;
using SunExpert.General.RepositoryInterface;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace SunExpert.General.Service
{
    public partial class GeneralService
    {
        public DataTableAdapter GenParameterByPagination(DataTableRequest dt)
        {
            DataTableAdapter dta = new DataTableAdapter();

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.GeneralRepository.GenParameterByPagination(dt);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }

        public GenParameter GenParameterInsert(GenParameter prm, int usrCreate)
        {
            prm.UsrCreateID = usrCreate;

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Add<GenParameter>(prm);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }

            return prm;
        }

        public GenParameter GenParameterUpdate(GenParameter prm, int usrUpdate)
        {
            prm.UsrUpdateID = usrUpdate;

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Attach<GenParameter>(prm);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return prm;
        }


        public GenParameterCE GenParameter_Search(GenParameterFilter obj)
        {
            GenParameterCE prm = new GenParameterCE();

            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    prm = uow.GeneralRepository.GenParameter_Search(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return prm;
        }


        #region Obtener parametros en lista por nombre
        public List<GenParameterCE> GenParameter_SearchList(string parameters)
        {
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.GeneralRepository.GenParameter_SearchList(parameters);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
        }
        #endregion

        public List<GenParameterCE> GenParameter_Listoptions(GenParameterCE obj)
        {
            using (IGeneralUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.GeneralRepository.GenParameter_Listoptions(obj);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }

        //ConvertToPdf
        public byte[] ConvertToPdf(string sourcePath)
        {
            var ext = Path.GetExtension(sourcePath).ToLowerInvariant();

            // Aquí según la extensión llamas a Word/Excel/PPT
            // Ejemplo de idea con librería ficticia:
            if (IsWord(ext)) return ConvertWordToPdf(sourcePath);
            if (IsExcel(ext)) return ConvertExcelToPdf(sourcePath);
            if (IsPowerPoint(ext)) return ConvertPowerPointToPdf(sourcePath);

            throw new NotImplementedException();
        }
        private static bool IsWord(string ext)
        {
            if (string.IsNullOrEmpty(ext)) return false;
            ext = ext.ToLowerInvariant();
            string[] list = { ".doc", ".docx", ".rtf" };
            return list.Contains(ext);
        }

        private static bool IsExcel(string ext)
        {
            if (string.IsNullOrEmpty(ext)) return false;
            ext = ext.ToLowerInvariant();
            string[] list = { ".xls", ".xlsx" };
            return list.Contains(ext);
        }

        private static bool IsPowerPoint(string ext)
        {
            if (string.IsNullOrEmpty(ext)) return false;
            ext = ext.ToLowerInvariant();
            string[] list = { ".ppt", ".pptx" };
            return list.Contains(ext);
        }

        public byte[] ConvertWordToPdf(string path)
        {
            using (var doc = new Spire.Doc.Document())
            {
                doc.LoadFromFile(path);

                using (var ms = new MemoryStream())
                {
                    doc.SaveToStream(ms, Spire.Doc.FileFormat.PDF);
                    return ms.ToArray();
                }
            }
        }

        public byte[] ConvertExcelToPdf(string path)
        {
            using (var wb = new Spire.Xls.Workbook())
            {
                wb.LoadFromFile(path);

                using (var ms = new MemoryStream())
                {
                    wb.SaveToStream(ms, Spire.Xls.FileFormat.PDF);
                    return ms.ToArray();
                }
            }
        }

        public byte[] ConvertPowerPointToPdf(string path)
        {
            using (var pres = new Spire.Presentation.Presentation())
            {
                pres.LoadFromFile(path);

                using (var ms = new MemoryStream())
                {
                    pres.SaveToFile(ms, Spire.Presentation.FileFormat.PDF);
                    return ms.ToArray();
                }
            }
        }

    }
}
