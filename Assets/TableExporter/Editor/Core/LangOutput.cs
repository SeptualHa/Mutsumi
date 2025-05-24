using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;

namespace Exportor
{
    internal class LangOutput
    {
        private HashSet<string> sheetHashset = new HashSet<string>();
        private StringBuilder outputContent = new StringBuilder();

        public string AddContent(string fileName, string sheetName, Property property, string content, string Id)
        {
            if (!sheetHashset.Contains(fileName + sheetName))
            {
                outputContent.Append("\n");
                Template.Inst.AppendLangOutputNote(outputContent, fileName, sheetName, property.Name);
                sheetHashset.Add(fileName + sheetName);
            }
            string key = Template.Inst.GetLangOutputKey(sheetName, property.Name, Id);
            outputContent.Append("\n");
            Template.Inst.AppendLangOutputItem(outputContent, key, content);
            return key;
        }

        public void Save()
        {
            if (outputContent.Length != 0)
            {
                outputContent.Insert(0, Template.Inst.GetLangOutputStartWith());
                outputContent.Append("\n");
                outputContent.Append(Template.Inst.GetLangOutputEndWith());
                // UnityEngine.Debug.Log("Config.Inst.SaveOutputKeyFile:" + Config.Inst.SaveOutputKeyFile);
                File.WriteAllText(Config.Inst.SaveOutputKeyFile, outputContent.ToString());
            }
        }
    }
}