
using System.Collections.Generic;
using UnityEngine;

namespace Exportor
{
    internal struct Msg
    {
        public bool error;
        public string content;

        public Msg(bool error, string content)
        {
            this.error = error;
            this.content = content;
        }
    }

    internal static class Log
    {
        private static bool errorFlag;
        private static List<Msg> msgList;

        public static bool ErrorFlag => errorFlag;

        public static string[] GetMsg(bool error)
        {
            List<string> result = new List<string>();
            for (int i = 0; i < msgList.Count; i++)
            {
                if (error == msgList[i].error)
                {
                    result.Add(msgList[i].content);
                }
            }
            return result.ToArray();
        }

        public static void Reset()
        {
            errorFlag = false;
            msgList = new List<Msg>();
        }

        public static void PrintLog(string log)
        {
            // Console.ForegroundColor = ConsoleColor.White;
            // Console.WriteLine("[log]" + log);

            // Debug.Log("[Exportor]" + log);

            msgList.Add(new Msg(false, log));
        }

        public static void PrintLog(string format, params object[] args)
        {
            PrintLog(string.Format(format, args));
        }

        public static void PrintError(string log)
        {
            errorFlag = true;

            // Console.ForegroundColor = ConsoleColor.Red;
            // Console.WriteLine("[error]" + log);

            // Debug.LogError("[Exportor]" + log);

            msgList.Add(new Msg(true, log));
        }

        public static void PrintError(string format, params object[] args)
        {
            PrintError(string.Format(format, args));
        }

        public static void PrintSheetError(string file, string sheet, string errorMsg)
        {
            PrintError("{0}表格({1})--{2}.", file, sheet, errorMsg);
        }

        public static void PrintCellError(string file, string sheet, int row, int column, string errorMsg)
        {
            row++;
            column++;
            PrintError("{0}表格({1})--{2}行第{3}列({4},{5})--{6}", file, sheet, row, column, row, ConvertToLetter(column), errorMsg);
        }

        //https://docs.microsoft.com/zh-cn/office/troubleshoot/excel/convert-excel-column-numbers
        private static string ConvertToLetter(int i)
        {
            int a, b;
            string letter = "";
            while (i > 0)
            {
                a = (int)((i - 1) / 26);
                b = (i - 1) % 26;
                letter = ((char)(b + 65)).ToString() + letter;
                i = a;
            }
            return letter;
        }
    }
}
