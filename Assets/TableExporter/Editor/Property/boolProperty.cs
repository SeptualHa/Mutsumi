namespace Exportor
{
    internal class boolProperty : Property
    {
        protected override bool OnFormatCheck(string content)
        {
            return bool.TryParse(content, out bool temp);
        }

        public override string OnEmptyReplace()
        {
            return "FALSE";
        }

        public override string GetParseFunc()
        {
            return "bool.Parse";
        }

        public override string GetArrParseFunc()
        {
            return "DataTableExtension.ParseBoolArr";
        }
    }
}

