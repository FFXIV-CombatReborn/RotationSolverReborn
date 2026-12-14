using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Collections.Immutable;
using System.Text;

namespace RotationSolver.SourceGenerators;

[Generator(LanguageNames.CSharp)]
public class LocalizationGenerator : IIncrementalGenerator
{
	public const string SourceLanguage = "en";

	private static readonly DiagnosticDescriptor OutOfDateDescriptor = new(
		"RS005",
		"Localization source out of date",
		"Localization/en.json is out of date ({0} new, {1} changed, {2} removed). Run 'dotnet run Localization/Export.cs' from the solution folder.",
		"Localization",
		DiagnosticSeverity.Warning,
		true);

	private static readonly DiagnosticDescriptor ConflictDescriptor = new(
		"RS006",
		"Localization key conflict",
		"Localization key '{0}' has different English text in more than one place. Rename one of the types or members.",
		"Localization",
		DiagnosticSeverity.Warning,
		true);

	private static readonly DiagnosticDescriptor InvalidFileDescriptor = new(
		"RS007",
		"Invalid localization file",
		"Localization file '{0}' could not be read: {1}",
		"Localization",
		DiagnosticSeverity.Warning,
		true);

	private sealed class EntryList : IEquatable<EntryList>
	{
		public static EntryList Empty { get; } = new([]);

		public KeyValuePair<string, string>[] Entries { get; }

		public EntryList(List<KeyValuePair<string, string>> entries)
		{
			Entries = [.. entries];
		}

		public bool Equals(EntryList? other)
		{
			if (other is null || other.Entries.Length != Entries.Length)
			{
				return false;
			}

			for (var i = 0; i < Entries.Length; i++)
			{
				if (Entries[i].Key != other.Entries[i].Key || Entries[i].Value != other.Entries[i].Value)
				{
					return false;
				}
			}

			return true;
		}

		public override bool Equals(object? obj) => obj is EntryList other && Equals(other);

		public override int GetHashCode()
		{
			unchecked
			{
				var hash = 17;
				foreach (var entry in Entries)
				{
					hash = (hash * 31) ^ entry.Key.GetHashCode();
				}

				return hash;
			}
		}
	}

	private readonly struct LocalizationFile : IEquatable<LocalizationFile>
	{
		public string Code { get; }
		public string Path { get; }
		public string Content { get; }

		public LocalizationFile(string code, string path, string content)
		{
			Code = code;
			Path = path;
			Content = content;
		}

		public bool Equals(LocalizationFile other) => Code == other.Code && Path == other.Path && Content == other.Content;

		public override bool Equals(object? obj) => obj is LocalizationFile other && Equals(other);

		public override int GetHashCode() => Path.GetHashCode() ^ Content.Length;
	}

	public void Initialize(IncrementalGeneratorInitializationContext context)
	{
		var descriptions = context.SyntaxProvider.ForAttributeWithMetadataName(
			LocalizationKeys.DescriptionAttribute,
			static (node, _) => node is EnumMemberDeclarationSyntax,
			static (ctx, _) => IsGenerated(ctx.TargetNode) ? EntryList.Empty : ExtractEnumMember(ctx.TargetSymbol)).Collect();

		var uiMembers = context.SyntaxProvider.ForAttributeWithMetadataName(
			LocalizationKeys.UIAttribute,
			static (node, _) => node is VariableDeclaratorSyntax or PropertyDeclarationSyntax,
			static (ctx, _) => IsGenerated(ctx.TargetNode) ? EntryList.Empty : Extract(ctx.TargetSymbol)).Collect();

		var enumNames = context.SyntaxProvider.ForAttributeWithMetadataName(
			LocalizationKeys.LocalizedNamesAttribute,
			static (node, _) => node is EnumDeclarationSyntax,
			static (ctx, _) => IsGenerated(ctx.TargetNode) ? EntryList.Empty : Extract(ctx.TargetSymbol)).Collect();

		var files = context.AdditionalTextsProvider
			.Where(static text => IsLocalizationFile(text.Path))
			.Select(static (text, token) => new LocalizationFile(
				System.IO.Path.GetFileNameWithoutExtension(text.Path),
				text.Path,
				text.GetText(token)?.ToString() ?? string.Empty))
			.Collect();

		var combined = descriptions.Combine(uiMembers).Combine(enumNames).Combine(files);

		context.RegisterSourceOutput(combined, static (spc, data) =>
		{
			var (((descriptionLists, uiLists), nameLists), localizationFiles) = data;
			Execute(spc, descriptionLists, uiLists, nameLists, localizationFiles);
		});
	}

	private static bool IsLocalizationFile(string path)
	{
		if (!path.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}

		var directory = System.IO.Path.GetFileName(System.IO.Path.GetDirectoryName(path) ?? string.Empty);
		return string.Equals(directory, "Localization", StringComparison.OrdinalIgnoreCase);
	}

	private static bool IsGenerated(SyntaxNode node)
		=> node.SyntaxTree.FilePath.EndsWith(".g.cs", StringComparison.OrdinalIgnoreCase);

	private static EntryList Extract(ISymbol symbol)
	{
		List<KeyValuePair<string, string>> entries = [];
		LocalizationKeys.Collect(symbol, entries);
		return new EntryList(entries);
	}

	private static EntryList ExtractEnumMember(ISymbol symbol)
	{
		List<KeyValuePair<string, string>> entries = [];
		LocalizationKeys.Collect(symbol, entries);

		if (symbol.ContainingType is { TypeKind: TypeKind.Enum } enumType
			&& SymbolEqualityComparer.Default.Equals(FirstDescribedMember(enumType), symbol))
		{
			foreach (var member in enumType.GetMembers())
			{
				if (member is IFieldSymbol { HasConstantValue: true } field && !HasDescription(field))
				{
					LocalizationKeys.Collect(field, entries);
				}
			}
		}

		return new EntryList(entries);
	}

	private static IFieldSymbol? FirstDescribedMember(INamedTypeSymbol enumType)
	{
		foreach (var member in enumType.GetMembers())
		{
			if (member is IFieldSymbol { HasConstantValue: true } field && HasDescription(field))
			{
				return field;
			}
		}

		return null;
	}

	private static bool HasDescription(IFieldSymbol field)
		=> field.GetAttributes().Any(static a => a.AttributeClass?.ToDisplayString() == LocalizationKeys.DescriptionAttribute);

	private static void Execute(
		SourceProductionContext context,
		ImmutableArray<EntryList> descriptionLists,
		ImmutableArray<EntryList> uiLists,
		ImmutableArray<EntryList> nameLists,
		ImmutableArray<LocalizationFile> localizationFiles)
	{
		var tables = new SortedDictionary<string, Dictionary<string, string>>(StringComparer.Ordinal);
		Dictionary<string, string>? source = null;

		foreach (var file in localizationFiles)
		{
			Dictionary<string, string> parsed;
			try
			{
				parsed = FlatJson.Parse(file.Content);
			}
			catch (FormatException ex)
			{
				context.ReportDiagnostic(Diagnostic.Create(InvalidFileDescriptor, Location.None, file.Path, ex.Message));
				continue;
			}

			if (file.Code == SourceLanguage)
			{
				source = parsed;
			}
			else
			{
				tables[file.Code] = parsed;
			}
		}

		if (source != null)
		{
			List<string> conflicts = [];
			var current = LocalizationKeys.Merge(
				descriptionLists.Concat(uiLists).Concat(nameLists).SelectMany(static list => list.Entries),
				conflicts);

			foreach (var key in conflicts)
			{
				context.ReportDiagnostic(Diagnostic.Create(ConflictDescriptor, Location.None, key));
			}

			int added = 0, changed = 0;
			foreach (var entry in current)
			{
				if (!source.TryGetValue(entry.Key, out var value))
				{
					added++;
				}
				else if (value != entry.Value)
				{
					changed++;
				}
			}

			var removed = source.Keys.Count(key => !current.ContainsKey(key));

			if (added + changed + removed > 0)
			{
				context.ReportDiagnostic(Diagnostic.Create(OutOfDateDescriptor, Location.None, added, changed, removed));
			}
		}

		context.AddSource("LocalizationTables.g.cs", GenerateTables(tables));
	}

	private static string GenerateTables(SortedDictionary<string, Dictionary<string, string>> tables)
	{
		var sb = new StringBuilder();
		sb.AppendLine("// <auto-generated/>");
		sb.AppendLine("#nullable enable");
		sb.AppendLine("namespace RotationSolver.Engine.Localization;");
		sb.AppendLine();
		sb.AppendLine("internal static class LocalizationTables");
		sb.AppendLine("{");
		sb.AppendLine("\tpublic static global::System.Collections.Generic.IReadOnlyDictionary<string, string>? Get(string code) => code switch");
		sb.AppendLine("\t{");
		foreach (var code in tables.Keys)
		{
			var name = Identifier(code);
			sb.AppendLine($"\t\t{SymbolDisplay.FormatLiteral(code, true)} => _{name} ??= Create{name}(),");
		}

		sb.AppendLine("\t\t_ => null,");
		sb.AppendLine("\t};");

		foreach (var table in tables)
		{
			var name = Identifier(table.Key);
			sb.AppendLine();
			sb.AppendLine($"\tprivate static global::System.Collections.Generic.Dictionary<string, string>? _{name};");
			sb.AppendLine();
			sb.AppendLine($"\tprivate static global::System.Collections.Generic.Dictionary<string, string> Create{name}() => new(global::System.StringComparer.Ordinal)");
			sb.AppendLine("\t{");
			foreach (var entry in table.Value.OrderBy(static entry => entry.Key, StringComparer.Ordinal))
			{
				if (string.IsNullOrEmpty(entry.Value))
				{
					continue;
				}

				sb.AppendLine($"\t\t[{SymbolDisplay.FormatLiteral(entry.Key, true)}] = {SymbolDisplay.FormatLiteral(entry.Value, true)},");
			}

			sb.AppendLine("\t};");
		}

		sb.AppendLine("}");
		return sb.ToString();
	}

	private static string Identifier(string code)
	{
		var sb = new StringBuilder();
		foreach (var c in code)
		{
			sb.Append(char.IsLetterOrDigit(c) ? c : '_');
		}

		return sb.ToString();
	}
}
