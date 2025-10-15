using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Data;
using System.Globalization;
using System.Linq;

namespace Evince.Utility
{
    /// <summary>
    /// Constants Helper Class
    /// </summary>
    public class ConstantsHelper
    {
        public const string DateFormat = "MM/dd/yyyy";
        public const string DateTimeFormat = "MM/dd/yyyy hh:mm";
        public const string CurrencyCultureInfo = "en-US";
        public const string CurrencySymbol = "$ ";
    }

    /// <summary>
    /// Extensions Class
    /// </summary>
    public static class Extensions
    {
        /// <summary>
        /// Converts to type.
        /// </summary>
        /// <typeparam name="TReturn">The type of the return.</typeparam>
        /// <param name="model">The model.</param>
        /// <returns></returns>
        public static TReturn ToType<TReturn>(this object model)
        {
            if (model == null)
                return default(TReturn);

            var jsonString = JsonConvert.SerializeObject(model, new JsonSerializerSettings()
            {
                //PreserveReferencesHandling = PreserveReferencesHandling.All,
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                Formatting = Formatting.Indented,
                MissingMemberHandling = MissingMemberHandling.Ignore,
                NullValueHandling = NullValueHandling.Ignore
            });
            return JsonConvert.DeserializeObject<TReturn>(jsonString);
        }

        /// <summary>
        /// Epoches to date time.
        /// </summary>
        /// <param name="epoch">The epoch.</param>
        /// <returns></returns>
        public static DateTime EpochToDateTime(long epoch)
        {
            return new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddSeconds(epoch);
        }

        #region Date time 

        /// <summary>
        /// Convert UTC to Local time zone
        /// </summary>
        /// <param name="utcDateTime"></param>
        /// <returns></returns>
        public static DateTime ToLocal(this DateTime utcDateTime, string timeZone = null)
        {
            TimeZoneInfo timeZoneInfo = TimeZoneInfo.Local;

            if (!string.IsNullOrEmpty(timeZone))
                timeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById(timeZone);

            var utcKindDate = DateTime.SpecifyKind(utcDateTime, DateTimeKind.Utc);
            return TimeZoneInfo.ConvertTimeFromUtc(utcKindDate, timeZoneInfo);
        }

        /// <summary>
        /// Convert UTC to Local time zone
        /// </summary>
        /// <param name="utcDateTime"></param>
        /// <returns></returns>
        public static DateTime? ToLocal(this DateTime? utcDateTime, string timeZone = null)
        {
            if (utcDateTime.HasValue)
            {
                return ToLocal(utcDateTime.Value, timeZone);
            }
            return utcDateTime;
        }

        /// <summary>
        /// Convert Local time to UTC 
        /// </summary>
        /// <param name="utcDateTime"></param>
        /// <returns></returns>
        public static DateTime? ToUtc(this DateTime? localDateTime, string timeZone = null)
        {
            if (localDateTime.HasValue)
            {
                TimeZoneInfo timeZoneInfo = TimeZoneInfo.Local;

                if (!string.IsNullOrEmpty(timeZone))
                    timeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById(timeZone);

                return TimeZoneInfo.ConvertTimeToUtc(localDateTime.Value, timeZoneInfo);
            }
            return localDateTime;
        }

        /// <summary>
        /// Gets the age.
        /// </summary>
        /// <param name="dateOfBirth">The date of birth.</param>
        /// <returns></returns>
        public static int GetAge(this DateTime? dateOfBirth)
        {
            var today = DateTime.Today;

            var a = (today.Year * 100 + today.Month) * 100 + today.Day;
            var b = (dateOfBirth?.Year * 100 + dateOfBirth?.Month) * 100 + dateOfBirth?.Day;

            return ((int)a - (int)b) / 10000;
        }

        /// <summary>
        /// Converts to datestring.
        /// </summary>
        /// <param name="dateTime">The date time.</param>
        /// <returns></returns>
        public static string ToDateString(this DateTime? dateTime)
        {
            if (dateTime.HasValue)
            {
                return Convert.ToDateTime(dateTime).ToString(ConstantsHelper.DateFormat);
            }
            return "";
        }

        /// <summary>
        /// Converts to datestring.
        /// </summary>
        /// <param name="dateTime">The date time.</param>
        /// <returns></returns>
        public static string ToDateString(this DateTime dateTime)
        {
            return Convert.ToDateTime(dateTime).ToString(ConstantsHelper.DateFormat);
        }

        /// <summary>
        /// Converts to localdatestring.
        /// </summary>
        /// <param name="dateTime">The date time.</param>
        /// <returns></returns>
        public static string ToLocalDateString(this DateTime? dateTime)
        {
            if (dateTime.HasValue)
            {
                return Convert.ToDateTime(dateTime.ToLocal()).ToString(ConstantsHelper.DateFormat);
            }
            return "";
        }

        /// <summary>
        /// Converts to localdatestring.
        /// </summary>
        /// <param name="dateTime">The date time.</param>
        /// <returns></returns>
        public static string ToLocalDateString(this DateTime dateTime)
        {
            return Convert.ToDateTime(dateTime.ToLocal()).ToString(ConstantsHelper.DateFormat);
        }

        /// <summary>
        /// Converts to datetimestring.
        /// </summary>
        /// <param name="dateTime">The date time.</param>
        /// <returns></returns>
        public static string ToDateTimeString(this DateTime? dateTime)
        {
            if (dateTime.HasValue)
            {
                return Convert.ToDateTime(dateTime).ToString(ConstantsHelper.DateTimeFormat);
            }
            return "";
        }

        /// <summary>
        /// Converts to localdatetimestring.
        /// </summary>
        /// <param name="dateTime">The date time.</param>
        /// <returns></returns>
        public static string ToLocalDateTimeString(this DateTime? dateTime)
        {
            if (dateTime.HasValue)
            {
                return Convert.ToDateTime(dateTime.ToLocal()).ToString(ConstantsHelper.DateTimeFormat);
            }
            return "";
        }

        /// <summary>
        /// Converts to datetimestring.
        /// </summary>
        /// <param name="dateTime">The date time.</param>
        /// <returns></returns>
        public static string ToDateTimeString(this DateTime dateTime)
        {
            return Convert.ToDateTime(dateTime).ToString(ConstantsHelper.DateTimeFormat);
        }

        /// <summary>
        /// Converts to localdatetimestring.
        /// </summary>
        /// <param name="dateTime">The date time.</param>
        /// <returns></returns>
        public static string ToLocalDateTimeString(this DateTime dateTime)
        {
            return Convert.ToDateTime(dateTime.ToLocal()).ToString(ConstantsHelper.DateTimeFormat);
        }
        /// <summary>
        /// Converts the date to actual database format.
        /// </summary>
        /// <param name="SearchDate">The search date.</param>
        /// <returns></returns>
        public static string ConvertDateToActualDBFormat(string SearchDate)
        {
            return DateTime.ParseExact(SearchDate, "MM'/'dd'/'yyyy", CultureInfo.InvariantCulture).ToString("yyyy'-'MM'-'dd");
        }

        /// <summary>
        /// Converts the date to actual database format.
        /// </summary>
        /// <param name="SearchDate">The search date.</param>
        /// <returns></returns>
        public static string ConvertDateToXeroFormat(string SearchDate)
        {
            return DateTime.ParseExact(SearchDate, "MM'/'dd'/'yyyy", CultureInfo.InvariantCulture).ToString("yyyy, MM, dd");
        }

        public static string ConvertDateTimeToXeroFormat(string SearchDate)
        {
            return DateTime.ParseExact(SearchDate, "MM'-'dd'-'yyyy", CultureInfo.InvariantCulture).ToString("MM/dd/yyyy");
        }


        /// <summary>
        /// Converts to uscurrencyformate.
        /// </summary>
        /// <param name="amount">The amount.</param>
        /// <returns></returns>
        public static string ToUsCurrencyFormate(this decimal amount)
        {
            return amount.ToString("C", new CultureInfo(ConstantsHelper.CurrencyCultureInfo));
        }

        /// <summary>
        /// Converts to uscurrencyformate.
        /// </summary>
        /// <param name="amount">The amount.</param>
        /// <returns></returns>
        public static string ToUsCurrencyFormate(this decimal? amount)
        {
            if (amount.HasValue)
            {
                return amount.Value.ToString("C", new CultureInfo(ConstantsHelper.CurrencyCultureInfo));
            }
            return "";
        }

        #endregion

        /// <summary>
        /// Converts to mapdatatablerow.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dataTable">The data table.</param>
        /// <returns></returns>
        public static T ToMapDataTableRow<T>(this DataTable dataTable)
        {
            if (dataTable == null)
                return default(T);

            var jsonString = new JObject(dataTable.Columns.Cast<DataColumn>().Select(c => new JProperty(c.ColumnName, JToken.FromObject(dataTable.Rows[0][c])))).ToString(Formatting.None);
            return JsonConvert.DeserializeObject<T>(jsonString);
        }

        /// <summary>
        /// Gets the name of the date for file.
        /// </summary>
        /// <value>
        /// The name of the date for file.
        /// </value>
        public static string DateForFileName
        {
            get
            {
                DateTime date = new DateTime();
                DateTime dateForValue = DateTime.UtcNow;
                if (dateForValue.Month == 1)
                    date = new DateTime(dateForValue.Year - 1, 12, 1);
                else
                    date = new DateTime(dateForValue.Year, dateForValue.Month - 1, 1);
                return $"{date.ToString("MMMM")}-{date.Year}";
            }
        }
    }
}
