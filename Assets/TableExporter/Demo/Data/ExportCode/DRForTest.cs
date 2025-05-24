using System.Collections.Generic;
using UnityEngine;

namespace GDT
{
    /// <summary>
    /// ForTest data,ForTest.xlsx
    /// </summary>
    public class DRForTest:IData
    {
        
        /// <summary>
        /// 编号  different
        /// </summary>
        public int Id { get; protected set; }
        /// <summary>
        /// outputKey多语言测试  outputKey
        /// </summary>
        public string Property_outputKey { get; protected set; }
        /// <summary>
        /// different测试  different
        /// </summary>
        public string Property_different { get; protected set; }
        /// <summary>
        /// int测试  
        /// </summary>
        public int Property1 { get; protected set; }
        /// <summary>
        /// string测试  
        /// </summary>
        public string Property2 { get; protected set; }
        /// <summary>
        /// bool测试  
        /// </summary>
        public bool Property3 { get; protected set; }
        /// <summary>
        /// float测试  
        /// </summary>
        public float Property4 { get; protected set; }
        /// <summary>
        /// double测试  
        /// </summary>
        public double Property5 { get; protected set; }
        /// <summary>
        /// Vector2测试  
        /// </summary>
        public Vector2 Property6 { get; protected set; }
        /// <summary>
        /// Enum测试  
        /// </summary>
        public MonsterAction Property7 { get; protected set; }

        
        public void ParseDataRow(string input)
        {
            string[] text = input.Split('	');
            int index = 0;
        
            Id = int.Parse(text[index++]);
            Property_outputKey = DataTableExtension.GetStringFromKey(text[index++]);
            Property_different = text[index++];
            Property1 = int.Parse(text[index++]);
            Property2 = text[index++];
            Property3 = bool.Parse(text[index++]);
            Property4 = float.Parse(text[index++]);
            Property5 = double.Parse(text[index++]);
            Property6 = DataTableExtension.ParseVector2(text[index++]);
            Property7 = System.Enum.Parse<MonsterAction>(text[index++]);

        }
        
        private void AvoidJIT()
        {
            new Dictionary<int, DRForTest>();
        }
    }
}