using System;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using Sunexpert.FreshProduction.Domain;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.ServiceInterface;
using System.Data;
using System.IO;
using System.Threading.Tasks;
using Aspose.Pdf.Operators;

namespace SunExpert.Api.Sunshine.Api.HumanResource
{
    [Authorize]
    [RoutePrefix("api/HmnGenerateTxt")]
    public class HmnGenerateTxtController : BaseApiController
    {
        IHumanResourceService _humanresourceService;
        public HmnGenerateTxtController(IHumanResourceService humanresourceService)
        {
            _humanresourceService = humanresourceService;
        }

        [HttpPost]
        [Route("list")]
        public IHttpActionResult HmnGenerateTxt_L(HmnGenerateTxtCE filter, int RequestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == RequestID)
                {
                    var dta = _humanresourceService.HmnGenerateTxt_L(filter);
                    return Ok(dta);
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        #region Reporte Excel
        [HttpPost]
        [Route("excel")]
        public HttpResponseMessage HmnGenerateTxtExcel([FromBody] DataTableRequest dtr, int requestID)
        {
           try
           {
               DataTable dt = null;

               string fileName = "";
               string filter = "";

                if (dtr != null && requestID > 0)
                {
                    //dt = _humanresourceService.HmnGenerateTxt_R(dtr);
                    HmnGenerateTxtCE obj = dtr.GetFilter<HmnGenerateTxtCE>();
                    fileName = "Listado de Generación de TxT";
                    filter = "Lista de Generación de TxT en fecha:" + obj.AgtBeginDate.ToString() + " - " + obj.AgtEndDate.ToString();
                }
                else
                {
                    dt = new DataTable();
                }
                var resp = new HttpResponseMessage()
                {
                    Content = new StreamContent(this.GetExcelGeneral(dt, fileName, filter).FileStream)
                };
                resp.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                return resp;
            }
            catch (Exception ex)
            {
                throw ex.GetBaseException();
            }
        }
        #endregion

        [HttpPost]
        [Route("upload-zip")]
        public async Task<IHttpActionResult> UploadZip([FromBody] UploadZipRequest request, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    var fileBytes = Convert.FromBase64String(request.FileContent);
                    var safeFileName = Path.GetFileName(request.FileName);
                    var saveDirectory = "C:\\xd";


                    var savePath = Path.Combine(saveDirectory, safeFileName);
                    await Task.Run(() => System.IO.File.WriteAllBytes(savePath, fileBytes));
                    return Ok(new { Success = true, FilePath = savePath });

                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);

            }

        }

        public class UploadZipRequest
        {
            public string FileName { get; set; }
            public string FileContent { get; set; } // Base64
        }
    }
}