namespace Exportor
{
    internal class stringProperty : Property
    {
        protected override bool OnFormatCheck(string content)
        {
            return true;
        }

        public override string OnEmptyReplace()
        {
            return "";
        }

        public override string GetParseFunc()
        {
            return "";
        }

        public override string GetArrParseFunc()
        {
            return "DataTableExtension.ParseStringArr";
        }
    }
}

