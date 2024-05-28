using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;

namespace KDebugger.Editor.Helpers
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    public class JsonNodeAttribute : Attribute
    {
        public string Key { get; }

        public JsonNodeAttribute()
        {
        }

        public JsonNodeAttribute(string key)
        {
            Key = key;
        }
    }
    
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
    public class JsonObjectAttribute : Attribute
    {
        public bool IgnoreDefault { get; }

        public JsonObjectAttribute(bool ignoreDefault = false)
        {
            IgnoreDefault = ignoreDefault;
        }
    }
    
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    public class JsonIgnoreAttribute : Attribute
    {
    }
    
    public static class KJson
    {
        public static string Serialize<T>(T obj, bool pretty = false)
        {
            var json = JsonSerializer.Serialize(obj);

            return pretty ? JsonFormatter.PrettyPrint(json) : json;
        }
        
        public static T Deserialize<T>(string json)
        {
            return JsonDeserializer.Deserialize<T>(json);
        }
        
        public static string PrettyPrint(string json)
        {
            return JsonFormatter.PrettyPrint(json);
        }
    }

    public static class JsonSerializer
    {
        public static string Serialize<T>(T obj)
        {
            var sb = new StringBuilder();

            SerializeValue(sb, obj);

            return sb.ToString();
        }

        private static void SerializeValue<T>(StringBuilder sb, T value)
        {
            if (value == null)
            {
                sb.Append("null");
            }
            else if (value is string)
            {
                sb.AppendFormat("\"{0}\"", EscapeString((string)(object)value));
            }
            else if (value is bool)
            {
                sb.Append((bool)(object)value ? "true" : "false");
            }
            else if (value is char || value is byte || value is short ||
                     value is int || value is long || value is float ||
                     value is double || value is decimal)
            {
                sb.Append(Convert.ToString(value, CultureInfo.InvariantCulture));
            }
            else if (value is IDictionary dict)
            {
                SerializeDictionary(sb, dict);
            }
            else if (value is IEnumerable list)
            {
                SerializeArray(sb, list);
            }
            else
            {
                SerializeObject(sb, value);
            }
        }

        private static void SerializeDictionary(StringBuilder sb, IDictionary dict)
        {
            sb.Append("{");
            var first = true;
            foreach (DictionaryEntry entry in dict)
            {
                if (!first)
                {
                    sb.Append(",");
                }

                SerializeValue(sb, entry.Key);
                sb.Append(": ");
                SerializeValue(sb, entry.Value);
                first = false;
            }

            sb.Append("}");
        }

        private static void SerializeArray(StringBuilder sb, IEnumerable list)
        {
            sb.Append("[");
            var first = true;
            foreach (var item in list)
            {
                if (!first)
                {
                    sb.Append(",");
                }

                SerializeValue(sb, item);
                first = false;
            }

            sb.Append("]");
        }

        private static void SerializeObject(StringBuilder sb, object obj)
        {
            var members = obj.GetType()
                .GetMembers(BindingFlags.Public | BindingFlags.Instance)
                .Where(m =>
                    (m.MemberType == MemberTypes.Field ||
                     (m.MemberType == MemberTypes.Property && ((PropertyInfo)m).SetMethod != null)) &&
                    m.GetCustomAttribute<JsonIgnoreAttribute>() == null);

            sb.Append("{");
            var first = true;
            foreach (var member in members)
            {
                if (!first)
                {
                    sb.Append(",");
                }

                var key = member.Name;
                var jsonNodeAttr = member.GetCustomAttribute<JsonNodeAttribute>();
                if (jsonNodeAttr != null)
                {
                    key = jsonNodeAttr.Key;
                }

                sb.AppendFormat("\"{0}\": ", key);

                var value = member.MemberType == MemberTypes.Field
                    ? ((FieldInfo)member).GetValue(obj)
                    : ((PropertyInfo)member).GetValue(obj);

                if (value != null)
                {
                    SerializeValue(sb, value);
                }
                else
                {
                    sb.Append("null");
                }

                first = false;
            }

            sb.Append("}");
        }

        private static string EscapeString(string s)
        {
            var sb = new StringBuilder();
            foreach (var c in s)
            {
                switch (c)
                {
                    case '"':   sb.Append("\\\""); break;
                    case '\\':  sb.Append(@"\\"); break;
                    case '\b':  sb.Append(@"\b"); break;
                    case '\f':  sb.Append(@"\f"); break;
                    case '\n':  sb.Append(@"\n"); break;
                    case '\r':  sb.Append(@"\r"); break;
                    case '\t':  sb.Append(@"\t"); break;
                    default:
                    {
                        if (char.GetUnicodeCategory(c) != UnicodeCategory.Control) sb.Append(c); 
                        
                        break;
                    }
                }
            }

            return sb.ToString();
        }
    }
    
    public static class JsonDeserializer
    {
        public static T Deserialize<T>(string json)
        {
            var tokens = JsonTokenizer.Tokenize(json).GetEnumerator();
            
            return (T)Deserialize(typeof(T), tokens);
        }
        
        private static object Deserialize(Type type, IEnumerator<JsonTokenizer.JsonToken> tokens)
        {
            if (type.IsValueType)
            {
                if (type == typeof(int))        return int.Parse(tokens.Current.Value, CultureInfo.InvariantCulture);
                if (type == typeof(double))     return double.Parse(tokens.Current.Value, CultureInfo.InvariantCulture);
                if (type == typeof(float))      return float.Parse(tokens.Current.Value, CultureInfo.InvariantCulture);
                if (type == typeof(bool))       return bool.Parse(tokens.Current.Value);
                if (type == typeof(char))       return char.Parse(tokens.Current.Value);
                if (type == typeof(long))       return long.Parse(tokens.Current.Value, CultureInfo.InvariantCulture);
                if (type == typeof(short))      return short.Parse(tokens.Current.Value, CultureInfo.InvariantCulture);
                if (type == typeof(byte))       return byte.Parse(tokens.Current.Value, CultureInfo.InvariantCulture);
                if (type == typeof(decimal))    return decimal.Parse(tokens.Current.Value, CultureInfo.InvariantCulture);
                if (type == typeof(uint))       return uint.Parse(tokens.Current.Value, CultureInfo.InvariantCulture);
                if (type == typeof(ulong))      return ulong.Parse(tokens.Current.Value, CultureInfo.InvariantCulture);
                if (type == typeof(ushort))     return ushort.Parse(tokens.Current.Value, CultureInfo.InvariantCulture);
            }

            if (type == typeof(string))
            {
                return tokens.Current.Value;
            }

            if (type.IsArray)
            {
                var elementType = type.GetElementType();
                var list = new List<object>();
                
                while (tokens.MoveNext() && tokens.Current.Type != JsonTokenizer.JsonTokenType.ArrayEnd)
                {
                    list.Add(Deserialize(elementType, tokens));
                }
                
                return list.ToArray();
            }

            if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(List<>))
            {
                var elementType = type.GetGenericArguments()[0];
                var listType = typeof(List<>).MakeGenericType(elementType);
                var list = (IList)Activator.CreateInstance(listType);
                
                while (tokens.MoveNext() && tokens.Current.Type != JsonTokenizer.JsonTokenType.ArrayEnd)
                {
                    list.Add(Deserialize(elementType, tokens));
                }
                
                return list;
            }

            if (type == typeof(IDictionary) || (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Dictionary<,>)))
            {
                var keyType = type.GetGenericArguments()[0];
                var valueType = type.GetGenericArguments()[1];
                var dictionaryType = typeof(Dictionary<,>).MakeGenericType(keyType, valueType);
                var dictionary = (IDictionary)Activator.CreateInstance(dictionaryType);
                
                var expectKey = true;
                object key = null;
                
                while (tokens.MoveNext() && tokens.Current.Type != JsonTokenizer.JsonTokenType.ObjectEnd)
                {
                    if (expectKey && tokens.Current.Type == JsonTokenizer.JsonTokenType.String)
                    {
                        key = Deserialize(keyType, tokens);
                        expectKey = false;
                    }
                    else if (!expectKey && tokens.Current.Type == JsonTokenizer.JsonTokenType.Colon)
                    {
                        tokens.MoveNext();
                        var value = Deserialize(valueType, tokens);
                        dictionary.Add(key, value);
                        expectKey = true;
                    }
                }
                
                return dictionary;
            }

            if (type.IsClass || type.IsValueType)
            {
                var instance = Activator.CreateInstance(type);
                
                while (tokens.MoveNext() && tokens.Current.Type != JsonTokenizer.JsonTokenType.ObjectEnd)
                {
                    if (tokens.Current.Type == JsonTokenizer.JsonTokenType.String)
                    {
                        var propertyName = tokens.Current.Value;
                        tokens.MoveNext();
                        if (tokens.Current.Type == JsonTokenizer.JsonTokenType.Colon)
                        {
                            tokens.MoveNext();

                            var member = type
                                .GetMembers(BindingFlags.Public | BindingFlags.Instance)
                                .FirstOrDefault(m =>
                                    (m.MemberType == MemberTypes.Field || m.MemberType == MemberTypes.Property) &&
                                    m.GetCustomAttribute<JsonIgnoreAttribute>() == null &&
                                    m.GetCustomAttribute<JsonNodeAttribute>()?.Key == propertyName);

                            if (member != null)
                            {
                                object value;
                                
                                switch (member)
                                {
                                    case FieldInfo field:
                                        value = Deserialize(field.FieldType, tokens);
                                        field.SetValue(instance, value);
                                        break;
                                    case PropertyInfo property:
                                        value = Deserialize(property.PropertyType, tokens);
                                        property.SetValue(instance, value);
                                        break;
                                }
                            }
                        }
                    }
                }

                return instance;
            }

            return null;
        }
    }
    
    public static class JsonTokenizer
    {
        public static readonly Regex TokenRegex =
            new Regex(@"(""((?:\\.|[^""])*)""|-?\d+(?:\.\d+)?(?:[eE]-?\d+)?|true|false|null|[\[\]{}:,])|(\s+)");

        public static IEnumerable<JsonToken> Tokenize(string json)
        {
            foreach (Match match in TokenRegex.Matches(json))
            {
                var value = match.Groups[1].Value;
                if (!string.IsNullOrWhiteSpace(value))
                {
                    yield return TokenizeValue(value);
                }
            }
        }

        private static JsonToken TokenizeValue(string value)
        {
            switch (value)
            {
                case "[":       return new JsonToken(JsonTokenType.ArrayStart, value);
                case "]":       return new JsonToken(JsonTokenType.ArrayEnd, value);
                case "{":       return new JsonToken(JsonTokenType.ObjectStart, value);
                case "}":       return new JsonToken(JsonTokenType.ObjectEnd, value);
                case ":":       return new JsonToken(JsonTokenType.Colon, value);
                case ",":       return new JsonToken(JsonTokenType.Comma, value);
                case "true":    return new JsonToken(JsonTokenType.True, value);
                case "false":   return new JsonToken(JsonTokenType.False, value);
                case "null":    return new JsonToken(JsonTokenType.Null, value);
                default:
                {
                    if (value.StartsWith("\"") && value.EndsWith("\""))
                    {
                        return new JsonToken(JsonTokenType.String, UnescapeString(value.Trim('"')));
                    }
                    
                    return new JsonToken(JsonTokenType.Number, value);
                }
            }
        }
        
        private static string UnescapeString(string s)
        {
            return Regex.Replace(s, @"\\(.)", "$1");
        }
        
        public class JsonToken
        {
            public JsonTokenType Type { get; }
            public string Value { get; }

            public JsonToken(JsonTokenType type, string value)
            {
                Type = type;
                Value = value;
            }

            public override string ToString() => $"{Type.ToString()}: {Value}";
        }
        
        public enum JsonTokenType
        {
            String,
            Number,
            ObjectStart,
            ObjectEnd,
            ArrayStart,
            ArrayEnd,
            Colon,
            Comma,
            True,
            False,
            Null
        }
    }
    
    public static class JsonFormatter
    {
        public static string PrettyPrint(string json)
        {
            var level = 0;
            var output = new List<string>();
            var indent = 4;

            foreach (var ch in json)
            {
                switch (ch)
                {
                    case '[':
                    case '{':
                        output.Add(ch.ToString());
                        output.Add(Environment.NewLine);
                        output.Add(new string(' ', ++level * indent));
                        break;
                    case ']':
                    case '}':
                        output.Add(Environment.NewLine);
                        output.Add(new string(' ', --level * indent));
                        output.Add(ch.ToString());
                        break;
                    case ',':
                        output.Add(ch.ToString());
                        output.Add(Environment.NewLine);
                        output.Add(new string(' ', level * indent));
                        break;
                    default:
                        output.Add(ch.ToString());
                        break;
                }
            }

            return string.Concat(output);
        }
    }
}