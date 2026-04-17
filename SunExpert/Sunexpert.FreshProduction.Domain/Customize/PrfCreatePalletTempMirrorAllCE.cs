using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Domain.Customize
{
    public class PrfCreatePalletTempMirrorAllCE
    {
        public List<PrfFsmaChange> PalletsOne { get; set; }
        public List<PrfFsmaChange> PalletsTwo { get; set; }

        public byte? FsAction { get; set; }
        public int? UsrCreateID { get; set; }
    }
}
