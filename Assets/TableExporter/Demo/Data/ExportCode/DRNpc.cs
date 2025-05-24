using System.Collections.Generic;
using UnityEngine;

namespace GDT
{
    /// <summary>
    /// Npc data,Npc.xlsx
    /// </summary>
    public class DRNpc:IData
    {
        
        /// <summary>
        /// 序号  different
        /// </summary>
        public int Id { get; protected set; }
        /// <summary>
        /// 名字  outputKey
        /// </summary>
        public string Name { get; protected set; }

        
        public void ParseDataRow(string input)
        {
            string[] text = input.Split('	');
            int index = 0;
        
            Id = int.Parse(text[index++]);
            Name = DataTableExtension.GetStringFromKey(text[index++]);

        }
        
        private void AvoidJIT()
        {
            new Dictionary<int, DRNpc>();
        }
    }
}