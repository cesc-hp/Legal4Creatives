using System.Collections.Generic;

namespace Evince.Utility
{
    #region || *** Response Object For Web*** ||
    /// <summary>
    /// Response Data List Class
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <seealso cref="Evince.Utility.ResponseStatus" />
    public class ResponseDataList<T> : ResponseStatus
    {
        public IEnumerable<T> Data { get; set; }
        public long Count { get; set; }
        public long SearchCount { get; set; }
    }

    /// <summary>
    /// Response Data Class
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <seealso cref="Evince.Utility.ResponseStatus" />
    public class ResponseData<T> : ResponseStatus
    {
        public T Data { get; set; }
    }

    /// <summary>
    /// Response Status Class
    /// </summary>
    public class ResponseStatus
    {
        public bool Status { get; set; }
        public string Message { get; set; }
    }

    #endregion
}
