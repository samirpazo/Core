using System;
using System.Collections.Generic;
using System.Data.SQLite;
using Sunexpert.FreshProduction.Domain;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {

        #region Obtencion de temperaturas desde Zitrap
        public List<PrfZitrapTemperatureCE> PrfZitrapTemperature_L(int ChaID)
        {
            try
            {
                List<PrfZitrapTemperatureCE> list = new List<PrfZitrapTemperatureCE>();

                SQLiteConnection cnn = new SQLiteConnection(@"Data Source= \\tblpro10\c$\ProgramData\Full Gauge\Sitrad\datos.db;" + "New=False;");
                cnn.Open();

                string consult = "select * From ti33ri T0 INNER JOIN instrumentos T1 ON T0.id = T1.id where T0.id = " + ChaID + " limit 1";
                SQLiteCommand cmd = new SQLiteCommand(consult, cnn);
                SQLiteDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {

                    PrfZitrapTemperatureCE obj = new PrfZitrapTemperatureCE();

                    obj.TmpID = Convert.ToInt32(dr[0]);
                    obj.TmpTemperature01 = Convert.ToString(dr[1]);
                    obj.TmpTemperature02 = Convert.ToString(dr[2]);
                    obj.TmpTemperature03 = Convert.ToString(dr[3]);
                    obj.TmpDiferential = Convert.ToInt32(dr[4]);
                    obj.TmpMedia = Convert.ToInt32(dr[5]);
                    obj.ChaDescription = Convert.ToString(dr[13]);
                    obj.ChaStatus = Convert.ToByte(dr[14]);
                    list.Add(obj);
                    obj = null;

                }


                return list;

                cnn.Close();



            }
            catch (Exception ex)
            {
                Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                throw ex;
            }
        }
        #endregion

        #region Obtencion de camaras desde Zitrap
        public List<PrfZitrapChamberCE> PrfZitrapChamber_L()
        {
            try
            {


                List<PrfZitrapChamberCE> list = new List<PrfZitrapChamberCE>();

                SQLiteConnection cnn = new SQLiteConnection(@"Data Source= \\tblpro10\c$\ProgramData\Full Gauge\Sitrad\datos.db;" + "New=False;");
                cnn.Open();

                string consult = "select * from instrumentos";
                SQLiteCommand cmd = new SQLiteCommand(consult, cnn);
                SQLiteDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {

                    PrfZitrapChamberCE obj = new PrfZitrapChamberCE();

                    obj.ChaID = Convert.ToInt32(dr[0]);
                    obj.ChaEndereco = Convert.ToInt32(dr[1]);
                    obj.ChaDescription = Convert.ToString(dr[5]);
                    obj.ChaStatus = Convert.ToByte(dr[6]);
                    list.Add(obj);
                    obj = null;

                }


                return list;

                cnn.Close();



            }
            catch (Exception ex)
            {
                Logger.LogHelper.Log(Logger.LogTarget.File, ex);
                throw ex;
            }
        }
        #endregion

        #region verificar actualizacion de archivo
        //private static void OnChanged(object sender, FileSystemEventArgs e)
        //{
        //    if (e.ChangeType != WatcherChangeTypes.Changed)
        //    {
        //        return;
        //    }
        //    Console.WriteLine($"Changed: {e.FullPath}");
        //}

        //private static void OnCreated(object sender, FileSystemEventArgs e)
        //{
        //    string value = $"Created: {e.FullPath}";
        //    Console.WriteLine(value);
        //}

        //private static void OnDeleted(object sender, FileSystemEventArgs e) =>
        //    Console.WriteLine($"Deleted: {e.FullPath}");

        //private static void OnRenamed(object sender, RenamedEventArgs e)
        //{
        //    Console.WriteLine($"Renamed:");
        //    Console.WriteLine($"    Old: {e.OldFullPath}");
        //    Console.WriteLine($"    New: {e.FullPath}");
        //}

        //private static void OnError(object sender, ErrorEventArgs e) =>
        //    PrintException(e.GetException());

        //private static void PrintException(Exception ex)
        //{
        //    if (ex != null)
        //    {
        //        Console.WriteLine($"Message: {ex.Message}");
        //        Console.WriteLine("Stacktrace:");
        //        Console.WriteLine(ex.StackTrace);
        //        Console.WriteLine();
        //        PrintException(ex.InnerException);
        //    }
        //}


        //public void on()
        //{
        //    var watcher = new FileSystemWatcher(@"\\tblpro10\c$\ProgramData\Full Gauge\Sitrad\");

        //    watcher.NotifyFilter = NotifyFilters.Attributes
        //                         | NotifyFilters.CreationTime
        //                         | NotifyFilters.DirectoryName
        //                         | NotifyFilters.FileName
        //                         | NotifyFilters.LastAccess
        //                         | NotifyFilters.LastWrite
        //                         | NotifyFilters.Security
        //                         | NotifyFilters.Size;

        //    watcher.Changed += OnChanged;
        //    watcher.Created += OnCreated;
        //    watcher.Deleted += OnDeleted;
        //    watcher.Renamed += OnRenamed;
        //    watcher.Error += OnError;

        //    watcher.Filter = "datos.db";
        //    watcher.IncludeSubdirectories = true;
        //    watcher.EnableRaisingEvents = true;

        //    var connection = new HubConnection(ConfigurationManager.AppSettings["ROOT_API"]);
        //    var hub = connection.CreateHubProxy("notification");
        //    connection.Start().Wait();
        //    hub.Invoke("SendMessageCreatePacking",
        //        "updateWaitingChamber"
        //        );

        //    Console.WriteLine("Press enter to exit.");
        //    Console.ReadLine();
        //}

        #endregion
    }
}
