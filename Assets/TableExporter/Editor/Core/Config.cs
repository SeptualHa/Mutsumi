
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Exportor
{
    internal class Config : ScriptableObject
    {

        /// <summary>
        /// 表格文件加载路径
        /// </summary>
        public string LoadPath;
        /// <summary>
        /// 导出数据保存路径
        /// </summary>
        public string SaveDataPath;
        /// <summary>
        /// 导出代码保存路径
        /// </summary>
        public string SaveCodePath;
        /// <summary>
        /// 导出key保存文件
        /// </summary>
        public string SaveOutputKeyFile;
        /// <summary>
        /// 成功后是否等待
        /// </summary>
        public bool IsLogDetail;

        /// <summary>
        /// 是否替换换行符以及回车符
        /// </summary>
        public bool IsReplaceTableAndEnterChar;
        /// <summary>
        /// 忽略以此为开始的文件
        /// </summary>
        public string IgnoreFileWhenStartWith;
        /// <summary>
        /// 忽略以此为开始的sheet表格
        /// </summary>
        public string IgnoreSheetWhenStartWith;
        /// <summary>
        /// 是否忽略以"#"为开头的列
        /// </summary>
        public bool IsIgnoreColumnWhichFirstRowIsHashTag;
        /// <summary>
        /// 是否忽略以"#"为开头的行
        /// </summary>
        public bool IsIgnoreRowWhichFirstColumnIsHashTag;
        /// <summary>
        /// 是否忽略以""为开头的行
        /// </summary>
        public bool IsIgnoreRowWhichFirstPropertyIsEmpty;

        /// <summary>
        /// 设置导出行
        /// </summary>
        public int PropertySettingRow;
        /// <summary>
        /// 名字导出行
        /// </summary>
        public int PropertyNameRow;
        /// <summary>
        /// 类型导出行
        /// </summary>
        public int PropertyTypeRow;
        /// <summary>
        /// 节点导出行
        /// </summary>
        public int PropertyNoteRow;
        /// <summary>
        /// 数据开始行
        /// </summary>
        public int PropertyStartRow;
        /// <summary>
        /// 数据标记
        /// </summary>
        public string PropertyArrEndWith;
        /// <summary>
        /// 数组属性分隔字符串
        /// </summary>
        public char PropertyArrSplitChar;

        /// <summary>
        /// 游戏运行程序集
        /// </summary>
        private Assembly asmb;
        /// <summary>
        /// 游戏运行程序集
        /// </summary>
        public Assembly Asmb => asmb;


        private static Config inst;

        public static Config Inst => inst;

        public static void LoadValue(string path)
        {
            inst = (Config)AssetDatabase.LoadAssetAtPath(path, typeof(Config));

            // 获取程序集
            string aPath = Directory.GetParent(Application.dataPath).ToString();
            aPath += @"\Library\ScriptAssemblies\Assembly-CSharp.dll";
            inst.asmb = Assembly.LoadFrom(aPath);
        }

        public static void CreateValue(string path)
        {
            Config config = ScriptableObject.CreateInstance<Config>();

            config.LoadPath = @"Assets\TableExporter\Demo\Data\ExcelData";
            config.SaveDataPath = @"Assets\TableExporter\Demo\Data\ExportData";
            config.SaveCodePath = @"Assets\TableExporter\Demo\Data\ExportCode";
            config.SaveOutputKeyFile = @"Assets\TableExporter\Demo\Data\ExportLang\Default.xml";
            config.IsLogDetail = true;
            config.IsReplaceTableAndEnterChar = true;
            config.IgnoreFileWhenStartWith = "~$";
            config.IgnoreSheetWhenStartWith = "_";
            config.IsIgnoreColumnWhichFirstRowIsHashTag = true;
            config.IsIgnoreRowWhichFirstColumnIsHashTag = true;
            config.IsIgnoreRowWhichFirstPropertyIsEmpty = true;
            config.PropertySettingRow = 0;
            config.PropertyNameRow = 1;
            config.PropertyTypeRow = 2;
            config.PropertyNoteRow = 3;
            config.PropertyStartRow = 4;
            config.PropertyArrEndWith = "[]";
            config.PropertyArrSplitChar = '|';

            AssetDatabase.CreateAsset(config, path);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        // public static void LoadValue()
        // {
        //     string prefsString = EditorPrefs.GetString("Exporter.Config", "");
        //     byte[] array = Encoding.ASCII.GetBytes(prefsString);
        //     MemoryStream stream = new MemoryStream(array);
        //     BinaryFormatter bf = new BinaryFormatter();
        //     inst = bf.Deserialize(stream) as Config;
        //     if (inst == null)
        //     {
        //         inst = GetDefaultValue();
        //     }


        //     // 检查配置
        //     if (inst.LoadPath != "" && !Directory.Exists(inst.LoadPath))
        //     {
        //         Log.PrintError("加载表格路径配置错误,未找到对应路径,LoadPath=[" + inst.LoadPath + "]");
        //     }
        // }

        // public static void DeleteValue()
        // {
        //     EditorPrefs.DeleteKey("Exporter.Template");
        // }

        // private static Config GetDefaultValue()
        // {
        //     Config config = new Config();
        //     return config;
        // }
    }
}
