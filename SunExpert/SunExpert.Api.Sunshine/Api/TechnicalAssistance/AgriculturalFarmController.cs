using Newtonsoft.Json.Linq;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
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
    [RoutePrefix("api/agricultural")]
    public class AgriculturalFarmController : BaseApiController
    {
        //
        private ITechnicalAssistanceService _technicalAssistanceService;

        public AgriculturalFarmController(ITechnicalAssistanceService _technicalAssistanceService)
        {
            this._technicalAssistanceService = _technicalAssistanceService;
        }
        [HttpPost]
        [Route("pagination")]
        public IHttpActionResult TasAgriculturalFarmPagination([FromBody] DataTableRequest dtr, int requestID)
        {
            try
            {
                if (dtr != null && requestID > 0)
                {
                    int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                    if (usrCurrent == requestID)
                    {

                        DataTableAdapter dta = _technicalAssistanceService.TasAgriculturalFarm_P(dtr);
                        return Ok(dta);
                    }
                    else
                        return BadRequest("Credenciales Incorrectas");
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.InnerException?.Message ?? e.Message);
            }
        }

        [HttpPost]
        [Route("save")]
        public IHttpActionResult TasAgriculturalFarm_Save([FromBody] TasAgriculturalFarm taf, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);

                if (usrCurrent == requestID)
                {
                    // Asegurar que el guardado estándar no toque la geometría
                    if (taf != null) taf.FagGeom = null;

                    if (taf.FagID > 0)
                    {
                        taf = _technicalAssistanceService.TasAgriculturalFarmUpdate(taf, requestID);
                    }
                    else
                    {
                        taf = _technicalAssistanceService.TasAgriculturalFarmInsert(taf, requestID);
                    }
                    return Ok(taf);
                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        [HttpPost]
        [Route("listFarm")]
        public IHttpActionResult AgriculturalFarmLot(TasCodSenasaFilter Senasa, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    List<TasAgriculturalFarmCE> list = new List<TasAgriculturalFarmCE>();
                    list = _technicalAssistanceService.AgriculturalFarmLot(Senasa);
                    return Ok(list);


                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception EX)
            {
                return BadRequest(EX.Message);
            }
        }


        [HttpPost]
        [Route("listFarmByFltIDs")]
        public IHttpActionResult TasFarmLots_byFltIDs(TasCodSenasaFilter Senasa, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent == requestID)
                {
                    List<TasAgriculturalFarmCE> list = new List<TasAgriculturalFarmCE>();
                    list = _technicalAssistanceService.TasFarmLots_byFltIDs(Senasa);
                    return Ok(list);


                }
                else
                    return BadRequest("Credenciales Incorrectas");
            }
            catch (Exception EX)
            {
                return BadRequest(EX.Message);
            }
        }

        // GET api/agricultural/geo?minLon=&minLat=&maxLon=&maxLat=&requestID=
        [HttpGet]
        [Route("geo")]
        public IHttpActionResult GetFarmsGeo(double? minLon = null, double? minLat = null, double? maxLon = null, double? maxLat = null, int requestID = 0)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent != requestID) return BadRequest("Credenciales Incorrectas");
                var list = _technicalAssistanceService.AgriculturalFarm_Geo(minLon, minLat, maxLon, maxLat);
                return Ok(list);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        // GeoJSON: FeatureCollection de Fundos
        // GET api/agricultural/geojson?minLon=&minLat=&maxLon=&maxLat=&requestID=
        [HttpGet]
        [Route("geojson")]
        public IHttpActionResult GetFarmsGeoJson(double? minLon = null, double? minLat = null, double? maxLon = null, double? maxLat = null, int requestID = 0)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent != requestID) return BadRequest("Credenciales Incorrectas");
                var list = _technicalAssistanceService.AgriculturalFarm_Geo(minLon, minLat, maxLon, maxLat);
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

        // GET api/agricultural/geojsonById/{fagId}?requestID=
        [HttpGet]
        [Route("geojsonById/{fagId:int}")]
        public IHttpActionResult GetFarmGeoJsonById(int fagId, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent != requestID) return BadRequest("Credenciales Incorrectas");
                var list = _technicalAssistanceService.AgriculturalFarm_GeoById(fagId);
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

        // Estructura jerárquica Fundo -> Lotes -> Sublotes (solo activos)
        // GET api/agricultural/hierarchy?requestID=
        [HttpGet]
        [Route("hierarchy")]
        public IHttpActionResult GetHierarchy(int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent != requestID) return BadRequest("Credenciales Incorrectas");

                // Fundos activos con geometría opcional
                var fundos = _technicalAssistanceService.AgriculturalFarm_Geo(null, null, null, null);
                // Lotes por fundo
                var result = new JArray();
                foreach (var f in fundos)
                {
                    var fObj = new JObject
                    {
                        ["id"] = f.Id,
                        ["nombre"] = f.Name,
                        ["nivel"] = f.Nivel,
                        ["fundoId"] = f.FundoId,
                        ["geometry"] = WktToGeoJson(f.Wkt)
                    };
                    // lotes activos del fundo
                    var lotes = _technicalAssistanceService.TasFarmLot_GeoByFag(f.Id);
                    var lotArr = new JArray();
                    foreach (var l in lotes)
                    {
                        var lObj = new JObject
                        {
                            ["id"] = l.Id,
                            ["nombre"] = l.Name,
                            ["nivel"] = l.Nivel,
                            ["fundoId"] = l.FundoId,
                            ["loteId"] = l.LoteId,
                            ["geometry"] = WktToGeoJson(l.Wkt)
                        };
                        // sublotes por lote padre (cuando aplique)
                        var subs = _technicalAssistanceService.TasFarmSublot_GeoByParent(l.Id);
                        var subArr = new JArray();
                        foreach (var s in subs)
                        {
                            subArr.Add(new JObject
                            {
                                ["id"] = s.Id,
                                ["nombre"] = s.Name,
                                ["nivel"] = s.Nivel,
                                ["fundoId"] = s.FundoId,
                                ["loteId"] = s.LoteId,
                                ["geometry"] = WktToGeoJson(s.Wkt)
                            });
                        }
                        lObj["children"] = subArr;
                        lotArr.Add(lObj);
                    }
                    fObj["children"] = lotArr;
                    result.Add(fObj);
                }
                return Ok(result);
            }
            catch (Exception e)
            {
                return BadRequest(e.InnerException?.Message ?? e.Message);
            }
        }

        // Lista mínima de Fundos (sin geometría)
        // GET api/agricultural/list-min?requestID=
        [HttpGet]
        [Route("list-min")]
        public IHttpActionResult GetFarmsListMin(int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent != requestID) return BadRequest("Credenciales Incorrectas");
                var dtr = new DataTableRequest { start = 0, length = 5000 };
                var dta = _technicalAssistanceService.TasAgriculturalFarm_P(dtr);
                // Serializar genérico y proyectar solo campos mínimos
                var jo = JObject.FromObject(dta);
                var arr = (JArray)(jo["items"] ?? jo["Items"] ?? jo["data"] ?? jo["Data"] ?? new JArray());
                var outArr = new JArray();
                foreach (var it in arr)
                {
                    var o = new JObject
                    {
                        ["id"] = it["FagID"] ?? it["Id"] ?? it["id"],
                        ["nombre"] = it["FagName"] ?? it["Name"] ?? it["nombre"],
                        ["lat"] = it["FagLatitude"] ?? it["Lat"] ?? it["lat"],
                        ["lon"] = it["FagLength"] ?? it["Lon"] ?? it["lng"] ?? it["lon"]
                    };
                    outArr.Add(o);
                }
                return Ok(outArr);
            }
            catch (Exception e)
            {
                return BadRequest(e.InnerException?.Message ?? e.Message);
            }
        }

        // Lista completa de Fundos (sin paginación) usando AgriculturalFarm_List
        // GET api/agricultural/list-all?requestID=1&search=
        [HttpGet]
        [Route("list-all")]
        public IHttpActionResult GetFarmsListAll(int requestID, string search = "")
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent != requestID) return BadRequest("Credenciales Incorrectas");
                int PrdID = 0;
                var list = _technicalAssistanceService.AgriculturalFarm_List(PrdID, search) ?? new List<TasAgriculturalFarmCE>();
                var arr = new JArray();
                foreach (var f in list)
                {
                    var o = new JObject
                    {
                        ["id"] = f.FagID,
                        ["nombre"] = f.FagName,
                        ["lat"] = f.FltLatituded,
                        ["lon"] = f.FltLength
                    };
                    arr.Add(o);
                }
                return Ok(arr);
            }
            catch (Exception e)
            {
                return BadRequest(e.InnerException?.Message ?? e.Message);
            }
        }

        // ============ GEOMETRÍA (FUNDOS) ============
        // POST api/agricultural/geometryWkt?requestID=1  body: { fagId, wkt } o { fagId, geometry: GeoJSON }
        [HttpPost]
        [Route("geometryWkt")]
        public IHttpActionResult UpdateFarmGeometry([FromBody] JObject body, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent != requestID) return BadRequest("Credenciales Incorrectas");

                if (body == null) return BadRequest("Body requerido");
                int fagId = (int)(body["fagId"] ?? body["FagID"]);
                string wkt = (string)body["wkt"];
                if (string.IsNullOrWhiteSpace(wkt))
                {
                    var geomToken = ExtractGeometry(body);
                    if (geomToken == null) return BadRequest("geometry o wkt requerido");
                    var type = (string)geomToken["type"];
                    if (string.Equals(type, "Point", StringComparison.OrdinalIgnoreCase))
                    {
                        var c = (JArray)geomToken["coordinates"]; // [lng, lat]
                        if (c == null || c.Count < 2) return BadRequest("coordinates inválidos");
                        double lon = (double)c[0];
                        double lat = (double)c[1];
                        _technicalAssistanceService.TasAgriculturalFarm_UpdatePoint(fagId, lat, lon);
                        return Ok();
                    }
                    wkt = BuildWkt(geomToken);
                }
                else
                {
                    var s = wkt.Trim();
                    if (s.StartsWith("POINT", StringComparison.OrdinalIgnoreCase))
                    {
                        var inside = s.Substring(s.IndexOf('(') + 1).Trim(' ', ')');
                        var parts = inside.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                        if (parts.Length >= 2)
                        {
                            double lon = double.Parse(parts[0], System.Globalization.CultureInfo.InvariantCulture);
                            double lat = double.Parse(parts[1], System.Globalization.CultureInfo.InvariantCulture);
                            _technicalAssistanceService.TasAgriculturalFarm_UpdatePoint(fagId, lat, lon);
                            return Ok();
                        }
                    }
                }
                _technicalAssistanceService.TasAgriculturalFarm_UpdateGeometryWkt(fagId, wkt);
                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        // POST api/agricultural/point?requestID=1  body: { fagId, lat, lon }
        [HttpPost]
        [Route("point")]
        public IHttpActionResult UpdateFarmPoint([FromBody] JObject body, int requestID)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent != requestID) return BadRequest("Credenciales Incorrectas");
                if (body == null) return BadRequest("Body requerido");
                int fagId = (int)(body["fagId"] ?? body["FagID"]);
                JToken latTok, lonTok;
                if (!body.TryGetValue("lat", out latTok) || !body.TryGetValue("lon", out lonTok))
                {
                    // Fallback a nombres del modelo
                    latTok = body["FagLatitude"] ?? body["latitud"];
                    lonTok = body["FagLength"] ?? body["longitud"];
                    if (latTok == null || lonTok == null) return BadRequest("lat/lon requeridos");
                }
                var lat = (double)latTok;
                var lon = (double)lonTok;
                _technicalAssistanceService.TasAgriculturalFarm_UpdatePoint(fagId, lat, lon);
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
            // 1) geometry directo
            var g = body["geometry"] as JObject;
            if (g != null) return g;
            // 2) feature.geometry
            var feat = body["feature"] as JObject;
            if (feat != null)
            {
                var gg = feat["geometry"] as JObject;
                if (gg != null) return gg;
            }
            // 3) cuerpo es un geometry
            if (body["type"] != null && body["coordinates"] != null) return body;
            // 4) geometry como string JSON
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
                // Primero extraer cada POLYGON (grupos a profundidad 2)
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
            // ring: "x y, x y, ..."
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

        [HttpGet]
        [Route("nearby")]
        public IHttpActionResult GetNearbyFarms(double lat, double lon, int radius = 10, int requestID = 0)
        {
            try
            {
                int usrCurrent = base.GetCurrentUserId(HttpContext.Current);
                if (usrCurrent != requestID) return BadRequest("Credenciales Incorrectas");

                // Llama al servicio (SP) que trae WKT + metadata de fundos cercanos
                var list = _technicalAssistanceService.AgriculturalFarm_GeoNearby(lat, lon, radius);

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
                            ["id"] = g.Id,          // Id del registro de geometría/fundo
                            ["name"] = g.Name,      // Nombre del fundo
                            ["nivel"] = g.Nivel,    // Si manejas niveles/jerarquías
                            ["FagID"] = g.FundoId,  // Clave del fundo (match con FagID del front)
                            ["LoteId"] = g.LoteId   // Opcional si aplica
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
    }
}
