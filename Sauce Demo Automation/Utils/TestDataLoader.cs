using System.Collections.Generic;
using System.Xml;

namespace Sauce_Demo_Automation.Utils
{
    public static class TestDataLoader
    {
        public static IEnumerable<object[]> LoadXml(string path)
        {
            XmlDocument doc = new XmlDocument();
            doc.Load(path);

            foreach (XmlNode node in doc.SelectNodes("//User"))
            {
                yield return new object[]
                {
                    node["Username"].InnerText,
                    node["Password"].InnerText
                };
            }
        }
    }
}