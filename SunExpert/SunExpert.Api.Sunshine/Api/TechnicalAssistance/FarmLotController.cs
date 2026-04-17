using Newtonsoft.Json.Linq;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.Domain.Customize;
using SunExpert.TechnicalAssistance.Domain.Filter;
using SunExpert.TechnicalAssistance.ServiceInterface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Http;

namespace SunExpert.Api.Sunshine.Api.TechnicalAssistance
{
    [Authorize]
    [RoutePrefix("api/farmlot")]
    public class FarmLotController : BaseApiController
    {
        //Actualizado Eli 
        private ITechnicalAssistanceService _technicalAssistanceService;

        public FarmLotController(ITechnicalAssistanceService _technicalAssistanceService)
        {
            this._technicalAssistanceService = _technicalAssistanceService;
        }

        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult TasFarmLotPagination([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {
                        DataTableAdapter dta = _technicalAssistanceService.TasFarmLot_P(dtr);
                        return Ok(dta);
                    }
                    else
                    {
                        return BadRequest("Credenciales Incorrectas");
                    }
                }
                else
                {
                    return BadRequest("Credenciales incorrectas");
                }
            }
            catch (Exception e)
            {
                return BadRequest(e.InnerException?.Message ?? e.Message);
            }
        }

        [HttpPost]
        [Route("save")]
        public IHttpActionResult TasFarmLote_Save(TasFarmLot obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    return Ok(_technicalAssistanceService.TasFarmLot_Save(obj));
                }
                else
                {
                    return BadRequest("Credenciales Incorrectas");
                }
            }
            catch (Exception e)
            {

                return BadRequest(e.Message);
            }
        }


        #region obtener los lotes de los cuales se hacen la transferencia de frescos a congelado
        [HttpPost]
        [Route("searchlottransfer")]
        public IHttpActionResult TasFarmLot_SearchLotTransfer(TasFarmLotFilter obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    return Ok(_technicalAssistanceService.TasFarmLot_SearchLotTransfer(obj));
                }
                else
                {
                    return BadRequest("Credenciales Incorrectas");
                }
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }
        #endregion

        // Geo GETs
        // GET api/farmlot/geoByFag/{fagId}?requestID=1
        [HttpGet]
        [Route("geoByFag/{fagId:int}")]
        public IHttpActionResult GetLotsGeoByFag(int fagId, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent != requestID) return BadRequest("Credenciales Incorrectas");
                var list = _technicalAssistanceService.TasFarmLot_GeoByFag(fagId);
                return Ok(list);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        // GET api/farmlot/geoByParent/{parentFltId}?requestID=1
        [HttpGet]
        [Route("geoByParent/{parentFltId:int}")]
        public IHttpActionResult GetSublotsGeoByParent(int parentFltId, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent != requestID) return BadRequest("Credenciales Incorrectas");
                var list = _technicalAssistanceService.TasFarmSublot_GeoByParent(parentFltId);
                return Ok(list);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        // GeoJSON GETs
        // GET api/farmlot/geojsonById/{fltId}?requestID=1
        [HttpGet]
        [Route("geojsonById/{fltId:int}")]
        public IHttpActionResult GetLotGeoJsonById(int fltId, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent != requestID) return BadRequest("Credenciales Incorrectas");
                var list = _technicalAssistanceService.TasFarmLot_GeoById(fltId);
                var features = new JArray();
                foreach (var g in list)
                {
                    var geom = WktToGeoJson(g.Wkt);
                    if (geom == null) continue;
                    var feat = new JObject
                    {
                        ["type"] = "Feature",
                        ["geometry"] = geom,
                        ["properties"] = new JObject
                        {
                            ["id"] = g.Id,
                            ["name"] = g.Name,
                            ["nivel"] = g.Nivel,
                            ["fundoId"] = g.FundoId,
                            ["loteId"] = g.LoteId,
                            ["Color"] = g.Color
                        }
                    };
                    features.Add(feat);
                }
                var fc = new JObject { ["type"] = "FeatureCollection", ["features"] = features };
                return Ok(fc);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        // GET api/farmlot/geojsonByFag/{fagId}?requestID=1
        [HttpGet]
        [Route("geojsonByFag/{fagId:int}")]
        public IHttpActionResult GetLotsGeoJsonByFag(int fagId, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent != requestID) return BadRequest("Credenciales Incorrectas");
                var list = _technicalAssistanceService.TasFarmLot_GeoByFag(fagId);
                var features = new JArray();
                foreach (var g in list)
                {
                    var geom = WktToGeoJson(g.Wkt);
                    if (geom == null) continue;
                    var feat = new JObject
                    {
                        ["type"] = "Feature",
                        ["geometry"] = geom,
                        ["properties"] = new JObject
                        {
                            ["id"] = g.Id,
                            ["name"] = g.Name,
                            ["nivel"] = g.Nivel,
                            ["fundoId"] = g.FundoId,
                            ["loteId"] = g.LoteId
                        }
                    };
                    features.Add(feat);
                }
                var fc = new JObject { ["type"] = "FeatureCollection", ["features"] = features };
                return Ok(fc);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        // GET api/farmlot/geojsonByParent/{parentFltId}?requestID=1
        [HttpGet]
        [Route("geojsonByParent/{parentFltId:int}")]
        public IHttpActionResult GetSublotsGeoJsonByParent(int parentFltId, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent != requestID) return BadRequest("Credenciales Incorrectas");
                var list = _technicalAssistanceService.TasFarmSublot_GeoByParent(parentFltId);
                var features = new JArray();
                foreach (var g in list)
                {
                    var geom = WktToGeoJson(g.Wkt);
                    if (geom == null) continue;
                    var feat = new JObject
                    {
                        ["type"] = "Feature",
                        ["geometry"] = geom,
                        ["properties"] = new JObject
                        {
                            ["id"] = g.Id,
                            ["name"] = g.Name,
                            ["nivel"] = g.Nivel,
                            ["fundoId"] = g.FundoId,
                            ["loteId"] = g.LoteId
                        }
                    };
                    features.Add(feat);
                }
                var fc = new JObject { ["type"] = "FeatureCollection", ["features"] = features };
                return Ok(fc);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        // Lista mínima de Lotes (sin geometría)
        // GET api/farmlot/list-min?requestID=1&fagId=
        [HttpGet]
        [Route("list-min")]
        public IHttpActionResult GetLotsListMin(int requestID, int? fagId = null)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent != requestID) return BadRequest("Credenciales Incorrectas");
                List<SimpleGeoWktCE> lots = _technicalAssistanceService.TasFarmLot_GeoByFag((int)fagId);
                return Ok(lots);
            }
            catch (System.Exception e)
            {
                return BadRequest(e.InnerException?.Message ?? e.Message);
            }
        }

        // Lista completa de Lotes (sin paginación) usando servicio FarmLot_List
        // GET api/farmlot/list-all?requestID=1&fagId=&includeSublots=true
        [HttpGet]
        [Route("list-all")]
        public IHttpActionResult GetLotsListAll(int requestID, int? fagId = null, bool includeSublots = true, string search = "", int? ZonID = null)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent != requestID) return BadRequest("Credenciales Incorrectas");
                // FarmLot_List(FagID, PrdID, indicador, search, FkFltID)
                int FagID = fagId ?? 0;
                int PrdID = 0;
                int indicador = includeSublots ? 0 : 1;
                int FkFltID = 0;
                var list = _technicalAssistanceService.FarmLot_ListByZone(ZonID, includeSublots, search) ?? new System.Collections.Generic.List<TasFarmLotCE>();
                // filtrar los que tengan el FltLatituded y FltLength decimal y con valores
                list = list.Where(l =>
                {
                    double lat, lon;
                    bool okLat = double.TryParse(l.FltLatituded, out lat);
                    bool okLon = double.TryParse(l.FltLength, out lon);
                    return okLat && okLon;
                }).ToList();
                var arr = new JArray();
                foreach (var l in list)
                {
                    var o = new JObject
                    {
                        ["id"] = l.FltID,
                        ["fagId"] = l.FagID,
                        ["nombre"] = l.FltName,
                        ["level"] = l.FltLevel,
                        ["parentId"] = l.FkFltID,
                        ["lat"] = l.FltLatituded,
                        ["lon"] = l.FltLength,
                        ["FltPlants"] = l.FltPlants,
                        ["FltHectares"] = l.FltHectares,
                        ["CultiveText"] = l.CultiveText,
                        ["FltColor"] = l.FltColor
                    };
                    arr.Add(o);
                }
                return Ok(arr);
            }
            catch (System.Exception e)
            {
                return BadRequest(e.InnerException?.Message ?? e.Message);
            }
        }

        // Nueva lista de Lotes filtrados por zona para selector de rutas
        // GET api/farmlot/list-by-zone?requestID=1&zonId=&includeSublots=true
        [HttpGet]
        [Route("list-by-zone")]
        public IHttpActionResult GetLotsByZone(int requestID, int? zonId = null, bool includeSublots = true, string search = "")
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent != requestID) return BadRequest("Credenciales Incorrectas");

                // Usar el nuevo método que incluye ZonID
                var list = _technicalAssistanceService.FarmLot_ListByZone(zonId, includeSublots, search ?? string.Empty) ?? new System.Collections.Generic.List<TasFarmLotCE>();

                // Solo devolver lotes que tengan coordenadas válidas
                list = list.Where(l =>
                {
                    double lat, lon;
                    bool okLat = double.TryParse(l.FltLatituded, out lat);
                    bool okLon = double.TryParse(l.FltLength, out lon);
                    return okLat && okLon;
                }).ToList();

                var arr = new JArray();
                foreach (var l in list)
                {
                    var o = new JObject
                    {
                        ["id"] = l.FltID,
                        ["fagId"] = l.FagID,
                        ["nombre"] = l.FltName,
                        ["level"] = l.FltLevel,
                        ["parentId"] = l.FkFltID,
                        ["lat"] = l.FltLatituded,
                        ["lon"] = l.FltLength,
                        ["variedad"] = l.VrtDescription
                    };
                    arr.Add(o);
                }
                return Ok(arr);
            }
            catch (System.Exception e)
            {
                return BadRequest(e.InnerException?.Message ?? e.Message);
            }
        }

        // ============ GEOMETRÍA (LOTES) ============
        // POST api/farmlot/geometryWkt?requestID=1  body: { fltId, wkt } o { fltId, geometry: GeoJSON }
        [HttpPost]
        [Route("geometryWkt")]
        public IHttpActionResult UpdateLotGeometry([FromBody] JObject body, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent != requestID) return BadRequest("Credenciales Incorrectas");
                if (body == null) return BadRequest("Body requerido");
                int fltId = (int)(body["fltId"] ?? body["FltID"]);
                string wkt = (string)body["wkt"];
                if (string.IsNullOrWhiteSpace(wkt))
                {
                    var geomToken = ExtractGeometry(body);
                    if (geomToken == null) return BadRequest("geometry o wkt requerido");
                    var type = (string)geomToken["type"];
                    if (string.Equals(type, "Point", System.StringComparison.OrdinalIgnoreCase))
                    {
                        var c = (JArray)geomToken["coordinates"]; // [lng, lat]
                        if (c == null || c.Count < 2) return BadRequest("coordinates inválidos");
                        double lon = (double)c[0];
                        double lat = (double)c[1];
                        _technicalAssistanceService.TasFarmLot_UpdatePoint(fltId, lat, lon);
                        return Ok();
                    }
                    wkt = BuildWkt(geomToken);
                }
                else
                {
                    var s = wkt.Trim();
                    if (s.StartsWith("POINT", System.StringComparison.OrdinalIgnoreCase))
                    {
                        // POINT(lon lat)
                        var inside = s.Substring(s.IndexOf('(') + 1).Trim(' ', ')');
                        var parts = inside.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries);
                        if (parts.Length >= 2)
                        {
                            double lon = double.Parse(parts[0], System.Globalization.CultureInfo.InvariantCulture);
                            double lat = double.Parse(parts[1], System.Globalization.CultureInfo.InvariantCulture);
                            _technicalAssistanceService.TasFarmLot_UpdatePoint(fltId, lat, lon);
                            return Ok();
                        }
                    }
                }
                _technicalAssistanceService.TasFarmLot_UpdateGeometryWkt(fltId, wkt);
                return Ok();
            }
            catch (System.Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        // POST api/farmlot/point?requestID=1  body: { fltId, lat, lon }
        [HttpPost]
        [Route("point")]
        public IHttpActionResult UpdateLotPoint([FromBody] JObject body, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent != requestID) return BadRequest("Credenciales Incorrectas");
                if (body == null) return BadRequest("Body requerido");
                int fltId = (int)(body["fltId"] ?? body["FltID"]);
                JToken latTok, lonTok;
                if (!body.TryGetValue("lat", out latTok) || !body.TryGetValue("lon", out lonTok))
                {
                    latTok = body["FltLatituded"] ?? body["latitud"];
                    lonTok = body["FltLength"] ?? body["longitud"];
                    if (latTok == null || lonTok == null) return BadRequest("lat/lon requeridos");
                }
                var lat = (double)latTok;
                var lon = (double)lonTok;
                _technicalAssistanceService.TasFarmLot_UpdatePoint(fltId, lat, lon);
                return Ok();
            }
            catch (System.Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        private static string BuildWkt(JObject geometry)
        {
            if (geometry == null) return null;
            var type = (string)geometry["type"];
            if (string.Equals(type, "Polygon", System.StringComparison.OrdinalIgnoreCase))
            {
                var rings = (JArray)geometry["coordinates"];
                return PolygonToWkt(rings);
            }
            if (string.Equals(type, "MultiPolygon", System.StringComparison.OrdinalIgnoreCase))
            {
                var polys = (JArray)geometry["coordinates"]; // array of polygons (array of rings)
                var wktPolys = polys.Select(p => PolygonToWkt((JArray)p).Replace("POLYGON", string.Empty).Trim());
                return $"MULTIPOLYGON({string.Join(", ", wktPolys)})";
            }
            if (string.Equals(type, "Point", System.StringComparison.OrdinalIgnoreCase))
            {
                var c = (JArray)geometry["coordinates"]; // [lng, lat]
                var lng = (double)c[0]; var lat = (double)c[1];
                return $"POINT({lng} {lat})";
            }
            return null;
        }
        private static string PolygonToWkt(JArray rings)
        {
            if (rings == null || rings.Count == 0) return null;
            var ringWkts = rings.OfType<JArray>().Select(ToRing).ToList();
            return $"POLYGON({string.Join(", ", ringWkts)})";
        }
        private static JObject ExtractGeometry(JObject body)
        {
            if (body == null) return null;
            var g = body["geometry"] as JObject;
            if (g != null) return g;
            var feat = body["feature"] as JObject;
            if (feat != null)
            {
                var gg = feat["geometry"] as JObject;
                if (gg != null) return gg;
            }
            if (body["type"] != null && body["coordinates"] != null) return body;
            var gstr = body["geometry"] as JValue;
            if (gstr != null && gstr.Type == JTokenType.String)
            {
                try { return JObject.Parse((string)gstr); } catch { }
            }
            return null;
        }
        private static string ToRing(JArray ring)
        {
            var coords = ring.OfType<JArray>().Select(c => new { X = (double)c[0], Y = (double)c[1] }).ToList();
            if (coords.Count == 0) return "";
            var first = coords.First();
            var last = coords.Last();
            if (first.X != last.X || first.Y != last.Y)
                coords.Add(first);
            var seq = string.Join(", ", coords.Select(p => $"{p.X} {p.Y}"));
            return $"({seq})";
        }

        // ---- Utilidad: convertir WKT -> GeoJSON (Point, Polygon, MultiPolygon)
        private static JObject WktToGeoJson(string wkt)
        {
            if (string.IsNullOrWhiteSpace(wkt)) return null;
            var s = wkt.Trim();
            if (s.StartsWith("POINT", StringComparison.OrdinalIgnoreCase))
            {
                var inside = ExtractInside(s);
                var parts = inside.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length < 2) return null;
                double x = double.Parse(parts[0], System.Globalization.CultureInfo.InvariantCulture);
                double y = double.Parse(parts[1], System.Globalization.CultureInfo.InvariantCulture);
                return new JObject { ["type"] = "Point", ["coordinates"] = new JArray(x, y) };
            }
            if (s.StartsWith("POLYGON", StringComparison.OrdinalIgnoreCase))
            {
                var rings = ExtractGroups(s, 2);
                var coords = new JArray();
                foreach (var ring in rings)
                {
                    coords.Add(ParseRingToJArray(ring));
                }
                return new JObject { ["type"] = "Polygon", ["coordinates"] = coords };
            }
            if (s.StartsWith("MULTIPOLYGON", StringComparison.OrdinalIgnoreCase))
            {
                var polys = ExtractGroups(s, 2);
                var mp = new JArray();
                foreach (var poly in polys)
                {
                    var rings = ExtractGroups(poly, 3);
                    var polyCoords = new JArray();
                    foreach (var ring in rings)
                        polyCoords.Add(ParseRingToJArray(ring));
                    mp.Add(polyCoords);
                }
                return new JObject { ["type"] = "MultiPolygon", ["coordinates"] = mp };
            }
            return null;
        }
        private static string ExtractInside(string wktWithParens)
        {
            int first = wktWithParens.IndexOf('(');
            int last = wktWithParens.LastIndexOf(')');
            if (first < 0 || last <= first) return string.Empty;
            return wktWithParens.Substring(first + 1, last - first - 1).Trim();
        }
        private static System.Collections.Generic.List<string> ExtractGroups(string text, int targetDepth)
        {
            var res = new System.Collections.Generic.List<string>();
            int depth = 0; StringBuilder sb = null;
            foreach (var ch in text)
            {
                if (ch == '(')
                {
                    depth++;
                    if (depth == targetDepth) sb = new StringBuilder();
                    else if (depth > targetDepth && sb != null) sb.Append(ch);
                }
                else if (ch == ')')
                {
                    if (depth > targetDepth && sb != null) sb.Append(ch);
                    if (depth == targetDepth && sb != null) { res.Add(sb.ToString()); sb = null; }
                    depth--;
                }
                else
                {
                    if (depth >= targetDepth && sb != null) sb.Append(ch);
                }
            }
            return res;
        }
        private static JArray ParseRingToJArray(string ring)
        {
            var arr = new JArray();
            var parts = ring.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var p in parts)
            {
                var xy = p.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (xy.Length >= 2)
                {
                    double x = double.Parse(xy[0], System.Globalization.CultureInfo.InvariantCulture);
                    double y = double.Parse(xy[1], System.Globalization.CultureInfo.InvariantCulture);
                    arr.Add(new JArray(x, y));
                }
            }
            return arr;
        }


        #region Actualizar lotes aprobados
        [HttpPost]
        [Route("tasfarmlotap")]
        public IHttpActionResult TasFarmLotApproved_I(TasFarmLotCE obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    _technicalAssistanceService.TasFarmLotApproved_I(obj);
                    return Ok();
                }
                else
                {
                    return BadRequest("Credenciales Incorrectas");
                }
            }
            catch (Exception e)
            {

                return BadRequest(e.Message);
            }
        }
        #endregion

        #region Actualización Masiva por Excel
        [HttpPost]
        [Route("update-massive")]
        public IHttpActionResult TasFarmLot_UpdateMassive([FromBody] List<TasFarmLotCE> obj, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    _technicalAssistanceService.TasFarmLot_UpdateMassive(obj);
                    return Ok();
                }
                else
                {
                    return BadRequest("Credenciales Incorrectas");
                }
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        #endregion



    }
}