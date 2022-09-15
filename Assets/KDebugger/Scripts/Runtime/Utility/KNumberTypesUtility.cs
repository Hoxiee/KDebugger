using System;
using System.Collections.Generic;
using System.Linq;

namespace Kato.KDebugger.Runtime.Utility
{
    internal static class KNumberTypesUtility
    {
        internal static readonly Type[] Integer =
        {
            typeof(sbyte), typeof(byte), typeof(short),
            typeof(ushort), typeof(int), typeof(uint),
            typeof(long), typeof(ulong),
        };

        internal static readonly Type[] Decimal =
        {
            typeof(float), typeof(double),
        };

        internal static readonly IReadOnlyDictionary<Type, ValueRange> ValueRanges = new Dictionary<Type, ValueRange>
        {
            { typeof(sbyte), new ValueRange(sbyte.MinValue, sbyte.MaxValue) },
            { typeof(byte), new ValueRange(byte.MinValue, byte.MaxValue) },
            { typeof(short), new ValueRange(short.MinValue, short.MaxValue) },
            { typeof(ushort), new ValueRange(ushort.MinValue, ushort.MaxValue) },
            { typeof(int), new ValueRange(int.MinValue, int.MaxValue) },
            { typeof(uint), new ValueRange(uint.MinValue, uint.MaxValue) },
            { typeof(long), new ValueRange(long.MinValue, long.MaxValue) },
            { typeof(ulong), new ValueRange(ulong.MinValue, ulong.MaxValue) },
            { typeof(float), new ValueRange(float.MinValue, float.MaxValue) },
            { typeof(double), new ValueRange(double.MinValue, double.MaxValue) },
        };
        
        /// <summary>
        /// Return true if the value is a number
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        internal static bool IsNumber(Type type) => IsInteger(type) || IsDecimal(type);
        
        /// <summary>
        /// Return true if the value is a integer
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        internal static bool IsInteger(Type type) => Integer.Any(t => t == type);
        
        /// <summary>
        /// Return true if the value is a decimal
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        internal static bool IsDecimal(Type type) => Decimal.Any(t => t == type);
        
        internal readonly struct ValueRange
        {
            internal readonly double MinValue;
            internal readonly double MaxValue;

            internal ValueRange(double minValue, double maxValue)
            {
                MaxValue = maxValue;
                MinValue = minValue;
            }
        }
    }
}