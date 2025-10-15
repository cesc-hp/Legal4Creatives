namespace Evince.Utility
{
    /// <summary>
    /// Datataram Parameter Class
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class DtParam<T>
    {
        public T Search { get; set; }
        //The number of elements in the page
        public int Size { get; set; }
        public int PageNumber { get; set; }

        public DtSort Sort { get; set; }

        public object Data { get; set; }
    }

    /// <summary>
    /// Datatable Sort Class
    /// </summary>
    public class DtSort
    {
        public string Dir { get; set; }
        public string Prop { get; set; }

        public const string Asc = "asc";
        public const string Desc = "desc";
    }
}
