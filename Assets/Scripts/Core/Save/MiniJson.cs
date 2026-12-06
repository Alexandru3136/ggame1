using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace CatConveyor.Core
{
    /// <summary>
    /// Just enough JSON for the save file, with no dependency (Unity has no System.Text.Json).
    /// Parsed values are <see cref="Dictionary{TKey,TValue}"/> (string keys), <see cref="List{T}"/>,
    /// string, long, double, bool or null. Malformed text throws <see cref="FormatException"/>.
    /// </summary>
    public static class MiniJson
    {
        public static object Parse(string text)
        {
            var reader = new Reader(text ?? throw new ArgumentNullException(nameof(text)));
            var value = reader.Value();
            reader.SkipSpace();
            if (!reader.AtEnd) throw reader.Error("text after the value");
            return value;
        }

        /// <summary>Writes objects (key/value pairs, in their order), lists, strings, integers, booleans and null, indented.</summary>
        public static string Write(object value)
        {
            var sb = new StringBuilder();
            Write(sb, value, 0);
            return sb.ToString();
        }

        private static void Write(StringBuilder sb, object value, int depth)
        {
            switch (value)
            {
                case null: sb.Append("null"); break;
                case bool b: sb.Append(b ? "true" : "false"); break;
                case string s: WriteString(sb, s); break;
                case int i: sb.Append(i.ToString(CultureInfo.InvariantCulture)); break;
                case long l: sb.Append(l.ToString(CultureInfo.InvariantCulture)); break;
                case IEnumerable<KeyValuePair<string, object>> pairs:
                    WriteItems(sb, '{', '}', pairs, depth, (p, d) => { WriteString(sb, p.Key); sb.Append(": "); Write(sb, p.Value, d); });
                    break;
                case IEnumerable<object> items:
                    WriteItems(sb, '[', ']', items, depth, (item, d) => Write(sb, item, d));
                    break;
                default: throw new ArgumentException($"Cannot write a {value.GetType().Name} as JSON.", nameof(value));
            }
        }

        private static void WriteItems<T>(StringBuilder sb, char open, char close, IEnumerable<T> items, int depth, Action<T, int> item)
        {
            sb.Append(open);
            var any = false;
            foreach (var x in items)
            {
                sb.Append(any ? ",\n" : "\n").Append(' ', 2 * (depth + 1));
                item(x, depth + 1);
                any = true;
            }
            if (any) sb.Append('\n').Append(' ', 2 * depth);
            sb.Append(close);
        }

        private static void WriteString(StringBuilder sb, string s)
        {
            sb.Append('"');
            foreach (var c in s)
            {
                switch (c)
                {
                    case '"': sb.Append("\\\""); break;
                    case '\\': sb.Append("\\\\"); break;
                    case '\n': sb.Append("\\n"); break;
                    case '\r': sb.Append("\\r"); break;
                    case '\t': sb.Append("\\t"); break;
                    default:
                        if (c < ' ') sb.Append("\\u").Append(((int)c).ToString("x4", CultureInfo.InvariantCulture));
                        else sb.Append(c);
                        break;
                }
            }
            sb.Append('"');
        }

        private sealed class Reader
        {
            private const string Escapes = "\"\\/bfnrt", Unescaped = "\"\\/\b\f\n\r\t";
            private readonly string text;
            private int pos;

            public Reader(string text) => this.text = text;

            public bool AtEnd => pos >= text.Length;

            public FormatException Error(string what) => new FormatException($"Bad JSON at {pos}: {what}.");

            public void SkipSpace()
            {
                while (!AtEnd && char.IsWhiteSpace(text[pos])) pos++;
            }

            public object Value()
            {
                SkipSpace();
                if (AtEnd) throw Error("unexpected end");
                var c = text[pos];
                if (c == '{') return Object();
                if (c == '[') return Array();
                if (c == '"') return String();
                if (c == '-' || char.IsDigit(c)) return Number();
                if (Word("true")) return true;
                if (Word("false")) return false;
                if (Word("null")) return null;
                throw Error($"unexpected '{c}'");
            }

            private Dictionary<string, object> Object()
            {
                var result = new Dictionary<string, object>();
                pos++;
                if (Next('}')) return result;
                do
                {
                    SkipSpace();
                    if (AtEnd || text[pos] != '"') throw Error("expected a key");
                    var key = String();
                    if (!Next(':')) throw Error("expected ':'");
                    result[key] = Value();
                } while (Next(','));
                if (!Next('}')) throw Error("expected ',' or '}'");
                return result;
            }

            private List<object> Array()
            {
                var result = new List<object>();
                pos++;
                if (Next(']')) return result;
                do result.Add(Value()); while (Next(','));
                if (!Next(']')) throw Error("expected ',' or ']'");
                return result;
            }

            private string String()
            {
                var sb = new StringBuilder();
                pos++;
                while (true)
                {
                    if (AtEnd) throw Error("unterminated string");
                    var c = text[pos++];
                    if (c == '"') return sb.ToString();
                    if (c != '\\') { sb.Append(c); continue; }
                    if (AtEnd) throw Error("unterminated escape");
                    var e = text[pos++];
                    var simple = Escapes.IndexOf(e);
                    if (simple >= 0) { sb.Append(Unescaped[simple]); continue; }
                    if (e != 'u') throw Error($"bad escape '\\{e}'");
                    if (pos + 4 > text.Length || !int.TryParse(text.Substring(pos, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var code))
                        throw Error("bad \\u escape");
                    sb.Append((char)code);
                    pos += 4;
                }
            }

            private object Number()
            {
                var start = pos;
                while (!AtEnd && "+-.eE0123456789".IndexOf(text[pos]) >= 0) pos++;
                var s = text.Substring(start, pos - start);
                if (long.TryParse(s, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var l)) return l;
                if (double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var d)) return d;
                throw Error($"bad number '{s}'");
            }

            private bool Next(char c)
            {
                SkipSpace();
                if (AtEnd || text[pos] != c) return false;
                pos++;
                return true;
            }

            private bool Word(string word)
            {
                if (string.CompareOrdinal(text, pos, word, 0, word.Length) != 0) return false;
                pos += word.Length;
                return true;
            }
        }
    }
}
