using System;
using System.Globalization;

namespace KDebugger.Utility
{
    internal static class KSizeFormatter
    {
        private static readonly string[] SizeSuffixes = {"bytes", "KB", "MB", "GB", "TB", "PB", "EB", "ZB", "YB"};

        /// <summary>
        /// Returns the formatted size with suffix from kilobytes
        /// </summary>
        /// <param name="value"></param>
        /// <param name="decimalPlaces"></param>
        /// <returns></returns>
        internal static string FromKilobytes(long value, int decimalPlaces = 1)
            => FromBytes(value * 1024, decimalPlaces);

        /// <summary>
        /// Returns the formatted size with suffix from megabytes
        /// </summary>
        /// <param name="value"></param>
        /// <param name="decimalPlaces"></param>
        /// <returns></returns>
        internal static string FromMegabytes(long value, int decimalPlaces = 1)
            => FromBytes(value * 1024 * 1024, decimalPlaces);

        /// <summary>
        /// Returns the formatted size with suffix from gigabytes
        /// </summary>
        /// <param name="value"></param>
        /// <param name="decimalPlaces"></param>
        /// <returns></returns>
        internal static string FromGigabytes(long value, int decimalPlaces = 1)
            => FromBytes(value * 1024 * 1024 * 1024, decimalPlaces);

        /// <summary>
        /// Returns the formatted size with suffix from bytes
        /// </summary>
        /// <param name="value"></param>
        /// <param name="decimalPlaces"></param>
        /// <remarks>https://stackoverflow.com/questions/14488796/does-net-provide-an-easy-way-convert-bytes-to-kb-mb-gb-etc</remarks>
        /// <returns></returns>
        internal static string FromBytes(long value, int decimalPlaces = 1)
        {
            if (value < 0)
            {
                return $"-{FromBytes(-value, decimalPlaces)}";
            } 

            var i = 0;
            var dValue = (decimal) value;
            
            while (Math.Round(dValue, decimalPlaces) >= 1000)
            {
                dValue /= 1024;
                i++;
            }

            return $"{dValue.ToString($"N{decimalPlaces.ToString()}", CultureInfo.CurrentCulture)} {SizeSuffixes[i]}";
        }
    }
}