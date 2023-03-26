using System;
using System.Collections.Generic;
using System.Linq;

namespace KDebugger.Utility
{
    public static class KNumberTypesUtility
    {
        public static readonly Type[] Integer =
        {
            typeof(sbyte), typeof(byte), typeof(short),
            typeof(ushort), typeof(int), typeof(uint),
            typeof(long), typeof(ulong),
        };

        public static readonly Type[] Decimal =
        {
            typeof(float), typeof(double),
        };

        public static readonly IReadOnlyDictionary<Type, ValueRange> ValueRanges = new Dictionary<Type, ValueRange>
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

        public static double FixValueRange(Type type, double value)
        {
            if (!ValueRanges.ContainsKey(type)) return 0;
            
            var range = ValueRanges[type];

            if (value < range.MinValue)
            {
                value = range.MinValue;
            }
            else if (value > range.MaxValue)
            {
                value = range.MaxValue;
            }

            return value;
        }

        /// <summary>
        /// Return true if the value is a number
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public static bool IsNumber(Type type) => IsInteger(type) || IsDecimal(type);

        /// <summary>
        /// Return true if the value is a integer
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public static bool IsInteger(Type type) => Integer.Any(t => t == type);
        
        /// <summary>
        /// Return true if the value is a decimal
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public static bool IsDecimal(Type type) => Decimal.Any(t => t == type);
        
        public readonly struct ValueRange
        {
            public readonly double MinValue;
            public readonly double MaxValue;

            public ValueRange(double minValue, double maxValue)
            {
                MaxValue = maxValue;
                MinValue = minValue;
            }
        }
    }
}