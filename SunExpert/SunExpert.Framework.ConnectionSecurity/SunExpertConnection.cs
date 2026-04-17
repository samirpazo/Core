using System;
using System.Configuration;
using SunExpert.Framework.Encrypt;

namespace SunExpert.Framework.ConnectionSecurity
{
    public static class SunExpertConnection
    {
        const string _ConfigurationEF = "integrated security=False;Min Pool Size=20;persist security info=True;connect timeout=150;MultipleActiveResultSets=True;App=EntityFramework";
        public static string GetConnectionApp()
        {
            string server = ConfigurationManager.AppSettings["CONNECTION_SERVER"];
            string db = ConfigurationManager.AppSettings["CONNECTION_DB"];
            string user = ConfigurationManager.AppSettings["CONNECTION_USER"];
            string password = ConfigurationManager.AppSettings["CONNECTION_PASSWORD"];

            if (user.Trim().Length == 0)
                throw new Exception("Usuario de DB no especificado en .CONFIG");

            if (password.Trim().Length == 0)
                throw new Exception("Contraseña de DB no especificado en .CONFIG");

            //user = Encrypter.Decrypt(user);
            password = Encrypter.Decrypt(password);


            //if (user.Trim().Length == 0)
            //    throw new Exception("Usuario de DB No Decodificable");

            if (password.Trim().Length == 0)
                throw new Exception("Contraseña de DB No Decodificable");

            string connection = string.Format("data source={0};initial catalog={1};user id={2};password={3};{4}", server, db, user, password, _ConfigurationEF);

            return connection;
        }
    }
}
