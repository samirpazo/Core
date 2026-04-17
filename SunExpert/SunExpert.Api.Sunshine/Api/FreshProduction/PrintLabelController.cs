using System;
using System.Web;
using System.Web.Http;
//using LppxLT;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.FreshProduction.ServiceInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.Api.Sunshine.Api.FreshProduction
{
    [Authorize]
    [RoutePrefix("api/printlabel")]
    public class PrintLabelController : BaseApiController
    {
        private IFreshProductionService _freshProductionService;
        //private ILppxLT app;
        public PrintLabelController(IFreshProductionService _freshProductionService)
        {
            this._freshProductionService = _freshProductionService;
        }
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult PrfPrintLabel_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null)
                {
                    int usr = base.GetCurrentUserId(HttpContext.Current);
                    if (usr == requestID)
                    {
                        DataTableAdapter da = _freshProductionService.PrintLabel_P(dtr);
                        return Ok(da);
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Paginación Incorrecta");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("paginationList")]
        public IHttpActionResult PrfListPrintLabel_P([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null)
                {
                    int usr = base.GetCurrentUserId(HttpContext.Current);
                    if (usr == requestID)
                    {
                        DataTableAdapter da = _freshProductionService.ListPrintLabel_P(dtr);
                        return Ok(da);
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Paginación Incorrecta");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("save")]
        public IHttpActionResult PrfPrintLabel_Save(PrfPrintLabel obj, int requestID)
        {
            try
            {
                obj.SecCreate = DateTime.Now;
                obj.SecUpdate = DateTime.Now;
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    return Ok(_freshProductionService.PrfPrintLabel_S(obj));
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        //[HttpPost]
        //[Route("printLabel")]
        //public IHttpActionResult PrfPrintLabel_PL(PrfPrintLabel obj, int requestID)
        //{
        //    //var  app = new ILppxLT();

        //   // LabelManager2.Application app = null;


        //    //app.

        //    ILppxLT app = null;
        //    string filePath = "D:\\Luis Ancajima\\Etiqueta estandar_JSC GRAND TRADE.lab";

        //    try
        //    {
        //        GC.Collect();
        //        GC.WaitForPendingFinalizers();
        //        app = new ILppxLT();
        //        // app = new LabelManager2.Application();
        //        //  app = new LppxLT.ILppxLT();

        //         var mensaje = "prueba";
        //         //var labelDoc = app.(");
        //         bool opened = app.OpenDocument(filePath, false);

        //        // app.Documents.Open(filePath, false);

        //         if(opened)
        //         {
        //             mensaje = "Documento Abierto Correctamente";                   
        //         }
        //         else
        //         {
        //             mensaje = "Documento Abierto Correctamente";                 
        //         }

        //         //app.SetVariableValue("Var0", obj.Quantity.ToString());

        //         //mensaje = app.GetVariableValue("Var0");

        //         /*if (app.PrintDocument(10, 1, 0, 1, 1, ""))
        //         {
        //             mensaje = "Impresion Realizada";
        //         }
        //         else
        //         {
        //             mensaje = "Error en la Impresion";
        //         }

        //         Console.WriteLine(mensaje);*/

        //        //app.SaveDocument();


        //        // Cerrar documento
        //        app.CloseDocument(filePath,true); // true = guardar cambios
        //        //app.Quit();
        //        Marshal.ReleaseComObject(app);
        //        return Ok(mensaje);

        //        /*int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
        //        if (usrCurrent == requestID)
        //        {
        //            return Ok(_freshProductionService.PrfPrintLabel_PL(obj));
        //        }
        //        else
        //            return BadRequest("Credenciales Incorrectas");*/

        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(ex.Message);
        //    }
        //    finally
        //    {
        //         // Cierra el documento y la aplicación
        //         //app.CloseDocument(filePath, true);
        //         //app.Quit();
        //         //Marshal.ReleaseComObject(app);
        //    }
        //}

    }
}
