using System;
using System.Text;
using System.Xml;
using System.Collections.Generic;

namespace Utils
{
    /// <summary>
    /// 来自 FairyGUI.Utils
    /// </summary>
    internal class XmlUtils
    {

        /// <summary>
        /// 解析字典。
        /// </summary>
        /// <param name="xmlText">要解析的字典文本。</param>
        /// <returns>是否解析字典成功。</returns>
        public static bool ParseDictionary(string xmlText, Dictionary<string, string> dic)
        {
            XmlDocument xmlDocument = new XmlDocument();
            xmlDocument.LoadXml(xmlText);
            XmlNode xmlRoot = xmlDocument.SelectSingleNode("Dictionaries");
            XmlNodeList xmlNodeDictionaryList = xmlRoot.ChildNodes;
            for (int i = 0; i < xmlNodeDictionaryList.Count; i++)
            {
                XmlNode xmlNodeDictionary = xmlNodeDictionaryList.Item(i);
                if (xmlNodeDictionary.Name != "Dictionary")
                {
                    continue;
                }

                //string language = xmlNodeDictionary.Attributes.GetNamedItem("Language").Value;

                //获取 key value 对
                XmlNodeList xmlNodeStringList = xmlNodeDictionary.ChildNodes;
                for (int j = 0; j < xmlNodeStringList.Count; j++)
                {
                    XmlNode xmlNodeString = xmlNodeStringList.Item(j);
                    if (xmlNodeString.Name != "String")
                    {
                        continue;
                    }

                    string key = xmlNodeString.Attributes.GetNamedItem("Key").Value;
                    string value = xmlNodeString.Attributes.GetNamedItem("Value").Value;
                    if (!dic.TryAdd(key, value))
                    {
                        // Log.Warning("Can not add raw string with key '{0}' which may be invalid or duplicate.", key);
                        return false;
                    }
                }
            }
            return true;
        }

        public static string DecodeString(string aSource)
        {
            int len = aSource.Length;
            StringBuilder sb = new StringBuilder();
            int pos1 = 0, pos2 = 0;

            while (true)
            {
                pos2 = aSource.IndexOf('&', pos1);
                if (pos2 == -1)
                {
                    sb.Append(aSource.Substring(pos1));
                    break;
                }
                sb.Append(aSource.Substring(pos1, pos2 - pos1));

                pos1 = pos2 + 1;
                pos2 = pos1;
                int end = Math.Min(len, pos2 + 10);
                for (; pos2 < end; pos2++)
                {
                    if (aSource[pos2] == ';')
                        break;
                }
                if (pos2 < end && pos2 > pos1)
                {
                    string entity = aSource.Substring(pos1, pos2 - pos1);
                    int u = 0;
                    if (entity[0] == '#')
                    {
                        if (entity.Length > 1)
                        {
                            if (entity[1] == 'x')
                                u = Convert.ToInt16(entity.Substring(2), 16);
                            else
                                u = Convert.ToInt16(entity.Substring(1));
                            sb.Append((char)u);
                            pos1 = pos2 + 1;
                        }
                        else
                            sb.Append('&');
                    }
                    else
                    {
                        switch (entity)
                        {
                            case "amp":
                                u = 38;
                                break;

                            case "apos":
                                u = 39;
                                break;

                            case "gt":
                                u = 62;
                                break;

                            case "lt":
                                u = 60;
                                break;

                            case "nbsp":
                                u = 32;
                                break;

                            case "quot":
                                u = 34;
                                break;
                        }
                        if (u > 0)
                        {
                            sb.Append((char)u);
                            pos1 = pos2 + 1;
                        }
                        else
                            sb.Append('&');
                    }
                }
                else
                {
                    sb.Append('&');
                }
            }

            return sb.ToString();
        }

        private static string[] ESCAPES = new string[] {
            "&", "&amp;",
            "<", "&lt;",
            ">", "&gt;",

            "'", "&apos;",
            "\"", "&quot;",
            "\t", "&#x9;",
            "\n", "&#xA;",
            "\r", "&#xD;"
        };
        public static void EncodeString(StringBuilder sb, int start, bool isAttribute = false)
        {
            int count;
            int len = isAttribute ? ESCAPES.Length : 6;
            for (int i = 0; i < len; i += 2)
            {
                count = sb.Length - start;
                sb.Replace(ESCAPES[i], ESCAPES[i + 1], start, count);
            }
        }

        public static string EncodeString(string str, bool isAttribute = false)
        {
            if (string.IsNullOrEmpty(str))
                return "";
            else
            {
                StringBuilder sb = new StringBuilder(str);
                EncodeString(sb, 0, isAttribute);
                return sb.ToString();
            }
        }
    }
}
