using System;
using System.Collections.Generic;
using System.IO;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;

namespace Exportor
{
    internal class XssfUtils
    {
        public static IWorkbook OpenWorkBook(string file)
        {
            //string path, FileMode mode, FileAccess access, FileShare share
            IWorkbook wb = null;
            FileStream fs = File.Open(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            wb = WorkbookFactory.Create(fs);
            fs.Close();
            // try
            // {
            //     // FileStream fs = File.Open(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            //     // wb = new XSSFWorkbook(fs);
            //     // fs.Close();
            //     FileStream fs = File.Open(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            //     wb = WorkbookFactory.Create(fs);
            //     fs.Close();
            // }
            // catch (Exception e)
            // {
            //     Log.PrintError(e.Message);
            // }
            return wb;
        }

        public static Dictionary<string, List<List<string>>> GetXssfData(string file, Func<string, bool> sheetRequire = null)
        {
            var xssf = OpenWorkBook(file);
            var dic = GetXssfData(xssf, sheetRequire);
            xssf.Close();
            return dic;
        }

        public static Dictionary<string, List<List<string>>> GetXssfData(IWorkbook wb, Func<string, bool> sheetRequire = null)
        {
            Dictionary<string, List<List<string>>> result = null;
            if (wb != null)
            {
                result = new Dictionary<string, List<List<string>>>();
                for (int i = 0; i < wb.NumberOfSheets; i++)
                {
                    if (sheetRequire == null || sheetRequire(wb.GetSheetName(i)))
                    {
                        ISheet sheet = wb.GetSheetAt(i);
                        result.Add(sheet.SheetName, GetSheetData(sheet));
                    }
                }
            }
            return result;
        }

        public static List<List<string>> GetSheetData(ISheet sheet)
        {
            List<List<string>> sheetList = null;
            if (sheet != null)
            {
                sheetList = new List<List<string>>();

                int startRow = 0;//sheet.FirstRowNum
                int endRow = sheet.LastRowNum;
                List<string> rowList;
                IRow row;
                IRow FirstRow = sheet.GetRow(0);

                for (int i = startRow; i <= endRow; i++)
                {
                    row = sheet.GetRow(i);
                    rowList = GetRowData(row);
                    if (rowList == null)
                    {
                        sheetList.Add(new List<string>());
                    }
                    else
                    {
                        sheetList.Add(rowList);
                    }
                }
            }
            return sheetList;
        }

        public static List<string> GetRowData(ISheet sheet, int rowIndex)
        {
            return GetRowData(sheet?.GetRow(rowIndex));
        }

        public static List<string> GetRowData(IRow row)
        {
            List<string> result = null;
            if (row != null)
            {
                result = new List<string>();
                int startColumn = 0;
                int endColumn = row.LastCellNum;
                for (int i = startColumn; i <= endColumn; i++)
                {
                    result.Add(GetCellString(row.GetCell(i)));
                }
            }
            return result;
        }

        public static string GetCellString(IRow row, int column)
        {
            return GetCellString(row?.GetCell(column));
        }

        public static string GetCellString(ICell cell)
        {
            if (cell != null)
            {
                switch (cell.CellType)
                {
                    case CellType.Unknown:
                        return "";
                    case CellType.Numeric:
                        return cell.NumericCellValue.ToString();
                    case CellType.String:
                        return cell.StringCellValue;
                    case CellType.Formula:
                        return cell.CellFormula;
                    case CellType.Blank:
                        return "";
                    case CellType.Boolean:
                        return cell.BooleanCellValue.ToString();
                    case CellType.Error:
                        return "";
                    default:
                        return "";
                }
            }
            else
            {
                return "";
            }
        }
    }
}
