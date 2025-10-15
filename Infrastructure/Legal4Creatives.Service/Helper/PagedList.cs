using System.Collections.Generic;
using System.Linq;

namespace Legal4Creatives.Service.Helper
{
    /// <summary>
    /// Paged List Class
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <seealso cref="System.Collections.Generic.List{T}" />
    /// <seealso cref="ECF.Data.Helper.IPagedList{T}" />
    public class PagedList<T> : List<T>, IPagedList<T>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PagedList{T}"/> class.
        /// </summary>
        public PagedList() { }

        /// <summary>
        /// Initializes a new instance of the <see cref="PagedList{T}"/> class.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <param name="pageIndex">Index of the page.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <param name="totalCount">The total count.</param>
        /// <param name="searchCount">The search count.</param>
        public PagedList(IQueryable<T> source, int pageIndex, int pageSize, int totalCount, int searchCount = 0)
        {
            if (pageSize == -1)
                pageSize = int.MaxValue - 1;

            SearchCount = searchCount;
            TotalCount = totalCount;
            TotalPages = TotalCount / pageSize;

            if (TotalCount % pageSize > 0)
                TotalPages++;

            PageSize = pageSize;
            PageIndex = pageIndex;
            AddRange(source.Skip(pageIndex * pageSize).Take(pageSize).ToList());
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PagedList{T}"/> class.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <param name="pageIndex">Index of the page.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <param name="searchCount">The search count.</param>
        public PagedList(IQueryable<T> source, int pageIndex, int pageSize = 10, int searchCount = 0)
        {
            if (pageSize == -1)
                pageSize = int.MaxValue - 1;

            int total = source.Count();
            SearchCount = searchCount;
            TotalCount = total;
            TotalPages = total / pageSize;

            if (total % pageSize > 0)
                TotalPages++;

            PageSize = pageSize;
            PageIndex = pageIndex;
            AddRange(source.Skip(pageIndex * pageSize).Take(pageSize).ToList());
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PagedList{T}"/> class.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <param name="pageIndex">Index of the page.</param>
        /// <param name="pageSize">Size of the page.</param>
        public PagedList(IList<T> source, int pageIndex, int pageSize)
        {
            TotalCount = source.Count();
            TotalPages = TotalCount / pageSize;

            if (TotalCount % pageSize > 0)
                TotalPages++;

            this.PageSize = pageSize;
            this.PageIndex = pageIndex;
            this.AddRange(source.Skip(pageIndex * pageSize).Take(pageSize).ToList());
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PagedList{T}"/> class.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <param name="pageIndex">Index of the page.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <param name="totalCount">The total count.</param>
        /// <param name="searchCount">The search count.</param>
        public PagedList(IEnumerable<T> source, int pageIndex, int pageSize, int totalCount, int searchCount = 0)
        {
            SearchCount = searchCount;
            TotalCount = totalCount;
            TotalPages = TotalCount / pageSize;

            if (TotalCount % pageSize > 0)
                TotalPages++;
            this.SearchCount = searchCount;
            this.PageSize = pageSize;
            this.PageIndex = pageIndex;
            this.AddRange(source.Skip(pageIndex * pageSize).Take(pageSize).ToList());
        }

        public int PageIndex { get; protected set; }
        public int PageSize { get; protected set; }
        public int TotalCount { get; set; }
        public int TotalPages { get; set; }
        public int SearchCount { get; set; }

        public bool HasPreviousPage
        {
            get { return (PageIndex > 0); }
        }

        public bool HasNextPage
        {
            get { return (PageIndex + 1 < TotalPages); }
        }
    }

    /// <summary>
    /// Page List Class
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class IPageList<T>
    {
        public IPageList()
        {
            Data = new List<T>();
        }
        public IEnumerable<T> Data { get; set; }
        public long TotalRecords { get; set; }
        public long TotalFilteredRecords { get; set; }
    }
}
