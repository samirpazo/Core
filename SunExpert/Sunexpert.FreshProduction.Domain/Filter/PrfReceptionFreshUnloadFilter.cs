using System;

namespace Sunexpert.FreshProduction.Domain.Filter
{
    public class PrfReceptionFreshUnloadFilter
    {
        public string guia { get; set; }
        public DateTime DateBegin { get; set; }
        public DateTime DateEnd { get; set; }
        public byte TypeTurn { get; set; }
    }
}
