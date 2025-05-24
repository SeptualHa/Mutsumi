using System.Text;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Exportor
{
    internal class Template : ScriptableObject
    {
        /// <summary>
        ///  代码模板
        /// </summary>
        public string[] CodeTemplate;
        /// <summary>
        ///  属性定义模板propertieseDefine
        /// </summary>
        public string[] PropertieseDefineTemplate;
        /// <summary>
        ///  属性解析模板propertieseParse
        /// </summary>
        public string PropertieseParseTemplate;
        /// <summary>
        ///  属性解析时值
        /// </summary>
        public string PropertyParseValue;
        /// <summary>
        ///  属性解析时值(FromKey)
        /// </summary>
        public string PropertyParseValueFromKey;
        /// <summary>
        ///  导出代码文件名字
        /// </summary>
        public string CodeFileName;
        /// <summary>
        ///  导出数据文件名字
        /// </summary>
        public string DataFileName;
        /// <summary>
        ///  多语言导出注释
        /// </summary>
        public string LangOutputNote;
        /// <summary>
        ///  多语言导出项
        /// </summary>
        public string LangOutputItem;
        /// <summary>
        ///  多语言导出Key
        /// </summary>
        public string LangOutputKey;
        /// <summary>
        ///  多语言导出文件开头
        /// </summary>
        public string[] LangOutputStartWith;
        /// <summary>
        ///  多语言导出文件结尾
        /// </summary>
        public string[] LangOutputEndWith;


        private string CodeTemplateStr;
        private string PropertieseDefineTemplateStr;
        private string LangOutputStartWithStr;
        private string LangOutputEndWithStr;

        private static Template inst;
        public static Template Inst => inst;

        public static void LoadValue(string path)
        {
            inst = (Template)AssetDatabase.LoadAssetAtPath(path, typeof(Template));

            inst.CodeTemplateStr = string.Join("\n", inst.CodeTemplate);
            inst.PropertieseDefineTemplateStr = string.Join("\n", inst.PropertieseDefineTemplate);
            inst.LangOutputStartWithStr = string.Join("\n", inst.LangOutputStartWith);
            inst.LangOutputEndWithStr = string.Join("\n", inst.LangOutputEndWith);
        }

        public static void CreateValue(string path)
        {
            Template template = ScriptableObject.CreateInstance<Template>();
            template.CodeTemplate = new string[]
            {
               //"using GameFramework.DataTable;" ,
               "using System.Collections.Generic;" ,
               "using UnityEngine;" ,
               "" ,
               "namespace GDT" ,
               "{" ,
               "    /// <summary>" ,
               "    /// {sheetName} data,{fileName}.xlsx" ,
               "    /// </summary>" ,
               "    public class DR{sheetName}:IData" ,
               //"    public class DR{sheetName}: IDataRow" ,
               "    {" ,
               "        " ,
               "{propertieseDefine}" ,
               "        " ,
               "        public void ParseDataRow(string input)" ,
               "        {" ,
               "            string[] text = input.Split('\t');" ,
               "            int index = 0;" ,
               "        " ,
               "{propertieseParse}" ,
               "        }" ,
               "        " ,
               "        private void AvoidJIT()" ,
               "        {" ,
               "            new Dictionary<int, DR{sheetName}>();" ,
               "        }" ,
               "    }" ,
               "}",
            };
            template.PropertieseDefineTemplate = new string[]
            {
                "        /// <summary>" ,
               "        /// {note}  {setting}" ,
               "        /// </summary>" ,
               "        public {type} {name} { get; protected set; }" ,
               "",
            };

            template.PropertieseParseTemplate =
                   "            {name} = {parse};\n";
            template.PropertyParseValue =
               "text[index++]";
            template.PropertyParseValueFromKey =
               "DataTableExtension.GetStringFromKey(text[index++])";
            template.CodeFileName =
               "DR{sheetName}.cs";
            template.DataFileName =
               "{sheetName}.txt";
            template.LangOutputNote =
               "  <!-- file = {0} sheet = {1} name = {2} -->";
            template.LangOutputItem =
               "    <String Key=\"{0}\" Value=\"{1}\" />";
            template.LangOutputKey =
               "{0}_{1}_{2}";
            template.LangOutputStartWith = new string[]
            {
               "<?xml version=\"1.0\" encoding=\"UTF-8\"?>" ,
               "<Dictionaries>" ,
               "  <Dictionary Language = \"ChineseSimplified\" >",
            };
            template.LangOutputEndWith = new string[]{
               "</Dictionary>",
               "</Dictionaries>",
            };
            AssetDatabase.CreateAsset(template, path);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        public string GetCodeFilePath(string sheetName)
        {
            return Config.Inst.SaveCodePath + "\\" + CodeFileName.Replace("{sheetName}", sheetName);
        }

        public string GetDataFilePath(string sheetName)
        {
            return Config.Inst.SaveDataPath + "\\" + DataFileName.Replace("{sheetName}", sheetName);
        }

        public StringBuilder GetCodeText(string fileName, string sheetName, List<Property> properties)
        {

            StringBuilder propertieseDefineText = new StringBuilder();
            foreach (var property in properties)
            {
                StringBuilder template = new StringBuilder(PropertieseDefineTemplateStr);
                template.Replace("{type}", property.Type);
                template.Replace("{name}", property.Name);
                template.Replace("{note}", property.Note);
                template.Replace("{setting}", property.Setting);
                propertieseDefineText.Append(template);
            }

            StringBuilder propertieseParseText = new StringBuilder();
            foreach (var property in properties)
            {
                StringBuilder template = new StringBuilder(PropertieseParseTemplate);
                template.Replace("{name}", property.Name);
                // template.Replace("{type}", property.Type);
                // template.Replace("{note}", property.Note);
                // template.Replace("{setting}", property.Setting);
                string parseFunc = property.IsArray ? property.GetArrParseFunc() : property.GetParseFunc();
                string parseValue = property.IsOutputKey ? PropertyParseValueFromKey : PropertyParseValue;
                if (parseFunc == "")
                {
                    template.Replace("{parse}", parseValue);
                }
                else
                {
                    template.Replace("{parse}", parseFunc + "(" + parseValue + ")");
                }
                propertieseParseText.Append(template);
            }

            StringBuilder codeText = new StringBuilder(CodeTemplateStr);
            codeText.Replace("{propertieseDefine}", propertieseDefineText.ToString());
            codeText.Replace("{propertieseParse}", propertieseParseText.ToString());
            codeText.Replace("{fileName}", fileName.Replace(".xlsx", ""));//去掉后缀
            codeText.Replace("{sheetName}", sheetName);
            return codeText;
        }

        public void AppendLangOutputNote(StringBuilder resultAppend, string fileName, string sheetName, string propertyName)
        {
            resultAppend.Append(string.Format(LangOutputNote, fileName, sheetName, propertyName));
        }

        public void AppendLangOutputItem(StringBuilder resultAppend, string key, string value)
        {
            resultAppend.Append(string.Format(LangOutputItem, key, XmlUtils.EncodeString(value, true)));
        }

        public string GetLangOutputKey(string sheetName, string propertyName, string Id)
        {
            return string.Format(LangOutputKey, sheetName, propertyName, Id);
        }

        public string GetLangOutputStartWith()
        {
            return LangOutputStartWithStr;
        }

        public string GetLangOutputEndWith()
        {
            return LangOutputEndWithStr;
        }
    }
}