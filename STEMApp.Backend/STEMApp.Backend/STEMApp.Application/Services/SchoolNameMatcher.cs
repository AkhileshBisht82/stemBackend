using System;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace STEMApp.Application.Services
{
    /// <summary>
    /// Normalizes and compares school names so that near-duplicate names
    /// (case differences, extra whitespace, minor spelling variations, or
    /// common abbreviations) are recognized as the same school.
    /// </summary>
    public static class SchoolNameMatcher
    {
        // Common words/abbreviations that should be ignored or normalized when comparing names.
        private static readonly (string Pattern, string Replacement)[] AbbreviationMap =
        {
            (@"\bpub\b", "public"),
            (@"\bint'?l\b", "international"),
            (@"\bintl\b", "international"),
            (@"\bst\b", "saint"),
            (@"\bsch\b", "school"),
            (@"\bacad\b", "academy"),
            (@"\bhs\b", "high school"),
            (@"\belem\b", "elementary"),
            (@"&", "and"),
        };

        /// <summary>
        /// Default similarity threshold (0..1). Names whose normalized similarity score
        /// is greater than or equal to this value are treated as the same school.
        /// </summary>
        public const double DefaultSimilarityThreshold = 0.88;

        /// <summary>
        /// Produces a normalized form of a school name for comparison: lowercase,
        /// trimmed, collapsed whitespace, expanded common abbreviations, and
        /// punctuation removed.
        /// </summary>
        public static string Normalize(string? name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return string.Empty;

            var value = name.Trim().ToLowerInvariant();

            foreach (var (pattern, replacement) in AbbreviationMap)
                value = Regex.Replace(value, pattern, replacement, RegexOptions.IgnoreCase);

            // Remove punctuation (keep letters, digits and spaces).
            value = Regex.Replace(value, @"[^a-z0-9\s]", " ");

            // Collapse multiple spaces into one.
            value = Regex.Replace(value, @"\s+", " ").Trim();

            return value;
        }

        /// <summary>
        /// Returns true when two school names are similar enough (after normalization)
        /// to be considered the same school.
        /// </summary>
        public static bool AreSimilar(string? nameA, string? nameB, double threshold = DefaultSimilarityThreshold)
        {
            var normalizedA = Normalize(nameA);
            var normalizedB = Normalize(nameB);

            if (normalizedA.Length == 0 || normalizedB.Length == 0)
                return normalizedA == normalizedB;

            if (normalizedA == normalizedB)
                return true;

            return SimilarityScore(normalizedA, normalizedB) >= threshold;
        }

        /// <summary>
        /// Similarity score in [0, 1] based on normalized Levenshtein edit distance.
        /// 1.0 means identical strings, 0.0 means completely different.
        /// </summary>
        public static double SimilarityScore(string normalizedA, string normalizedB)
        {
            var maxLength = Math.Max(normalizedA.Length, normalizedB.Length);
            if (maxLength == 0)
                return 1.0;

            var distance = LevenshteinDistance(normalizedA, normalizedB);
            return 1.0 - (double)distance / maxLength;
        }

        /// <summary>
        /// Classic iterative Levenshtein edit-distance implementation.
        /// </summary>
        public static int LevenshteinDistance(string a, string b)
        {
            if (string.IsNullOrEmpty(a)) return b?.Length ?? 0;
            if (string.IsNullOrEmpty(b)) return a.Length;

            var previousRow = Enumerable.Range(0, b.Length + 1).ToArray();
            var currentRow = new int[b.Length + 1];

            for (var i = 1; i <= a.Length; i++)
            {
                currentRow[0] = i;
                for (var j = 1; j <= b.Length; j++)
                {
                    var cost = a[i - 1] == b[j - 1] ? 0 : 1;
                    currentRow[j] = Math.Min(
                        Math.Min(currentRow[j - 1] + 1, previousRow[j] + 1),
                        previousRow[j - 1] + cost);
                }

                (previousRow, currentRow) = (currentRow, previousRow);
            }

            return previousRow[b.Length];
        }
    }
}
