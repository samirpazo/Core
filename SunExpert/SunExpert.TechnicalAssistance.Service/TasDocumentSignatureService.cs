//using iText.IO.Image;
//using iText.Kernel.Pdf;
//using iText.Kernel.Pdf.Canvas;
//using iText.Layout;
using iTextSharp.text.pdf;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.Repository;
using SunExpert.TechnicalAssistance.RepositoryInterface;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace SunExpert.TechnicalAssistance.Service
{
    public partial class TechnicalAssistanceService
    {

        public DataTableAdapter TasDocumentSignature_P(DataTableRequest dtr)
        {
            try
            {
                DataTableAdapter da = new DataTableAdapter();
                using (ITechnicalAssistanceUoW uow = GetUoWInstance())
                {
                    da = uow.TechnicalAssistanceRepository.TasDocumentSignature_P(dtr);
                }
                return da;
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw ex.GetBaseException();
            }
        }

        public TasDocumentSignature TasDocumentSignature_Save(TasDocumentSignature obj)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.DtsID != 0)
                    {
                        uow.TechnicalAssistanceRepository.Attach<TasDocumentSignature>(obj);
                    }
                    else
                    {
                        uow.TechnicalAssistanceRepository.Add<TasDocumentSignature>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }

                return obj;
            }
        }

        public List<TasDocumentSignatureListMobileCE> TasDocumentSignatureListMobile(DataTableRequest dt)
        {
            List<TasDocumentSignatureListMobileCE> list = new List<TasDocumentSignatureListMobileCE>();

            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasDocumentSignatureListMobile(dt);
                    return list;
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            }
        }

        public void TasDocumentSignature_SaveMobile(TasDocumentSignatureSaveMobile usr, string rutaAnexo)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                string pdfPath = Path.Combine(rutaAnexo, usr.FilePath);
                string tempPath = pdfPath + ".tmp";

                try
                {
                    // 1. Guardar metadatos primero
                    uow.TechnicalAssistanceRepository.TasDocumentSignature_SaveMobile(usr);

                    // 2. Validaciones
                    if (!File.Exists(pdfPath))
                        throw new Exception("Error: El archivo PDF no existe.");

                    if (string.IsNullOrWhiteSpace(usr.SignatureBase64))
                        throw new Exception("Error: Firma Base64 vacía.");

                    // 3. Base64 → Bytes
                    string base64Data = usr.SignatureBase64;
                    if (base64Data.Contains(","))
                        base64Data = base64Data.Split(',')[1];

                    byte[] imageBytes = Convert.FromBase64String(base64Data.Trim());

                    // 4. Procesar PDF
                    using (var reader = new iTextSharp.text.pdf.PdfReader(pdfPath))
                    using (var fs = new FileStream(tempPath, FileMode.Create, FileAccess.Write))
                    using (var stamper = new iTextSharp.text.pdf.PdfStamper(reader, fs))
                    {
                        int pageNum = (usr.page > 0) ? (int)usr.page : 1;

                        if (pageNum > reader.NumberOfPages)
                            pageNum = reader.NumberOfPages;

                        var pageSize = reader.GetPageSize(pageNum);

                        float pageWidth = pageSize.Width;
                        float pageHeight = pageSize.Height;

                        float x_pt = (float)usr.x_norm * pageWidth;
                        float y_top_pt = (float)usr.y_norm * pageHeight;

                        float width_pt = (float)usr.width_norm * pageWidth;
                        float height_pt = (float)usr.height_norm * pageHeight;

                        if (width_pt <= 0 || height_pt <= 0)
                            throw new Exception("Dimensiones inválidas.");

                        float final_y_pt = pageHeight - y_top_pt - height_pt;

                        var img = iTextSharp.text.Image.GetInstance(imageBytes);
                        img.SetAbsolutePosition(x_pt, final_y_pt);
                        img.ScaleAbsolute(width_pt, height_pt);

                        var over = stamper.GetOverContent(pageNum);
                        over.AddImage(img);
                    }

                    // 5. Reemplazo seguro
                    File.Delete(pdfPath);
                    File.Move(tempPath, pdfPath);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);

                    // Limpieza correcta
                    try
                    {
                        if (File.Exists(tempPath))
                            File.Delete(tempPath);
                    }
                    catch { }

                    throw;
                }
            }
        }


        public void TasDocumentSignature_SaveElectronicSignature(TasDocumentSIgnatureSaveElectronicSignature usr, string rutaAnexo)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                string pdfPathOld = Path.Combine(rutaAnexo, usr.FileNameOld);
                string pdfPathNew = Path.Combine(rutaAnexo, usr.FileNameNew);

                try
                {

                    // Validar que existe el archivo nuevo
                    if (!File.Exists(pdfPathNew))
                        throw new Exception("Error: El archivo PDF nuevo no existe.");

                    // Eliminar archivo antiguo (si existe y no es el mismo)
                    if (File.Exists(pdfPathOld) && pdfPathOld != pdfPathNew)
                    {
                        File.Delete(pdfPathOld);
                    }

                    uow.TechnicalAssistanceRepository.TasDocumentSignature_SaveElectronicSignature(usr);

                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                    throw;
                }


            }
        }







        
    }
}
