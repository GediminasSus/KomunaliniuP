namespace KomunaliniuP.Common
{
    public static class SortMaps
    {

        public static readonly Dictionary<string, Sort> Utility = new()
        {
            ["pavadinimasa-b"] = Sort.UtiNameAsc,
            ["pavadinimasb-a"] = Sort.UtiNameDesc,
            ["id1-2"] = Sort.UtiIdAsc,
            ["id2-1"] = Sort.UtiIdDesc,
        };

        public static readonly Dictionary<string, Sort> Community = new()
        {
            ["pavadinimasa-b"] = Sort.ComNameAsc,
            ["pavadinimasb-a"] = Sort.ComNameDesc,
            ["id1-2"] = Sort.ComIdAsc,
            ["id2-1"] = Sort.ComIdDesc,
        };

        public static readonly Dictionary<string, Sort> Manager = new()
        {
            ["pavadinimasa-b"] = Sort.ManComNameAsc,
            ["pavadinimasb-a"] = Sort.ManComNameDesc,
            ["id1-2"] = Sort.ManComIdAsc,
            ["id2-1"] = Sort.ManComIdDesc,
        };
    }
}
