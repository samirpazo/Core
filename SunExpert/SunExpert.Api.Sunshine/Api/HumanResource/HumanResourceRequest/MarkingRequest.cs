using System;

namespace SunExpert.Api.Sunshine.Api.HumanResource.HumanResourceRequest
{
    public class MarkingRequest
    {
        public int WorkerId { get; set; }
        public DateTime Date { get; set; }
        public string IpAddress { get; set; }
    }

}