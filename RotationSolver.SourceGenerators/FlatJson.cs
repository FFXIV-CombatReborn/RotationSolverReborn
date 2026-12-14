using System.Globalization;
using System.Text;

namespace RotationSolver.SourceGenerators;

public static class FlatJson
{
	public static Dictionary<string, string> Parse(string text)
	{
		var result = new Dictionary<string, string>(StringComparer.Ordinal);
		var index = 0;
		SkipWhitespace(text, ref index);
		Expect(text, ref index, '{');
		SkipWhitespace(text, ref index);
		if (Peek(text, index) == '}')
		{
			return result;
		}

		while (true)
		{
			SkipWhitespace(text, ref index);
			var key = ReadString(text, ref index);
			SkipWhitespace(text, ref index);
			Expect(text, ref index, ':');
			SkipWhitespace(text, ref index);
			result[key] = ReadString(text, ref index);
			SkipWhitespace(text, ref index);

			var next = Peek(text, index);
			index++;
			if (next == '}')
			{
				return result;
			}

			if (next != ',')
			{
				throw new FormatException($"Expected ',' or '}}' at position {index - 1}. Only flat string-to-string JSON is supported.");
			}
		}
	}

	public static string Write(IEnumerable<KeyValuePair<string, string>> entries)
	{
		var sb = new StringBuilder();
		sb.Append('{');
		var first = true;
		foreach (var entry in entries)
		{
			sb.Append(first ? "\n" : ",\n");
			first = false;
			sb.Append("  ");
			AppendString(sb, entry.Key);
			sb.Append(": ");
			AppendString(sb, entry.Value);
		}

		sb.Append(first ? "}\n" : "\n}\n");
		return sb.ToString();
	}

	private static void AppendString(StringBuilder sb, string value)
	{
		sb.Append('"');
		foreach (var c in value)
		{
			switch (c)
			{
				case '"':
				sb.Append("\\\"");
				break;
				case '\\':
				sb.Append("\\\\");
				break;
				case '\n':
				sb.Append("\\n");
				break;
				case '\r':
				sb.Append("\\r");
				break;
				case '\t':
				sb.Append("\\t");
				break;
				default:
				if (c < ' ')
				{
					sb.Append("\\u").Append(((int)c).ToString("x4", CultureInfo.InvariantCulture));
				}
				else
				{
					sb.Append(c);
				}

				break;
			}
		}

		sb.Append('"');
	}

	private static char Peek(string text, int index)
		=> index < text.Length ? text[index] : throw new FormatException("Unexpected end of JSON.");

	private static void Expect(string text, ref int index, char expected)
	{
		if (Peek(text, index) != expected)
		{
			throw new FormatException($"Expected '{expected}' at position {index}. Only flat string-to-string JSON is supported.");
		}

		index++;
	}

	private static void SkipWhitespace(string text, ref int index)
	{
		while (index < text.Length && (char.IsWhiteSpace(text[index]) || text[index] == '﻿'))
		{
			index++;
		}
	}

	private static string ReadString(string text, ref int index)
	{
		Expect(text, ref index, '"');
		var sb = new StringBuilder();
		while (true)
		{
			var c = Peek(text, index++);
			if (c == '"')
			{
				return sb.ToString();
			}

			if (c != '\\')
			{
				sb.Append(c);
				continue;
			}

			var escape = Peek(text, index++);
			switch (escape)
			{
				case '"':
				sb.Append('"');
				break;
				case '\\':
				sb.Append('\\');
				break;
				case '/':
				sb.Append('/');
				break;
				case 'b':
				sb.Append('\b');
				break;
				case 'f':
				sb.Append('\f');
				break;
				case 'n':
				sb.Append('\n');
				break;
				case 'r':
				sb.Append('\r');
				break;
				case 't':
				sb.Append('\t');
				break;
				case 'u':
				if (index + 4 > text.Length)
				{
					throw new FormatException("Unexpected end of JSON.");
				}

				sb.Append((char)int.Parse(text.Substring(index, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture));
				index += 4;
				break;
				default:
				throw new FormatException($"Invalid escape '\\{escape}' at position {index - 1}.");
			}
		}
	}
}
