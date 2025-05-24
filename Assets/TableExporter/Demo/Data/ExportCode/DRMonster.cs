using System.Collections.Generic;
using UnityEngine;

namespace GDT
{
    /// <summary>
    /// Monster data,Monster2.xlsx
    /// </summary>
    public class DRMonster:IData
    {
        
        /// <summary>
        /// id  different
        /// </summary>
        public int Id { get; protected set; }
        /// <summary>
        /// 名字  
        /// </summary>
        public string Name { get; protected set; }
        /// <summary>
        /// 是否友好  
        /// </summary>
        public bool Friendly { get; protected set; }
        /// <summary>
        /// 攻击力  
        /// </summary>
        public float Att { get; protected set; }
        /// <summary>
        /// 速度  
        /// </summary>
        public double Speed { get; protected set; }
        /// <summary>
        /// 出场动作  
        /// </summary>
        public MonsterAction Action { get; protected set; }
        /// <summary>
        /// 动作参数  
        /// </summary>
        public int ActionParam { get; protected set; }

        
        public void ParseDataRow(string input)
        {
            string[] text = input.Split('	');
            int index = 0;
        
            Id = int.Parse(text[index++]);
            Name = text[index++];
            Friendly = bool.Parse(text[index++]);
            Att = float.Parse(text[index++]);
            Speed = double.Parse(text[index++]);
            Action = System.Enum.Parse<MonsterAction>(text[index++]);
            ActionParam = int.Parse(text[index++]);

        }
        
        private void AvoidJIT()
        {
            new Dictionary<int, DRMonster>();
        }
    }
}