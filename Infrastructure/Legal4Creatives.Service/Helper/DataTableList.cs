using System.Collections.Generic;

namespace Legal4Creatives.Service.Helper
{
    /// <summary>
    /// Data Table List
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class DataTableList<T>
    {
        public int draw { get; set; }
        public long recordsTotal { get; set; }
        public long recordsFiltered { get; set; }
        public IEnumerable<T> data { get; set; }
    }
}
