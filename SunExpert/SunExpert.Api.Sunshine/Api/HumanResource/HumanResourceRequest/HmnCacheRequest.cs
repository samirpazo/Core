using System;

namespace SunExpert.Api.Sunshine.Api.HumanResource.HumanResourceRequest
{
    public class HmnCacheRequest
    {
        public int WkrID { get; set; }
        public DateTime InitDate { get; set; }
        public DateTime EndDate { get; set; }
    }
}