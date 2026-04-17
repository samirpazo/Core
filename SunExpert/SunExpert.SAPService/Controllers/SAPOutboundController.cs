using Microsoft.AspNetCore.Mvc;
using SunExpert.SAPService.Models;
using SunExpert.SAPService.Services;

namespace SunExpert.SAPService.Controllers
{
    [ApiController]
    [Route("api/sap")]
    public class SAPOutboundController : ControllerBase
    {
        private readonly SAPOutboundService _sapOutboundService;

        public SAPOutboundController(SAPOutboundService sapOutboundService)
        {
            _sapOutboundService = sapOutboundService;
        }

        [HttpPost("loadoutbound")]
        public IActionResult LoadSAPOutbound([FromBody] SAPOutboundRequest request)
        {
            try
            {
                //bool result = _sapOutboundService.ProcessSAPOutbound(request.Requirement, request.UserSAP);
                //if (result)
                //    return Ok(new { message = "Requerimiento procesado correctamente en SAP." });
                //else
                    return BadRequest("Error al procesar el requerimiento.");
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPost("visible")]
        public IActionResult CheckVisibility()
        {
            string architecture = IntPtr.Size == 4 ? "x86 (32 bits)" : "x64 (64 bits)";

            return Ok(new
            {
                message = "API funcionando",
                architecture = architecture
            });
        }
    }
}
