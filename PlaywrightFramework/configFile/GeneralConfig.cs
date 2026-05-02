using System;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;

namespace PlaywrightFramework.configFile
{
    public class GeneralConfig
    {
        private const string SHARE_DATA_FILE = "\\shareData.config";

        public static async Task<T> CreateConfigAsync<T>() where T : class
        {
            var projectDirectory = await GetDirectoryPathAsync();
            projectDirectory += SHARE_DATA_FILE;

            XmlDocument doc = new XmlDocument();
            await Task.Run(() => doc.Load(projectDirectory));

            var desiredNode = doc.DocumentElement.SelectSingleNode("/configuration/" + typeof(T).Name);

            XmlSerializer serializer = new XmlSerializer(typeof(T));
            return serializer.Deserialize(new MemoryStream(Encoding.UTF8.GetBytes(desiredNode.OuterXml))) as T;
        }

        public static async Task<string> GetDirectoryPathAsync()
        {
            return await Task.Run(() =>
            {
                string path = AppDomain.CurrentDomain.BaseDirectory;
                if (path.Contains("\\bin\\Debug"))
                {
                    return Directory.GetParent(path).Parent.Parent.Parent.FullName + "\\";
                }
                else
                {
                    return Directory.GetParent(path).Parent.Parent.Parent.Parent.FullName + "\\";
                }
            });
        }
    }
}
