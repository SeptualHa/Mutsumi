
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;

using UnityEditor;

namespace Exportor
{
    internal class Exportor
    {
        private LangOutput langoutput = new LangOutput();
        private Dictionary<string, SheetTable> SheetTables = new Dictionary<string, SheetTable>();

        public void precessFiles()
        {
            // 文件处理
            Log.PrintLog("path =" + Config.Inst.LoadPath);
            string[] files = Directory.GetFiles(Config.Inst.LoadPath);
            for (int i = 0; i < files.Length; i++)
            {
                FileInfo fileInfo = new FileInfo(files[i]);

                if (fileInfo.Extension != ".xlsx" || fileInfo.Name.StartsWith(Config.Inst.IgnoreFileWhenStartWith))
                {
                    //是否是excel,只读取xlsx,|| 是否忽略
                    // Log.PrintLog("忽略,file=" + fileInfo.Name);
                }
                else
                {
                    //开始处理
                    //Log.PrintLog("file=" + fileInfo.Name);
                    Log.PrintLog("file =" + files[i]);
                    IWorkbook workBook = XssfUtils.OpenWorkBook(files[i]);
                    if (workBook == null || !processXss(fileInfo.Name, workBook))
                    {
                        Log.PrintError("处理文件失败,file=" + fileInfo.Name);
                    }
                    workBook?.Close();
                }
            }
            // 多语言导出
            langoutput.Save();
        }

        private bool processXss(string fileName, IWorkbook workBook)
        {
            bool flag = true;
            for (int i = 0; i < workBook.NumberOfSheets; i++)
            {
                ISheet sheet = workBook.GetSheetAt(i);
                string sheetName = sheet.SheetName;
                Log.PrintLog("  sheet = " + sheetName);
                SheetTable sheetTable;
                if (SheetTables.ContainsKey(sheetName))
                {
                    sheetTable = SheetTables[sheetName];
                    sheetTable.Join(fileName, sheet);
                }
                else
                {
                    sheetTable = new SheetTable(fileName, sheet);
                    SheetTables.Add(sheetName, sheetTable);
                }

                sheetTable.SaveData(langoutput);
                sheetTable.SaveCode();
            }
            return flag;
        }
    }
}
