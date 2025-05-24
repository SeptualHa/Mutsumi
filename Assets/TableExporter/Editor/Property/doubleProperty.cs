namespace Exportor
{
    internal class doubleProperty : Property
    {
        protected override bool OnFormatCheck(string content)
        {
            return double.TryParse(content, out double temp);
        }

        public override string OnEmptyReplace()
        {
            return "0";
        }

        public override string GetParseFunc()
        {
            return "double.Parse";
        }

        public override string GetArrParseFunc()
        {
            return "DataTableExtension.ParseDoubleArr";
        }
    }
}

