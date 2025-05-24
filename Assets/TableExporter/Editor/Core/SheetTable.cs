using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Reflection;
using NPOI.SS.UserModel;

namespace Exportor
{
    internal class SheetTable
    {
        private string fileName;
        private List<Property> properties;
        private ISheet sheet;
        private string dataSavePath;
        private string codeSavePath;
        private bool appendData;

        public SheetTable(string fileName, ISheet sheet)
        {
            this.fileName = fileName;
            properties = new List<Property>();
            dataSavePath = Template.Inst.GetDataFilePath(sheet.SheetName);
            codeSavePath = Template.Inst.GetCodeFilePath(sheet.SheetName);
            appendData = false;
            AddPropertiesFromISheet(sheet);
        }

        public void Join(string fileName, ISheet sheet)
        {
            this.fileName = fileName;
            JoinPropertiesFromISheet(sheet);
        }

        public void SaveData(LangOutput langoutput)
        {
            if (sheet == null)
            {
                return;
            }

            StringBuilder sb = new StringBuilder();
            IRow row;
            string firstCell, firstValue;
            int lastRowNum = sheet.LastRowNum;
            for (int r = Config.Inst.PropertyStartRow; r <= lastRowNum; r++)
            {
                row = sheet.GetRow(r);
                firstCell = XssfUtils.GetCellString(row, 0);
                firstValue = XssfUtils.GetCellString(row, properties[0].Column);
                if (Config.Inst.IsIgnoreColumnWhichFirstRowIsHashTag && firstCell == "#") { }
                else if (Config.Inst.IsIgnoreRowWhichFirstPropertyIsEmpty && firstValue == "") { }
                else
                {
                    ParsePropertiesValueFormRow(row, sb, langoutput);
                    if (r != lastRowNum)
                    {
                        sb.Append("\n");
                    }
                }
            }

            if (appendData)
            {
                sb.Insert(0, "\n");
                File.AppendAllText(dataSavePath, sb.ToString());
            }
            else
            {
                File.WriteAllText(dataSavePath, sb.ToString());
            }
        }

        private void ParsePropertiesValueFormRow(IRow row, StringBuilder sb, LangOutput langoutput)
        {
            string key;
            string curCell;
            string firstProperyValue = "";
            for (int i = 0; i < properties.Count; i++)
            {
                // 格式替换
                curCell = XssfUtils.GetCellString(row, properties[i].Column);
                if (curCell == "")
                {
                    curCell = properties[i].EmptyReplace();
                }
                // 检查
                if (!properties[i].Check(curCell, out string msg))
                {
                    Log.PrintCellError(fileName, sheet.SheetName, row.RowNum, properties[i].Column, msg);
                    curCell = "";
                }
                // 写入
                if (i == 0)
                {
                    firstProperyValue = curCell;
                }
                if (curCell == "")
                {
                    sb.Append("");
                }
                else if (properties[i].IsOutputKey)
                {
                    key = langoutput.AddContent(fileName, sheet.SheetName, properties[i], curCell, firstProperyValue);
                    sb.Append(key);
                }
                else if (Config.Inst.IsReplaceTableAndEnterChar)
                {
                    sb.Append(curCell.Replace("\n", "\\n").Replace("\t", "\\t"));
                }
                else
                {
                    sb.Append(curCell);
                }
                if (i != properties.Count - 1)
                {
                    sb.Append("\t");
                }
            }
        }


        public void SaveCode()
        {
            if (sheet == null)
            {
                return;
            }
            File.WriteAllText(codeSavePath, Template.Inst.GetCodeText(fileName, sheet.SheetName, properties).ToString());
        }


        private void JoinPropertiesFromISheet(ISheet sheet)
        {
            this.sheet = sheet;
            string sheetName = sheet.SheetName;

            Dictionary<string, Property> dic = new Dictionary<string, Property>();
            for (int i = 0; i < properties.Count; i++)
            {
                dic.Add(properties[i].Name, properties[i]);
            }
            List<string> firstList = XssfUtils.GetRowData(sheet, 0);
            List<string> settingList = XssfUtils.GetRowData(sheet, Config.Inst.PropertySettingRow);
            List<string> nameList = XssfUtils.GetRowData(sheet, Config.Inst.PropertyNameRow);
            List<string> typeList = XssfUtils.GetRowData(sheet, Config.Inst.PropertyTypeRow);
            List<string> noteList = XssfUtils.GetRowData(sheet, Config.Inst.PropertyNoteRow);
            if (nameList != null)
            {
                for (int i = 0; i < nameList.Count; i++)
                {
                    string first = GetCellString(firstList, i);
                    string setting = GetCellString(settingList, i);
                    string name = GetCellString(nameList, i);
                    string type = GetCellString(typeList, i);
                    string note = GetCellString(noteList, i);

                    if (name == "") { }
                    else if (Config.Inst.IsIgnoreColumnWhichFirstRowIsHashTag && first == "#") { }
                    else
                    {
                        if (!dic.ContainsKey(name) ||
                            !dic[name].ChangeSheet(name, type, note, setting, i))
                        {
                            break;
                        }
                        dic.Remove(name);
                    }
                }
            }
            if (dic.Count != 0)
            {
                Log.PrintSheetError(fileName, sheetName, "已存在同名sheet, 并且配置不一致");
                this.sheet = null;
            }
        }

        private void AddPropertiesFromISheet(ISheet sheet)
        {
            this.sheet = sheet;
            string sheetName = sheet.SheetName;
            List<string> firstList = XssfUtils.GetRowData(sheet, 0);
            List<string> settingList = XssfUtils.GetRowData(sheet, Config.Inst.PropertySettingRow);
            List<string> nameList = XssfUtils.GetRowData(sheet, Config.Inst.PropertyNameRow);
            List<string> typeList = XssfUtils.GetRowData(sheet, Config.Inst.PropertyTypeRow);
            List<string> noteList = XssfUtils.GetRowData(sheet, Config.Inst.PropertyNoteRow);
            if (nameList != null)
            {
                for (int i = 0; i < nameList.Count; i++)
                {
                    string first = GetCellString(firstList, i);
                    string setting = GetCellString(settingList, i);
                    string name = GetCellString(nameList, i);
                    string type = GetCellString(typeList, i);
                    string note = GetCellString(noteList, i);
                    if (name == "") { }
                    else if (Config.Inst.IsIgnoreColumnWhichFirstRowIsHashTag && first == "#") { }
                    else if (!AddProperty(name, type, note, setting, i))
                    {
                        this.sheet = null;
                        break;
                    }
                }
            }
            if (properties.Count == 0)
            {
                this.sheet = null;
                Log.PrintSheetError(fileName, sheetName, "表格中并没有属性可导出");
            }
        }

        private bool AddProperty(string name, string type, string note, string setting, int column)
        {
            // 检查名字
            int propertyIndex = GetPropertyIndex(name);
            if (propertyIndex != -1)
            {
                Log.PrintCellError(fileName, sheet.SheetName, Config.Inst.PropertyNameRow, column, "属性名字重复");
                return false;
            }

            // 创建对象
            bool isArray = type.EndsWith(Config.Inst.PropertyArrEndWith);
            string typeName = GetPropertyTypeName(type, isArray);

            // 创建对象
            Property property = GetEnumProperty(typeName);
            if (property == null)
            {
                property = GetNormalProperty(typeName);
            }
            if (property == null)
            {
                Log.PrintCellError(fileName, sheet.SheetName, Config.Inst.PropertyTypeRow, column, "属性类型错误");
                return false;
            }

            // 创建初始化，并加入列表
            PropertySetting[] propertySettings;
            if (setting == "")
            {
                propertySettings = new PropertySetting[0];
            }
            else
            {
                PropertySetting propertySetting;
                string[] settingArr = setting.Split(Config.Inst.PropertyArrSplitChar);
                propertySettings = new PropertySetting[settingArr.Length];
                for (int i = 0; i < settingArr.Length; i++)
                {
                    if (!Enum.TryParse(setting, out propertySetting))
                    {
                        Log.PrintCellError(fileName, sheet.SheetName, Config.Inst.PropertySettingRow, column, "属性配置错误");
                        propertySettings = new PropertySetting[0];
                        break;
                    }
                    else
                    {
                        propertySettings[i] = propertySetting;
                    }
                }
            }
            property.Init(name, type, note, setting, column, propertySettings, isArray);
            properties.Add(property);
            return true;
        }

        private Property GetEnumProperty(string typeName)
        {
            EnumPropertyT property = null;
            Type type = Config.Inst.Asmb.GetType(typeName);
            if (type != null)
            {
                property = new EnumPropertyT();
                string[] names = Enum.GetNames(type);
                if (names != null && names.Length != 0)
                {
                    property.SetEnum(type, typeName);
                }
            }
            return property;
        }

        private Property GetNormalProperty(string typeName)
        {
            Type[] constructorParamTypes = new Type[0];
            object[] constructorParam = new Type[0];
            ConstructorInfo info = Type.GetType("Exportor." + typeName + "Property")?.GetConstructor(constructorParamTypes);
            Property property = info?.Invoke(constructorParam) as Property;
            return property;
        }

        private string GetPropertyTypeName(string type, bool isArray)
        {
            string typeName;
            if (isArray)
            {
                typeName = type.Remove(type.Length - Config.Inst.PropertyArrEndWith.Length, Config.Inst.PropertyArrEndWith.Length);
            }
            else
            {
                typeName = type;
            }
            return typeName;
        }

        private int GetPropertyIndex(string name)
        {
            for (int i = 0; i < properties.Count; i++)
            {
                if (properties[i].Name == name)
                {
                    return i;
                }
            }
            return -1;
        }

        private string GetCellString(List<string> rowData, int column)
        {
            return rowData == null || column >= rowData.Count ? "" : rowData[column];
        }

        private void ClearText()
        {
            File.WriteAllText(dataSavePath, "");
            File.WriteAllText(codeSavePath, "");
            // try
            // {
            // }
            // catch
            // {
            //     Log.PrintError("文件写入失败，" + dataSavePath);
            //     Log.PrintError("文件写入失败，" + CodeSavePath);
            // }
        }

        /// <summary>
        /// 首字母大写
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        private string FirstCharToUpper(string input)
        {
            if (String.IsNullOrEmpty(input))
            {
                return "";
            }
            else
            {
                return input[0].ToString().ToUpper() + input.Substring(1);
            }
        }

    }
}