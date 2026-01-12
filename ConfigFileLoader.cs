using System.Globalization;

namespace UsbMonitor
{
    internal class ConfigFileLoader
    {
        public static IEnumerable<KeyValuePair<int, string>> StreamPairs(string filePath)
        {
            int lineNo = 0;
            foreach (var raw in File.ReadLines(filePath))
            {
                lineNo++;
                var line = raw.Trim();
                if (line.Length == 0 || line.StartsWith("#") || line.StartsWith(";"))
                {
                    continue;
                }

                // Find first ':' or '=' as the separator
                int sepIdx = -1;
                for (int i = 0; i < line.Length; i++)
                {
                    char c = line[i];
                    if (c == ':' || c == '=')
                    {
                        sepIdx = i;
                        break;
                    }
                }
                if (sepIdx < 0)
                {
                    throw new FormatException($"Missing ':' or '=' on line {lineNo}");
                }

                var left = line.Substring(0, sepIdx).Trim();
                var right = line.Substring(sepIdx + 1).Trim();

                if (!int.TryParse(left, NumberStyles.Integer, CultureInfo.InvariantCulture, out int key))
                {
                    throw new FormatException($"Invalid number '{left}' on line {lineNo}");
                }

                string value;
                if (right.StartsWith("'"))
                {
                    if (!right.EndsWith("'") || right.Length < 2)
                    {
                        throw new FormatException($"Unterminated quoted value on line {lineNo}");
                    }
                    var inner = right.Substring(1, right.Length - 2);
                    value = inner.Replace("''", "'");
                }
                else
                {
                    value = right; // unquoted: use as-is (already trimmed)
                }

                yield return new KeyValuePair<int, string>(key, value);
            }
        }

        public static Dictionary<string, int> LoadNumberStringPairs(string filePath)
        {
            var result = new Dictionary<string, int>();

            foreach (var kv in StreamPairs(filePath))
            {
                result.Add(kv.Value, kv.Key);
            }

            return result;
        }

    }
}
