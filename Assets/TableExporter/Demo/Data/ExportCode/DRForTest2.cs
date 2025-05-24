using System.Collections.Generic;
using UnityEngine;

namespace GDT
{
    /// <summary>
    /// ForTest2 data,ForTest.xlsx
    /// </summary>
    public class DRForTest2:IData
    {
        
        /// <summary>
        /// 编号  different
        /// </summary>
        public int Id { get; protected set; }
        /// <summary>
        /// int[]测试  
        /// </summary>
        public int[] Property1 { get; protected set; }
        /// <summary>
        /// string[]测试  
        /// </summary>
        public string[] Property2 { get; protected set; }
        /// <summary>
        /// bool[]测试  
        /// </summary>
        public bool[] Property3 { get; protected set; }
        /// <summary>
        /// float[]测试  
        /// </summary>
        public float[] Property4 { get; protected set; }
        /// <summary>
        /// double[]测试  
        /// </summary>
        public double[] Property5 { get; protected set; }
        /// <summary>
        /// Vector2[]测试  
        /// </summary>
        public Vector2[] Property6 { get; protected set; }
        /// <summary>
        /// Enum[]测试  
        /// </summary>
        public MonsterAction[] Property7 { get; protected set; }

        
        public void ParseDataRow(string input)
        {
            string[] text = input.Split('	');
            int index = 0;
        
            Id = int.Parse(text[index++]);
            Property1 = DataTableExtension.ParseIntArr(text[index++]);
            Property2 = DataTableExtension.ParseStringArr(text[index++]);
            Property3 = DataTableExtension.ParseBoolArr(text[index++]);
            Property4 = DataTableExtension.ParseFloatArr(text[index++]);
            Property5 = DataTableExtension.ParseDoubleArr(text[index++]);
            Property6 = DataTableExtension.ParseVector2Arr(text[index++]);
            Property7 = DataTableExtension.ParseEnumArr<MonsterAction>(text[index++]);

        }
        
        private void AvoidJIT()
        {
            new Dictionary<int, DRForTest2>();
        }
    }
}