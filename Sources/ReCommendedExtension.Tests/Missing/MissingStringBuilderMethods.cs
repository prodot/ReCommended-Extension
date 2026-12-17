using System.Text;

namespace ReCommendedExtension.Tests.Missing;

internal static class MissingStringBuilderMethods
{
    extension(StringBuilder stringBuilder)
    {
        public StringBuilder Append(StringBuilder? value, [NonNegativeValue] int startIndex, [NonNegativeValue] int count)
            => (value, startIndex, count) switch
            {
                (null, 0, 0) or ({ }, _, 0) => stringBuilder,
                _ => stringBuilder.Append(value?.ToString(startIndex, count)),
            };

        public StringBuilder AppendJoin(string? separator, params object?[] values) => stringBuilder.Append(string.Join(separator, values));

        public StringBuilder AppendJoin(string? separator, params ReadOnlySpan<object?> values)
            => stringBuilder.Append(string.Join(separator, [..values]));

        public StringBuilder AppendJoin<T>(string? separator, [InstantHandle] IEnumerable<T> values)
            => stringBuilder.Append(string.Join(separator, values));

        public StringBuilder AppendJoin(string? separator, params string?[] values) => stringBuilder.Append(string.Join(separator, values));

        public StringBuilder AppendJoin(string? separator, params ReadOnlySpan<string?> values)
            => stringBuilder.Append(string.Join(separator, [..values]));

        public StringBuilder AppendJoin(char separator, params object?[] values) => stringBuilder.Append(string.Join($"{separator}", values));

        public StringBuilder AppendJoin(char separator, params ReadOnlySpan<object?> values)
            => stringBuilder.Append(string.Join($"{separator}", [..values]));

        public StringBuilder AppendJoin<T>(char separator, [InstantHandle] IEnumerable<T> values)
            => stringBuilder.Append(string.Join($"{separator}", values));

        public StringBuilder AppendJoin(char separator, params string?[] values) => stringBuilder.Append(string.Join($"{separator}", values));

        public StringBuilder AppendJoin(char separator, params ReadOnlySpan<string?> values)
            => stringBuilder.Append(string.Join($"{separator}", [..values]));

        public static StringBuilder MoveChunks(StringBuilder source)
        {
            var builder = new StringBuilder(source.Capacity, source.MaxCapacity);

            builder.Append(source);

            source.Clear();

            return builder;
        }
    }
}