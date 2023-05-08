using System.Collections.Generic;
using System.Text;

namespace KDebugger.Services.Styling
{
    public static class ThemeUtility
    {
        public static string FormatString(string input)
        {
            if (input == null) return null;
            
            var words = new List<string>();
            var currentWord = new StringBuilder();

            foreach (var @char in input)
            {
                if (char.IsUpper(@char))
                {
                    if (currentWord.Length > 0 && !char.IsUpper(currentWord[currentWord.Length - 1]))
                    {
                        words.Add(currentWord.ToString());
                        currentWord.Clear();
                    }
                }

                currentWord.Append(@char);
            }

            if (currentWord.Length > 0)
            {
                words.Add(currentWord.ToString());
            }
            
            return string.Join(" ", words).Replace("_ ", "/").Replace('_', '/');
        }
    }
}