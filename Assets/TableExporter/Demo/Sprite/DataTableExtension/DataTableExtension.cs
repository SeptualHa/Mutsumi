using System;
using UnityEngine;

namespace GDT
{
    public static class DataTableExtension
    {
        private const char ArraySplitChar = '|';

        public static string[] ParseStringArr(string text)
        {
            string[] texts = text.Split(ArraySplitChar);
            if (texts.Length == 1 && texts[0] == "")
            {
                return new string[0];
            }
            else
            {
                return texts;
            }
        }

        public static TEnum[] ParseEnumArr<TEnum>(string text) where TEnum : struct
        {
            string[] texts = ParseStringArr(text);
            int length = texts.Length;
            TEnum[] arr = new TEnum[length];
            for (int i = 0; i < length; i++)
            {
                arr[i] = Enum.Parse<TEnum>(texts[i]);
            }
            return arr;
        }

        public static int[] ParseIntArr(string text)
        {
            string[] texts = ParseStringArr(text);
            int length = texts.Length;
            int[] arr = new int[length];
            for (int i = 0; i < length; i++)
            {
                arr[i] = int.Parse(texts[i]);
            }
            return arr;
        }

        public static float[] ParseFloatArr(string text)
        {
            string[] texts = ParseStringArr(text);
            int length = texts.Length;
            float[] arr = new float[length];
            for (int i = 0; i < length; i++)
            {
                arr[i] = float.Parse(texts[i]);
            }
            return arr;
        }

        public static double[] ParseDoubleArr(string text)
        {
            string[] texts = ParseStringArr(text);
            int length = texts.Length;
            double[] arr = new double[length];
            for (int i = 0; i < length; i++)
            {
                arr[i] = double.Parse(texts[i]);
            }
            return arr;
        }

        public static bool[] ParseBoolArr(string text)
        {
            string[] texts = ParseStringArr(text);
            int length = texts.Length;
            bool[] arr = new bool[length];
            for (int i = 0; i < length; i++)
            {
                arr[i] = bool.Parse(texts[i]);
            }
            return arr;
        }

        public static Vector2 ParseVector2(string text)
        {
            string[] temp = text.Split(",");
            float x, y;
            if (temp.Length == 2 &&
                float.TryParse(temp[0], out x) &&
                float.TryParse(temp[1], out y))
            {
                return new Vector2(x, y);
            }
            else
            {
                return Vector2.zero;
            }
        }

        public static Vector2[] ParseVector2Arr(string text)
        {
            string[] texts = ParseStringArr(text);
            int length = texts.Length;
            Vector2[] arr = new Vector2[length];
            for (int i = 0; i < length; i++)
            {
                arr[i] = ParseVector2(texts[i]);
            }
            return arr;
        }

        public static string GetStringFromKey(string key)
        {
            if (key == "")
            {
                return "";
            }
            else
            {
                // 多语言加载内容
                // return GameEntry.Localization.GetRawString(key);
                return DataTableManager.Inst.GetLocalizationString(key);
            }
        }
    }
}
