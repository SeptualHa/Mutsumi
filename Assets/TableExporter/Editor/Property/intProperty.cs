namespace Exportor
{
    internal class intProperty : Property
    {
        protected override bool OnFormatCheck(string content)
        {
            return int.TryParse(content, out int temp);
        }

        public override string OnEmptyReplace()
        {
            return "0";
        }

        public override string GetParseFunc()
        {
            return "int.Parse";
        }

        public override string GetArrParseFunc()
        {
            return "DataTableExtension.ParseIntArr";
        }
    }
}

