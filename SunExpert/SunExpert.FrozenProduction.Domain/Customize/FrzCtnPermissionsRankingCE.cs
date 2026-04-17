using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    /// <summary>
    /// Resultado del ranking de permisos agrupado por persona.
    /// </summary>
    public class FrzCtnPermissionsRankingCE
    {
        public int    PrsID                { get; set; }
        public string NtpName             { get; set; }
        public string NtpPaternalSurname  { get; set; }
        public string NtpMaternalSurname  { get; set; }
        public string PrsNumberDocument   { get; set; }
        public int    TotalPermissions    { get; set; }
        public int    TotalMinutes        { get; set; }
    }


    public class FrzCtnPermissionsRankingFilter
    {
        public DateTime DateFrom   { get; set; }
        public DateTime DateTo     { get; set; }
        public string   TypePeriod { get; set; }
        public byte?    PpgMotive  { get; set; }
    }
}
