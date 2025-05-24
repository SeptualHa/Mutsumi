using System.Collections.Generic;
using UnityEngine;

namespace GDT
{
    /// <summary>
    /// Weapon data,Weapon.xlsx
    /// </summary>
    public class DRWeapon:IData
    {
        
        /// <summary>
        ///   different
        /// </summary>
        public int Id { get; protected set; }
        /// <summary>
        /// 名字  outputKey
        /// </summary>
        public string Name { get; protected set; }
        /// <summary>
        /// 特殊攻击名称  
        /// </summary>
        public string SAtkName { get; protected set; }
        /// <summary>
        /// 普通攻击  
        /// </summary>
        public int[] NormalAnimationIndex { get; protected set; }
        /// <summary>
        /// 向上攻击  
        /// </summary>
        public int UpAnimationIndex { get; protected set; }
        /// <summary>
        /// 向下攻击  
        /// </summary>
        public int DownAnimationIndex { get; protected set; }
        /// <summary>
        /// 特殊攻击  
        /// </summary>
        public int SpecialAnimationIndex { get; protected set; }
        /// <summary>
        /// 形态转换  
        /// </summary>
        public int AltAnimationIndex { get; protected set; }
        /// <summary>
        /// 处决  
        /// </summary>
        public int ExecuteAnimationIndex { get; protected set; }
        /// <summary>
        /// 普通处决倍率  
        /// </summary>
        public float ExecuteNormalMultiplier { get; protected set; }
        /// <summary>
        /// 破防处决倍率  
        /// </summary>
        public float ExecuteCollapsedMultiplier { get; protected set; }
        /// <summary>
        /// 普通攻击  
        /// </summary>
        public float[] NormalHPDamage { get; protected set; }
        /// <summary>
        ///   
        /// </summary>
        public float[] NormalPoiseDamage { get; protected set; }
        /// <summary>
        /// 向上攻击  
        /// </summary>
        public float UpHPDamage { get; protected set; }
        /// <summary>
        ///   
        /// </summary>
        public float UpPoiseDamage { get; protected set; }
        /// <summary>
        /// 向下攻击  
        /// </summary>
        public float DownHPDamage { get; protected set; }
        /// <summary>
        ///   
        /// </summary>
        public float DownPoiseDamage { get; protected set; }
        /// <summary>
        /// 特殊攻击  
        /// </summary>
        public float[] SpecialHPDamage { get; protected set; }
        /// <summary>
        ///   
        /// </summary>
        public float[] SpecialPoiseDamage { get; protected set; }
        /// <summary>
        /// 特殊攻击  
        /// </summary>
        public float[] AltHPDamage { get; protected set; }
        /// <summary>
        ///   
        /// </summary>
        public float[] AltPoiseDamage { get; protected set; }

        
        public void ParseDataRow(string input)
        {
            string[] text = input.Split('	');
            int index = 0;
        
            Id = int.Parse(text[index++]);
            Name = DataTableExtension.GetStringFromKey(text[index++]);
            SAtkName = text[index++];
            NormalAnimationIndex = DataTableExtension.ParseIntArr(text[index++]);
            UpAnimationIndex = int.Parse(text[index++]);
            DownAnimationIndex = int.Parse(text[index++]);
            SpecialAnimationIndex = int.Parse(text[index++]);
            AltAnimationIndex = int.Parse(text[index++]);
            ExecuteAnimationIndex = int.Parse(text[index++]);
            ExecuteNormalMultiplier = float.Parse(text[index++]);
            ExecuteCollapsedMultiplier = float.Parse(text[index++]);
            NormalHPDamage = DataTableExtension.ParseFloatArr(text[index++]);
            NormalPoiseDamage = DataTableExtension.ParseFloatArr(text[index++]);
            UpHPDamage = float.Parse(text[index++]);
            UpPoiseDamage = float.Parse(text[index++]);
            DownHPDamage = float.Parse(text[index++]);
            DownPoiseDamage = float.Parse(text[index++]);
            SpecialHPDamage = DataTableExtension.ParseFloatArr(text[index++]);
            SpecialPoiseDamage = DataTableExtension.ParseFloatArr(text[index++]);
            AltHPDamage = DataTableExtension.ParseFloatArr(text[index++]);
            AltPoiseDamage = DataTableExtension.ParseFloatArr(text[index++]);

        }
        
        private void AvoidJIT()
        {
            new Dictionary<int, DRWeapon>();
        }
    }
}