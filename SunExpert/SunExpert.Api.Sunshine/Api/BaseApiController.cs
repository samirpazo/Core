using CrystalDecisions.CrystalReports.Engine;
using OfficeOpenXml;
using SunExpert.Helper.Domain;
using SunExpert.Helper.Plugin;
using SunExpert.Helper.Service;
using SunExpert.Helper.ServiceInterface;
using SunExpert.Security.Domain;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Net.Mime;
using System.Security.Claims;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;

namespace SunExpert.Api.Sunshine.Api
{
    public class BaseApiController : ApiController
    {

        public FileStreamResult GetPdfGeneral(ReportDocument report)
        {
            FileStreamResult fsr;
            string contentType = MediaTypeNames.Application.Pdf;


            MemoryStream ms = new MemoryStream(CrystalHelper.ReportDocumentToByte(report));

            fsr = new FileStreamResult(ms, contentType);
            fsr.FileDownloadName = "x.pdf";
            return fsr;
        }

        private ParameterSystemCE _parameter;
        public BaseApiController()
        {

        }
        public BaseApiController(IGenParameterSystemService parameter)
        {
            _parameter = parameter.GetParameters();
        }
        public ParameterSystemCE ParameterDev
        {
            get
            {
                if (_parameter == null)
                    LoadParameterDev();

                return _parameter;
            }
        }
        public SecApplicationUserCE GetCurrentUser(HttpContext httpContext)
        {
            int currentUserId = this.GetCurrentUserId(httpContext);

            if (currentUserId == -1)
                return null;

            SecApplicationUserCE usr = new SecApplicationUserCE();
            usr.UsrID = currentUserId;
            Claim claim = ((ClaimsIdentity)httpContext.User.Identity).Claims.FirstOrDefault(c => c.Type == "SunExpertUsrName");
            usr.UsrName = claim.Value;

            return usr;
        }

        public int GetCurrentUserId(HttpContext httpContext)
        {
            if (!httpContext.User.Identity.IsAuthenticated)
                return -1;

            Claim claim = ((ClaimsIdentity)httpContext.User.Identity).Claims.FirstOrDefault(c => c.Type == "SunExpertUsrID");

            if (claim == null)
                return -1;

            int currentUserId;

            if (!int.TryParse(claim.Value, out currentUserId))
                return -1;

            return currentUserId;
        }

        private void LoadParameterDev()
        {

            GenParameterSystemService controlParameter = GenParameterSystemService.GetInstanceDev();
            _parameter = controlParameter.GetParameters();
            _parameter.ReloadParameter = false;

        }
        public void ReloadParameterDev()
        {
            LoadParameterDev();
        }
        private string _crystalDirectory;
        public string CrystalDirectoryDev
        {
            get
            {
                if (_crystalDirectory == null || _crystalDirectory.Length == 0)
                    _crystalDirectory = ConfigurationManager.AppSettings["PATH_CRYSTAL"];

                return _crystalDirectory;
            }
        }
        private string _root;
        public string Root
        {
            get
            {
                if (_root == null || _root.Length == 0)
                    _root = ConfigurationManager.AppSettings["ROOT_API"];

                return _root;
            }
        }
        #region EPPlus
        public FileStreamResult GetExcelGeneral(DataTable dt, string header, string subheader, int showtitle = 1, int showsubtitle = 1, int showborder = 1, string bgheader = "", string colorheader = "")
        {
            FileStreamResult fsr;
            string contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            ExcelPackage pck = ExportHelper.DataTableToExcelGeneral(dt, header, subheader, showtitle, showsubtitle, showborder, bgheader, colorheader);

            MemoryStream ms = ExportHelper.ExcelToStream(pck);

            fsr = new FileStreamResult(ms, contentType);
            fsr.FileDownloadName = "x.xlsx";


            return fsr;
        }


        public FileStreamResult GetExcelGeneralNew(DataTable dt, string header, string subheader)
        {
            FileStreamResult fsr;
            string contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            ExcelPackage pck = ExportHelper.DataTableToExcelGeneralNew(dt, header, subheader);

            MemoryStream ms = ExportHelper.ExcelToStream(pck);

            fsr = new FileStreamResult(ms, contentType);
            fsr.FileDownloadName = "x.xlsx";


            return fsr;
        }
        #endregion

    }
}
