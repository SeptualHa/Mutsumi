namespace Exportor
{
    internal class floatProperty : Property
    {
        protected override bool OnFormatCheck(string content)
        {
            return float.TryParse(content, out float temp);
        }

        public override string OnEmptyReplace()
        {
            return "0";
        }

        public override string GetParseFunc()
        {
            return "float.Parse";
        }

        public override string GetArrParseFunc()
        {
            return "DataTableExtension.ParseFloatArr";
        }
    }
}

