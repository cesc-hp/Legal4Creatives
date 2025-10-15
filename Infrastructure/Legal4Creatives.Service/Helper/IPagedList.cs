using System.Collections.Generic;

namespace Legal4Creatives.Service.Helper
{
    /// <summary>
    /// Paged List Class
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <seealso cref="System.Collections.Generic.IList{T}" />
    public interface IPagedList<T> : IList<T>
    {
        int PageIndex { get; }
        int PageSize { get; }
        int TotalCount { get; }
        int TotalPages { get; }
        int SearchCount { get; }
        bool HasPreviousPage { get; }
        bool HasNextPage { get; }
    }
}
