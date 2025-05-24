using System.Collections.Generic;
using UnityEngine;

namespace GDT
{
    /// <summary>
    /// Item data,Item.xlsx
    /// </summary>
    public class DRItem:IData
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
        /// 类型  
        /// </summary>
        public int Type { get; protected set; }
        /// <summary>
        /// 图片  
        /// </summary>
        public string Image { get; protected set; }
        /// <summary>
        /// 描述  
        /// </summary>
        public string Description { get; protected set; }
        /// <summary>
        /// 唯一的  
        /// </summary>
        public bool OnlyOne { get; protected set; }
        /// <summary>
        /// 可丢弃/放置  
        /// </summary>
        public bool Discardable { get; protected set; }
        /// <summary>
        /// 可自动补充  
        /// </summary>
        public bool AutoSupply { get; protected set; }
        /// <summary>
        /// 可使用  
        /// </summary>
        public bool Usable { get; protected set; }
        /// <summary>
        /// 使用动画  
        /// </summary>
        public string AnimClip { get; protected set; }
        /// <summary>
        /// 可用角色  
        /// </summary>
        public int UsableChar { get; protected set; }
        /// <summary>
        /// 地面使用  
        /// </summary>
        public bool UsableGround { get; protected set; }
        /// <summary>
        /// 空中使用  
        /// </summary>
        public bool UsableAir { get; protected set; }
        /// <summary>
        /// 使用消耗  
        /// </summary>
        public int[] UseCost { get; protected set; }
        /// <summary>
        /// 使用效果  
        /// </summary>
        public string OnUse { get; protected set; }
        /// <summary>
        /// 效果参数类型  
        /// </summary>
        public int[] OnUseArgType { get; protected set; }
        /// <summary>
        /// 效果参数  
        /// </summary>
        public string[] OnUseArg { get; protected set; }
        /// <summary>
        /// 魔法背景文字  
        /// </summary>
        public string MagicFitter { get; protected set; }
        /// <summary>
        /// 魔法显示文字  
        /// </summary>
        public string MagicShow { get; protected set; }

        
        public void ParseDataRow(string input)
        {
            string[] text = input.Split('	');
            int index = 0;
        
            Id = int.Parse(text[index++]);
            Name = DataTableExtension.GetStringFromKey(text[index++]);
            Type = int.Parse(text[index++]);
            Image = text[index++];
            Description = text[index++];
            OnlyOne = bool.Parse(text[index++]);
            Discardable = bool.Parse(text[index++]);
            AutoSupply = bool.Parse(text[index++]);
            Usable = bool.Parse(text[index++]);
            AnimClip = text[index++];
            UsableChar = int.Parse(text[index++]);
            UsableGround = bool.Parse(text[index++]);
            UsableAir = bool.Parse(text[index++]);
            UseCost = DataTableExtension.ParseIntArr(text[index++]);
            OnUse = text[index++];
            OnUseArgType = DataTableExtension.ParseIntArr(text[index++]);
            OnUseArg = DataTableExtension.ParseStringArr(text[index++]);
            MagicFitter = text[index++];
            MagicShow = text[index++];

        }
        
        private void AvoidJIT()
        {
            new Dictionary<int, DRItem>();
        }
    }
}