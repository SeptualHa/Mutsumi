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
        /// 图片icon  
        /// </summary>
        public string Image { get; protected set; }
        /// <summary>
        /// 可通常攻击  
        /// </summary>
        public bool UseAttack { get; protected set; }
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
        /// 上攻击消耗  
        /// </summary>
        public int[] UpUseCost { get; protected set; }
        /// <summary>
        /// 下攻击消耗  
        /// </summary>
        public int[] DownUseCost { get; protected set; }
        /// <summary>
        /// 特殊攻击消耗  
        /// </summary>
        public int[] SpecialUseCost { get; protected set; }
        /// <summary>
        /// 是否进入超状态  
        /// </summary>
        public int[] NormalSuperState { get; protected set; }
        /// <summary>
        ///   
        /// </summary>
        public int[] OtherSuperState { get; protected set; }
        /// <summary>
        /// 空中或地面  
        /// </summary>
        public int[] NormalAir { get; protected set; }
        /// <summary>
        ///   
        /// </summary>
        public int[] OtherAir { get; protected set; }
        /// <summary>
        /// 处决  
        /// </summary>
        public int ExecuteAnimationIndex { get; protected set; }
        /// <summary>
        /// 普通处决  
        /// </summary>
        public float ExecuteNormalMultiplier { get; protected set; }
        /// <summary>
        /// 破防处决  
        /// </summary>
        public float ExecuteCollapsedMultiplier { get; protected set; }
        /// <summary>
        ///   
        /// </summary>
        public float[] ExecuteComposition { get; protected set; }
        /// <summary>
        /// 特殊攻击名称  
        /// </summary>
        public string SAtkName { get; protected set; }
        /// <summary>
        /// 普通攻击  
        /// </summary>
        public float[] NormalHPDamage { get; protected set; }
        /// <summary>
        ///   
        /// </summary>
        public float[] NormalComposition { get; protected set; }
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
        public float[] UpComposition { get; protected set; }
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
        public float[] DownComposition { get; protected set; }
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
        public float[] SpecialComposition { get; protected set; }
        /// <summary>
        ///   
        /// </summary>
        public float[] SpecialPoiseDamage { get; protected set; }
        /// <summary>
        /// 切换攻击  
        /// </summary>
        public float[] AltHPDamage { get; protected set; }
        /// <summary>
        ///   
        /// </summary>
        public float[] AltComposition { get; protected set; }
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
            Image = text[index++];
            UseAttack = bool.Parse(text[index++]);
            NormalAnimationIndex = DataTableExtension.ParseIntArr(text[index++]);
            UpAnimationIndex = int.Parse(text[index++]);
            DownAnimationIndex = int.Parse(text[index++]);
            SpecialAnimationIndex = int.Parse(text[index++]);
            AltAnimationIndex = int.Parse(text[index++]);
            UpUseCost = DataTableExtension.ParseIntArr(text[index++]);
            DownUseCost = DataTableExtension.ParseIntArr(text[index++]);
            SpecialUseCost = DataTableExtension.ParseIntArr(text[index++]);
            NormalSuperState = DataTableExtension.ParseIntArr(text[index++]);
            OtherSuperState = DataTableExtension.ParseIntArr(text[index++]);
            NormalAir = DataTableExtension.ParseIntArr(text[index++]);
            OtherAir = DataTableExtension.ParseIntArr(text[index++]);
            ExecuteAnimationIndex = int.Parse(text[index++]);
            ExecuteNormalMultiplier = float.Parse(text[index++]);
            ExecuteCollapsedMultiplier = float.Parse(text[index++]);
            ExecuteComposition = DataTableExtension.ParseFloatArr(text[index++]);
            SAtkName = text[index++];
            NormalHPDamage = DataTableExtension.ParseFloatArr(text[index++]);
            NormalComposition = DataTableExtension.ParseFloatArr(text[index++]);
            NormalPoiseDamage = DataTableExtension.ParseFloatArr(text[index++]);
            UpHPDamage = float.Parse(text[index++]);
            UpComposition = DataTableExtension.ParseFloatArr(text[index++]);
            UpPoiseDamage = float.Parse(text[index++]);
            DownHPDamage = float.Parse(text[index++]);
            DownComposition = DataTableExtension.ParseFloatArr(text[index++]);
            DownPoiseDamage = float.Parse(text[index++]);
            SpecialHPDamage = DataTableExtension.ParseFloatArr(text[index++]);
            SpecialComposition = DataTableExtension.ParseFloatArr(text[index++]);
            SpecialPoiseDamage = DataTableExtension.ParseFloatArr(text[index++]);
            AltHPDamage = DataTableExtension.ParseFloatArr(text[index++]);
            AltComposition = DataTableExtension.ParseFloatArr(text[index++]);
            AltPoiseDamage = DataTableExtension.ParseFloatArr(text[index++]);

        }
        
        private void AvoidJIT()
        {
            new Dictionary<int, DRWeapon>();
        }
    }
}