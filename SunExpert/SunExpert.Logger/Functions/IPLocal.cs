using System;
using System.Windows.Forms;

namespace SunExpert.Logger.Functions
{
    public static class IPLocal
    {

        public static string GetIPLocal()
        {
            try
            {
                string nameHost;

                nameHost = System.Net.Dns.GetHostName();
                System.Net.IPHostEntry esteHost = System.Net.Dns.GetHostEntry(nameHost);
                string ip = esteHost.AddressList[0].ToString();

                return ip;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public static string GetNamePC()
        {
            try
            {
                string namePc;
                string nameUser;
                string PC;


                namePc = SystemInformation.ComputerName;
                nameUser = SystemInformation.UserName;

                PC = namePc + "/" + nameUser;

                return PC;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
    }
}
