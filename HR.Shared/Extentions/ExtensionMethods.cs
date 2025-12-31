using System.Globalization;

namespace HR.Shared.Extentions

{
    public static class ExtensionMethods
    {
        public static bool In<T>(this T source, params T[] list)
        {
            return list.Contains(source);
        }
        public static int ToInt16(this object obj)
        {
            if (string.IsNullOrEmpty(obj.toString()))
                return 0;
            return Convert.ToInt16(obj);
        }

        public static int ToInt32(this object obj)
        {
            if (string.IsNullOrEmpty(obj.toString()))
                return 0;
            return Convert.ToInt32(obj);
        }

        public static long ToInt64(this object obj)
        {
            if (string.IsNullOrEmpty(obj.toString()))
                return 0;
            return Convert.ToInt64(obj);
        }

        public static double ToDouble(this object obj)
        {
            if (string.IsNullOrEmpty(obj.toString()))
                return 0;
            return Convert.ToDouble(obj);
        }

        public static bool ToBoolean(this object obj)
        {
            if (string.IsNullOrEmpty(obj.toString()))
                return false;
            return Convert.ToBoolean(obj);
        }

        public static char ToChar(this object obj)
        {
            return Convert.ToChar(obj);
        }

        public static bool IsDbNull(this object obj)
        {
            return Convert.IsDBNull(obj);
        }

        public static byte ToByte(this object obj)
        {
            return Convert.ToByte(obj);
        }

        public static decimal ToDecimal(this object obj)
        {
            if (string.IsNullOrEmpty(obj.toString()))
                return 0;
            return Convert.ToDecimal(obj);
        }

        public static string toString(this object obj)
        {
            return Convert.ToString(obj);
        }

        public static string Capitalize(this string phrase)
        {
            TextInfo textInfo = CultureInfo.CurrentCulture.TextInfo;
            return textInfo.ToTitleCase(phrase.ToLower());
        }

        public static DateTime ToDateTime(this object obj)
        {
            //return Helper.GetCompanyTimeZoneDate();
            //TimeZoneInfo timeZoneInfo;
            //DateTime dateTime;
            //timeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById(TimeZone);
            //return dateTime = TimeZoneInfo.ConvertTime(Convert.ToDateTime(obj), timeZoneInfo);
            return Convert.ToDateTime(obj);
        }

        public static string ToSqlDateFormat(this object obj)
        {
            return Convert.ToDateTime(obj).ToString("yyyy-MM-dd HH:mm:ss.fff");
        }

        public static bool IsNull(this object obj)
        {
            return string.IsNullOrEmpty(obj.toString());
        }
		
		private static readonly IDictionary<string, string> ImageMimeDictionary = new Dictionary<string, string>
            {
                { ".bmp", "image/bmp" },
                { ".dib", "image/bmp" },
                { ".gif", "image/gif" },
                { ".svg", "image/svg+xml" },
                { ".jpe", "image/jpeg" },
                { ".jpeg", "image/jpeg" },
                { ".jpg", "image/jpeg" },
                { ".png", "image/png" },
                { ".pnz", "image/png" }
            };

        public static bool IsVideoFile(this string fileName)
        {
            string[] videoExtensions = { ".mp4", ".avi", ".mov", ".wmv", ".flv", ".webm" };
            string extension = Path.GetExtension(fileName);

            if (string.IsNullOrEmpty(extension))
            {
                return false;
            }
            return videoExtensions.Contains(extension.ToLower());
        }

        public static bool IsImageFile(this string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
                return false;
            var extension = Path.GetExtension(fileName);
            return ImageMimeDictionary.ContainsKey(extension.ToLower());
        }

        public static bool IsPdfFile(this string fileName)
        {
            return Path.GetExtension(fileName) == ".pdf";
        }

        public static string GetLastFourDigits(this string creditCardNumber)
        {
            if (creditCardNumber.Length >= 4)
            {
                string lastFourDigits = creditCardNumber.Substring(creditCardNumber.Length - 4);
                return lastFourDigits;
            }
            else
            {
                return "Invalid Card Number";
            }
        }
        
        //public static DateTime ToBillingExpiredDate(this DateTime PurchasedData, int type)
        //{
        //    return PurchasedData.AddMonths((PriceTypes)type == PriceTypes.Monthly ? 1 : 12);
        //}
    }
}
