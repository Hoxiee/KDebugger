using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;

namespace NiDebugger.Editor.Utility
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    public class JsonNodeAttribute : Attribute
    {
        public readonly string Key;
        
        public JsonNodeAttribute()
        {
        }
        
        public JsonNodeAttribute(string key)
        {
            Key = key;
        }
    }
    
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    public class JsonIgnoreAttribute : Attribute
    {
        public JsonIgnoreAttribute()
        {
        }
    }
    
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
    public class JsonObjectAttribute : Attribute
    {
        public readonly bool IgnoreDefault;

        public JsonObjectAttribute()
        {
        }
        
        public JsonObjectAttribute(bool ignoreDefault)
        {
            IgnoreDefault = ignoreDefault;
        }
    }

    public static class KJson
    {
        public static string Serialize<T>(T obj, bool pretty = false)
        {
            var json = KJsonSerializer.Serialize(obj);

            return pretty ? KJsonUtility.PrettyPrint(json) : json;
        }
        
        public static T Deserialize<T>(string json)
        {
            return KJsonDeserializer.Deserialize<T>(json);
        }
        
        public static string PrettyPrint(string json, int indentPower = 4)
        {
            return KJsonUtility.PrettyPrint(json, indentPower);
        }
    }

    public static class KJsonSerializer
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
                sb.AppendFormat(@"""{0}""", KJsonUtility.EscapeString((string)(object)value));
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
    }
    
    public static class KJsonDeserializer
    {
        public static T Deserialize<T>(string json)
        {
            return (T)Deserialize(typeof(T), KJsonTokenizer.Tokenize(json).GetEnumerator());
        } 
        
        private static object Deserialize(Type type, IEnumerator<KJsonTokenizer.Token> tokens)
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
                
                while (tokens.MoveNext() && tokens.Current.Type != KJsonTokenizer.TokenType.ArrayEnd)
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
                
                while (tokens.MoveNext() && tokens.Current.Type != KJsonTokenizer.TokenType.ArrayEnd)
                {
                    list.Add(Deserialize(elementType, tokens));
                }
                
                return list;
            }

            if (type == typeof(IDictionary) || (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Dictionary<,>)))
            {
                var keyType = type.GetGenericArguments()[0];
                var valueType = type.GetGenericArguments()[1];
                var dictType = typeof(Dictionary<,>).MakeGenericType(keyType, valueType);
                var dict = (IDictionary)Activator.CreateInstance(dictType);
                
                var expectKey = true;
                object key = null;
                
                while (tokens.MoveNext() && tokens.Current.Type != KJsonTokenizer.TokenType.ObjectEnd)
                {
                    if (expectKey && tokens.Current.Type == KJsonTokenizer.TokenType.String)
                    {
                        key = Deserialize(keyType, tokens);
                        expectKey = false;
                    }
                    else if (!expectKey && tokens.Current.Type == KJsonTokenizer.TokenType.Colon)
                    {
                        tokens.MoveNext();
                        var value = Deserialize(valueType, tokens);
                        dict.Add(key, value);
                        expectKey = true;
                    }
                }
                
                return dict;
            }

            if (type.IsClass || type.IsValueType)
            {
                var instance = Activator.CreateInstance(type);
                
                while (tokens.MoveNext() && tokens.Current.Type != KJsonTokenizer.TokenType.ObjectEnd)
                {
                    if (tokens.Current.Type == KJsonTokenizer.TokenType.String)
                    {
                        var propertyName = tokens.Current.Value;
                        tokens.MoveNext();
                        if (tokens.Current.Type == KJsonTokenizer.TokenType.Colon)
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
    
    public static class KJsonTokenizer
    {
        public static IEnumerable<Token> Tokenize(string json, bool suppressError = true)
        {
            var i = 0;
            while (i < json.Length)
            {
                if (char.IsWhiteSpace(json[i]))
                {
                    i++;
                    continue;
                }
                
                switch (json[i])
                {
                    case '{':   yield return new Token(TokenType.ObjectStart, "{"); i++; break;
                    case '}':   yield return new Token(TokenType.ObjectEnd, "}"); i++; break;
                    case '[':   yield return new Token(TokenType.ArrayStart, "["); i++; break;
                    case ']':   yield return new Token(TokenType.ArrayEnd, "]"); i++; break;
                    case ':':   yield return new Token(TokenType.Colon, ":"); i++; break;
                    case ',':   yield return new Token(TokenType.Comma, ","); i++; break;
                    default:
                    {
                        if (i + 4 < json.Length && json.Substring(i, 4) == "true")
                        {
                            yield return new Token(TokenType.True, "true");
                            i += 4;
                        }
                        else if (i + 5 < json.Length && json.Substring(i, 5) == "false")
                        {
                            yield return new Token(TokenType.False, "false");
                            i += 5;
                        }
                        else if (i + 4 < json.Length && json.Substring(i, 4) == "null")
                        {
                            yield return new Token(TokenType.Null, "null");
                            i += 4;
                        }
                        else if (json[i] == '"')
                        {
                            var sb = new StringBuilder();
                            
                            i++;
                            while (i < json.Length)
                            {
                                if (json[i] == '\\')
                                {
                                    if (++i < json.Length)
                                    {
                                        switch (json[i])
                                        {
                                            case '"':   sb.Append('"');     break;
                                            case '\\':  sb.Append('\\');    break;
                                            case '/':   sb.Append('/');     break;
                                            case 'b':   sb.Append('\b');    break;
                                            case 'f':   sb.Append('\f');    break;
                                            case 'n':   sb.Append('\n');    break;
                                            case 'r':   sb.Append('\r');    break;
                                            case 't':   sb.Append('\t');    break;
                                            case 'u':
                                            {
                                                if (json.Length > i + 4 && int.TryParse(json.Substring(i + 1, 4),
                                                        NumberStyles.HexNumber, null, out var h))
                                                {
                                                    sb.Append((char)h);
                                                    i += 4;
                                                }
                                                break;
                                            }
                                            default:    sb.Append(json[i]); break;
                                        }
                                    }
                                }
                                else if (json[i] == '"')
                                {
                                    break;
                                }
                                else
                                {
                                    sb.Append(json[i]);
                                }
                                
                                i++;
                            }
                            
                            yield return new Token(TokenType.String, sb.ToString());
                            
                            i++;
                        }
                        else if (char.IsDigit(json[i]) || json[i] == '-')
                        {
                            var sb = new StringBuilder();

                            if (json[i] == '-')
                            {
                                AppendCurrentChar();
                            }

                            AppendDigitSequence();

                            if (i < json.Length && json[i] == '.')
                            {
                                AppendCurrentChar();
                                AppendDigitSequence();
                            }

                            if (i < json.Length && (json[i] == 'e' || json[i] == 'E'))
                            {
                                AppendCurrentChar();

                                if (i < json.Length && (json[i] == '+' || json[i] == '-'))
                                {
                                    AppendCurrentChar();
                                }

                                AppendDigitSequence();
                            }

                            yield return new Token(TokenType.Number, sb.ToString());

                            void AppendCurrentChar()
                            {
                                sb.Append(json[i]);
                                i++;
                            }

                            void AppendDigitSequence()
                            {
                                while (i < json.Length && char.IsDigit(json[i]))
                                {
                                    sb.Append(json[i]);
                                    i++;
                                }
                            }
                        }
                        else
                        {
                            if (!suppressError)
                            {
                                throw new Exception($"Unexpected character '{json[i]}' at position {i}");
                            }
                            
#if UNITY_5_3_OR_NEWER || UNITY_EDITOR
                            UnityEngine.Debug.LogError($"Unexpected character '{json[i]}' at position {i}");
#endif
                            
                            i++;
                        }

                        break;
                    }
                }
            }
        }
        
        public readonly struct Token
        {
            public readonly TokenType Type;
            public readonly string Value;
            
            public Token(TokenType type, string value)
            {
                Type = type;
                Value = value;
            }
            
            public override string ToString() => $"{Type.ToString()}: {Value}";
        }
        
        public enum TokenType
        {
            Null,
            True,
            False,
            String,
            Number,
            ObjectStart,
            ObjectEnd,
            ArrayStart,
            ArrayEnd,
            Colon,
            Comma,
        }
    }
    
    public static class KJsonUtility
    {
        public static string PrettyPrint(string json, int indentPower = 4)
        {
            var sb = new StringBuilder();
            
            var tokens = KJsonTokenizer.Tokenize(json).ToArray();
            
            var indentLevel = 0;
            
            for (var i = 0; i < tokens.Length; i++)
            {
                var token = tokens[i];
                
                switch (token.Type)
                {
                    case KJsonTokenizer.TokenType.ObjectStart:
                    case KJsonTokenizer.TokenType.ArrayStart:
                    {
                        if (i > 0 && tokens[i - 1].Type != KJsonTokenizer.TokenType.Colon)
                        {
                            sb.AppendLine();
                            AppendIndent(indentLevel);
                        }
                        sb.Append(token.Value);
                        sb.AppendLine();
                        AppendIndent(++indentLevel);
                        break;
                    }
                    case KJsonTokenizer.TokenType.ObjectEnd:
                    case KJsonTokenizer.TokenType.ArrayEnd:
                    {
                        sb.AppendLine();
                        AppendIndent(--indentLevel);
                        sb.Append(token.Value);
                        break;
                    }
                    case KJsonTokenizer.TokenType.Colon:
                    {
                        sb.Append(token.Value);
                        sb.Append(' ');
                        break;
                    }
                    case KJsonTokenizer.TokenType.Comma:
                    {
                        sb.Append(token.Value);
                        sb.AppendLine();
                        AppendIndent(indentLevel);
                        break;
                    }
                    case KJsonTokenizer.TokenType.String:
                    {
                        sb.Append('"');
                        sb.Append(EscapeString(token.Value));
                        sb.Append('"');
                        break;
                    }
                    case KJsonTokenizer.TokenType.Null:
                    case KJsonTokenizer.TokenType.True:
                    case KJsonTokenizer.TokenType.False:
                    case KJsonTokenizer.TokenType.Number:
                    default:
                    {
                        sb.Append(token.Value);
                        break;
                    }
                }
            }

            return sb.ToString();
            
            void AppendIndent(int level)
            {
                sb.Append(' ', level * indentPower);
            }
        }
        
        public static string EscapeString(string input)
        {
            var sb = new StringBuilder();
            
            foreach (var c in input)
            {
                switch (c)
                {
                    case '\n':  sb.Append(@"\n"); break;
                    case '\t':  sb.Append(@"\t"); break;
                    case '\b':  sb.Append(@"\b"); break;
                    case '\f':  sb.Append(@"\f"); break;
                    case '\r':  sb.Append(@"\r"); break;
                    case '\\':  sb.Append(@"\\"); break;
                    case '"':   sb.Append(@"\"""); break;
                    default:
                    {
                        if (char.GetUnicodeCategory(c) != UnicodeCategory.Control)
                        {
                            sb.Append(c);
                        }
                        
                        break;
                    }
                }
            }
            
            return sb.ToString();
        }
    }
}