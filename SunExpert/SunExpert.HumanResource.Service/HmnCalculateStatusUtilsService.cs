using SunExpert.Helper.Service;
using SunExpert.HumanResource.RepositoryInterface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.HumanResource.Service
{
    public partial class HumanResourceService
    {
        public string DayHoliday(string fecha)
        {
            string result = string.Empty;
            try
            {
                // Extraer solo la parte de fecha (primeros 8 caracteres)
                string DateConvert = fecha.Substring(0, Math.Min(8, fecha.Length));

                // Extraer directamente mes, día y año
                string month = DateConvert.Substring(4, 2);
                string day = DateConvert.Substring(6, 2);
                string year = DateConvert.Substring(0, 4);

                using (IHumanResourceUoW uow = GetUoWInstance())
                {
                    // Verificar si es día no laborable
                    DataTable NonWorking = uow.HumanResourceRepository.HmnMarking_HolidayNL(DateConvert);
                    if (NonWorking != null && NonWorking.Rows.Count > 0)
                        return "No Laborable";

                    // Verificar si es feriado
                    DataTable holiday = uow.HumanResourceRepository.HmnMarking_DayHoliday(month, day, year);
                    if (holiday != null && holiday.Rows.Count > 0)
                        return "Feriado";
                }
            }
            catch (Exception ex)
            {
                throw ex.GetBaseException();
            }
            return result;
        }
        private string FormatTime(double totalS)
        {
            int hours = Convert.ToInt32(Math.Truncate(totalS / 3600));
            int minutes = Convert.ToInt32(Math.Truncate((totalS % 3600) / 60));
            int seconds = Convert.ToInt32(Math.Truncate((totalS % 3600) % 60));
            return $"{hours:00}:{minutes:00}:{seconds:00}";
        }
        private string SumTimes(int H, int m, int s)
        {
            int num = ((H * 3600) + (m * 60) + s);
            int hours = num / 3600;
            int minutes = (num % 3600) / 60;
            int seconds = (num % 3600) % 60;
            return $"{hours:00}:{minutes:00}:{seconds:00}";
        }
        private string FormatTime(DateTime Hours1, DateTime Hours2)
        {
            long num = Convert.ToInt64(Util.DifFec("s", 2, Hours1.ToString("HH:mm:ss"), Hours2.ToString("HH:mm:ss")));
            if (num < 0)
                return "00:00:00";

            long hours = num / 3600;
            long minutes = (num % 3600) / 60;
            long seconds = (num % 3600) % 60;
            return $"{hours:00}:{minutes:00}:{seconds:00}";
        }
    }
}
