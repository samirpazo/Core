using Newtonsoft.Json.Linq;
using SunExpert.Api.Sunshine.Api;
using SunExpert.QueryManager.Domain.Customize;
using SunExpert.QueryManager.Domain.Entity;
using SunExpert.QueryManager.ServiceInterface;
using SunExpert.TechnicalAssistance.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;

namespace SunExpert.Api.Sunshine.Api.Sync
{
    [Authorize]
    [RoutePrefix("api/sync")]
    public class SyncController : BaseApiController
    {
        private readonly IQueryManagerService _queryManagerService;
        private readonly SunExpert.TechnicalAssistance.ServiceInterface.ITechnicalAssistanceService _technicalAssistanceService;

        public SyncController(IQueryManagerService queryManagerService, SunExpert.TechnicalAssistance.ServiceInterface.ITechnicalAssistanceService technicalAssistanceService)
        {
            _queryManagerService = queryManagerService;
            _technicalAssistanceService = technicalAssistanceService;
        }

        [HttpPost]
        [Route("saveCascade")]
        public IHttpActionResult SaveCascade([FromBody] TasTechnicalVisit body)
        {
            try
            {
                _technicalAssistanceService.TasTechnicalVisit_SaveCascade(body);
                return Ok(new
                {
                    TvID = body.TvID,
                    VstID = body.TasVisits?.FirstOrDefault()?.VstID ?? 0,
                });
            }
            catch (Exception ex)
            {
                // Log exception
                return BadRequest(ex.Message);
            }
        }
    }
}
