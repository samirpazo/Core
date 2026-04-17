using System;
using System.IO;
using System.Xml.Serialization;

namespace SunExpert.Helper.Plugin
{
    public class XmlSerializerHelper
    {
        public bool GenerateAndSave<T>(T data, string NameFile)
        {
            try
            {
                XmlSerializer serializer = new XmlSerializer(typeof(T));

                FileStream fStream = File.Open(NameFile, FileMode.Create);

                serializer.Serialize(fStream, data);

                fStream.Close();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
    }
}
