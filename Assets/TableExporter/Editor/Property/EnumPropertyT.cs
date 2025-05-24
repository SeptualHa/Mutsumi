using System.Collections.Generic;

using System;

namespace Exportor
{
    internal class EnumPropertyT : Property
    {
        private Type type;
        private string enumName;

        public void SetEnum(Type type, string enumName)
        {
            this.type = type;
            this.enumName = enumName;
        }

        protected override bool OnFormatCheck(string content)
        {
            return Enum.TryParse(type, content, out object result);
        }

        public override string OnEmptyReplace()
        {
            return "";
        }

        public override string GetParseFunc()
        {
            return "System.Enum.Parse<" + enumName + ">";
        }

        public override string GetArrParseFunc()
        {
            return "DataTableExtension.ParseEnumArr<" + enumName + ">";
        }
    }
}

