
using Microsoft.SqlServer.Server;
using NPOI.SS.Formula.Functions;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Exportor
{
    internal enum PropertySetting
    {
        different = 1,
        outputKey,
    }

    internal abstract class Property
    {
        private HashSet<string> differentContents;
        public PropertySetting[] PropertySettings { get; private set; }
        public bool IsArray { get; private set; }

        public string Setting { get; private set; }
        public string Name { get; private set; }
        public string Type { get; private set; }
        public string Note { get; private set; }
        public int Column { get; private set; }


        public bool IsDifferent => HasSetting(PropertySetting.different);
        public bool IsOutputKey => HasSetting(PropertySetting.outputKey);


        public void Init(string name, string type, string note, string setting, int column, PropertySetting[] propertySetting, bool isArray)
        {
            Setting = setting;
            Name = name;
            Type = type;
            Note = note;
            Column = column;

            IsArray = isArray;
            PropertySettings = propertySetting;
            if (IsDifferent)
            {
                differentContents = new HashSet<string>();
            }
        }

        public bool ChangeSheet(string name, string type, string note, string setting, int column)
        {
            if (Name == name || Type == type || Note == note || Setting == setting)
            {
                Column = column;
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool Check(string content, out string msg)
        {
            bool flag = true;
            msg = "";

            // 检查是否重复
            if (IsDifferent)
            {
                if (differentContents.Contains(content))
                {
                    msg = "当前属性设置标记为isDifferent, 属性不可重复。该位置属性已重复。";
                    flag = false;
                }
                else
                {
                    differentContents.Add(content);
                }
            }

            // 检查格式
            if (flag)
            {
                if (IsArray)
                {
                    // 数组可以为空，不检查
                    if (content != "")
                    {
                        string[] contentArr = content.Split(Config.Inst.PropertyArrSplitChar);
                        for (int i = 0; i < contentArr.Length; i++)
                        {
                            if (!OnFormatCheck(contentArr[i]))
                            {
                                flag = false;
                            }
                        }
                    }
                }
                else
                {
                    flag = OnFormatCheck(content);
                }
                if (!flag)
                {
                    msg = "此数据并不是该类型，转换失败。";
                }
            }

            return flag;
        }

        public string EmptyReplace()
        {
            if (IsArray)
            {
                return "";
            }
            else
            {
                return OnEmptyReplace();
            }
        }

        public bool HasSetting(PropertySetting setting)
        {
            return System.Array.IndexOf(PropertySettings, setting) >= 0;
        }

        /// <summary>
        /// 格式检查，检查格式是否符合要求
        /// </summary>
        /// <param name="content">属性内容</param>
        /// <returns>格式是否符合要求</returns>
        protected abstract bool OnFormatCheck(string content);

        /// <summary>
        /// 格式检查，检查格式是否符合要求
        /// </summary>
        /// <returns></returns>

        /// <summary>
        /// 当为表格为空时，替换为的字符串
        /// </summary>
        /// <returns>替换字符串</returns>
        public abstract string OnEmptyReplace();

        /// <summary>
        /// 从字符串中转化得到该属性的函数
        /// </summary>
        /// <returns>Parse函数字符串</returns>
        public abstract string GetParseFunc();

        /// <summary>
        /// 从字符串中转化得到该属性数组的函数
        /// </summary>
        /// <returns>数组Parse函数字符串</returns>
        public abstract string GetArrParseFunc();
    }
}
