using System;
using System.Linq;
using HtmlAgilityPack;

namespace SunExpert.Helper.ExchangeRate
{
    public static class ExchangeRateHelper
    {
        private const string _urlSBS = "https://www.sbs.gob.pe/app/pp/SISTIP_PORTAL/Paginas/Publicacion/TipoCambioPromedio.aspx";

        public static void GetExchangeRate(DateTime rateDate, out decimal rateUSD, out decimal rateEUR, out decimal rateLIB, out decimal rateMXN, string html)
        {
            try
            {
                decimal USD = 0
                    , EUR = 0
                    , LIB = 0
                    , MXN = 0;

                //HtmlWeb web = new HtmlWeb();

                //HtmlDocument document = web.Load(_urlSBS);
                HtmlDocument document = new HtmlDocument();
                document.LoadHtml(html);



                HtmlNode node = document.GetElementbyId("ctl00_cphContent_rgTipoCambio_ctl00");

                string currency;
                if (node == null)
                {
                    throw new Exception("[Helper][ExchangeRate] No se encontro elementos de Tipo de Cambio");
                }

                node.Element("tbody").Descendants("tr").All(x =>
                {
                    currency = x.Elements("td").First().InnerText.Trim().ToUpper();

                    if (currency == "DÓLAR DE N.A.")
                        USD = decimal.Parse(x.Elements("td").Last().InnerText);
                    if (currency == "EURO")
                        EUR = decimal.Parse(x.Elements("td").Last().InnerText);
                    if (currency == "LIBRA ESTERLINA")
                        LIB = decimal.Parse(x.Elements("td").Last().InnerText);
                    if (currency == "PESO MEXICANO")
                        MXN = decimal.Parse(x.Elements("td").Last().InnerText);

                    return true;
                });

                rateUSD = USD;
                rateEUR = EUR;
                rateLIB = LIB;
                rateMXN = MXN;
            }
            catch (Exception e)
            {
                throw new Exception("[Helper][ExchangeRate] " + e.GetBaseException().Message);
            }
        }
    }
}
