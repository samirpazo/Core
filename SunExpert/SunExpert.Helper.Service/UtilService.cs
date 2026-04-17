using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Helper.Service
{
    public class Util
    {
        public static double DifFec(string intervalo, DateTime f1, DateTime f2)
        {
            double resultado = 0;
            TimeSpan span = f2 - f1;

            if (intervalo == null)
                return resultado;

            switch (intervalo)
            {
                case "n": return span.TotalMinutes;
                case "s": return span.TotalSeconds;
                case "h": return span.TotalHours;
                case "d": return span.TotalDays;
                default: return resultado;
            }
        }

        public static double DifFec(string intervalo, int tipo, DateTime f1, string f2)
        {
            double resultado = 0;
            DateTime fecha1 = f1;
            DateTime fecha2 = DateTime.Now;

            try
            {
                switch (tipo)
                {
                    case 1:
                        fecha2 = new DateTime(
                            int.Parse(f2.Substring(0, 4)),
                            int.Parse(f2.Substring(4, 2)),
                            int.Parse(f2.Substring(6, 2)));
                        break;
                    case 2:
                        fecha2 = DateTime.Parse(f2);
                        break;
                    case 3:
                        if (f2.Trim().Length == 8)
                        {
                            fecha2 = new DateTime(
                                int.Parse(f2.Substring(0, 4)),
                                int.Parse(f2.Substring(4, 2)),
                                int.Parse(f2.Substring(6, 2)));
                        }
                        else
                        {
                            fecha2 = new DateTime(
                                int.Parse(f2.Substring(0, 4)),
                                int.Parse(f2.Substring(4, 2)),
                                int.Parse(f2.Substring(6, 2)),
                                int.Parse(f2.Substring(9, 2)),
                                int.Parse(f2.Substring(12, 2)),
                                int.Parse(f2.Substring(15, 2)));
                        }
                        break;
                }
            }
            catch
            {
                return resultado;
            }

            TimeSpan span = fecha2 - fecha1;

            if (intervalo == null)
                return resultado;

            switch (intervalo)
            {
                case "n": return span.TotalMinutes;
                case "s": return span.TotalSeconds;
                case "h": return span.TotalHours;
                case "d": return span.TotalDays;
                default: return resultado;
            }
        }

        public static double DifFec(string intervalo, int tipo, string f1, DateTime f2)
        {
            double resultado = 0;
            DateTime fecha1 = DateTime.Now;
            DateTime fecha2 = f2;

            try
            {
                switch (tipo)
                {
                    case 1:
                        fecha1 = new DateTime(
                            int.Parse(f1.Substring(0, 4)),
                            int.Parse(f1.Substring(4, 2)),
                            int.Parse(f1.Substring(6, 2)));
                        break;
                    case 2:
                        fecha1 = DateTime.Parse(f1);
                        break;
                    case 3:
                        fecha1 = new DateTime(
                            int.Parse(f1.Substring(0, 4)),
                            int.Parse(f1.Substring(4, 2)),
                            int.Parse(f1.Substring(6, 2)),
                            int.Parse(f1.Substring(9, 2)),
                            int.Parse(f1.Substring(12, 2)),
                            int.Parse(f1.Substring(15, 2)));
                        break;
                }
            }
            catch
            {
                return resultado;
            }

            TimeSpan span = fecha2 - fecha1;

            if (intervalo == null)
                return resultado;

            switch (intervalo)
            {
                case "n": return span.TotalMinutes;
                case "s": return span.TotalSeconds;
                case "h": return span.TotalHours;
                case "d": return span.TotalDays;
                default: return resultado;
            }
        }

        public static double DifFec(string intervalo, int tipo, string f1, string f2)
        {
            double resultado = 0;
            DateTime fecha1 = DateTime.Now;
            DateTime fecha2 = DateTime.Now;

            try
            {
                switch (tipo)
                {
                    case 1:
                        fecha1 = new DateTime(
                            int.Parse(f1.Substring(0, 4)),
                            int.Parse(f1.Substring(4, 2)),
                            int.Parse(f1.Substring(6, 2)));
                        fecha2 = new DateTime(
                            int.Parse(f2.Substring(0, 4)),
                            int.Parse(f2.Substring(4, 2)),
                            int.Parse(f2.Substring(6, 2)));
                        break;
                    case 2:
                        fecha1 = DateTime.Parse(f1);
                        fecha2 = DateTime.Parse(f2);
                        break;
                    case 3:
                        fecha1 = new DateTime(
                            int.Parse(f1.Substring(0, 4)),
                            int.Parse(f1.Substring(4, 2)),
                            int.Parse(f1.Substring(6, 2)),
                            int.Parse(f1.Substring(9, 2)),
                            int.Parse(f1.Substring(12, 2)),
                            int.Parse(f1.Substring(15, 2)));

                        fecha2 = new DateTime(
                            int.Parse(f2.Substring(0, 4)),
                            int.Parse(f2.Substring(4, 2)),
                            int.Parse(f2.Substring(6, 2)),
                            int.Parse(f2.Substring(9, 2)),
                            int.Parse(f2.Substring(12, 2)),
                            int.Parse(f2.Substring(15, 2)));
                        break;
                }
            }
            catch
            {
                return resultado;
            }

            TimeSpan span = fecha2 - fecha1;

            if (intervalo == null)
                return resultado;

            switch (intervalo)
            {
                case "n": return span.TotalMinutes;
                case "s": return span.TotalSeconds;
                case "h": return span.TotalHours;
                case "d": return span.TotalDays;
                default: return resultado;
            }
        }
    }
}
