using System.Collections.Generic;
using UnityEngine;

namespace GDT
{
    /// <summary>
    /// WeaponLevel data,Weapon.xlsx
    /// </summary>
    public class DRWeaponLevel:IData
    {
        
        /// <summary>
        ///   different
        /// </summary>
        public int Id { get; protected set; }
        /// <summary>
        /// 武器id  
        /// </summary>
        public int WeaponId { get; protected set; }
        /// <summary>
        /// 等级  
        /// </summary>
        public int Level { get; protected set; }
        /// <summary>
        /// 攻击力  
        /// </summary>
        public float Damage { get; protected set; }

        
        public void ParseDataRow(string input)
        {
            string[] text = input.Split('	');
            int index = 0;
        
            Id = int.Parse(text[index++]);
            WeaponId = int.Parse(text[index++]);
            Level = int.Parse(text[index++]);
            Damage = float.Parse(text[index++]);

        }
        
        private void AvoidJIT()
        {
            new Dictionary<int, DRWeaponLevel>();
        }
    }
}