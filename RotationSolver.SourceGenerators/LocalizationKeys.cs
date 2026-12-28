using Microsoft.CodeAnalysis;

namespace RotationSolver.SourceGenerators;

public static class LocalizationKeys
{
	public const string DescriptionAttribute = "System.ComponentModel.DescriptionAttribute";
	public const string UIAttribute = "RotationSolver.Engine.Attributes.UIAttribute";
	public const string LocalizedNamesAttribute = "RotationSolver.Engine.Attributes.LocalizedNamesAttribute";
	public const string NotLocalizedAttribute = "RotationSolver.Engine.Attributes.NotLocalizedAttribute";

	private static readonly string[] ExcludedNamespaces =
	[
		"RotationSolver.Integrations.IPC",
	];

	public static void Collect(ISymbol symbol, List<KeyValuePair<string, string>> output)
	{
		if (IsExcluded(symbol))
		{
			return;
		}

		switch (symbol)
		{
			case INamedTypeSymbol { TypeKind: TypeKind.Enum } enumType:
			if (FindAttribute(enumType, LocalizedNamesAttribute) == null)
			{
				return;
			}

			foreach (var member in enumType.GetMembers())
			{
				if (member is IFieldSymbol { HasConstantValue: true } field && FindAttribute(field, NotLocalizedAttribute) == null)
				{
					output.Add(new KeyValuePair<string, string>($"{TypeKey(enumType)}.{field.Name}.Name", field.Name));
				}
			}

			return;

			case IFieldSymbol { ContainingType.TypeKind: TypeKind.Enum } enumField:
			if (FindAttribute(enumField, NotLocalizedAttribute) != null)
			{
				return;
			}

			var description = FirstStringArgument(FindAttribute(enumField, DescriptionAttribute));
			if (description == null && HasAnyDescription(enumField.ContainingType))
			{
				description = enumField.Name;
			}

			if (!string.IsNullOrEmpty(description))
			{
				output.Add(new KeyValuePair<string, string>($"{TypeKey(enumField.ContainingType)}.{enumField.Name}", description!));
			}

			return;

			case IFieldSymbol or IPropertySymbol:
			var ui = FindAttribute(symbol, UIAttribute);
			if (ui == null || symbol.ContainingType == null || FindAttribute(symbol, NotLocalizedAttribute) != null)
			{
				return;
			}

			var propertyName = symbol is IFieldSymbol ? symbol.Name.ToPascalCase() : symbol.Name;
			var prefix = $"{TypeKey(symbol.ContainingType)}.{propertyName}";

			var name = FirstStringArgument(ui);
			if (!string.IsNullOrEmpty(name))
			{
				output.Add(new KeyValuePair<string, string>(prefix + ".Name", name!));
			}

			foreach (var argument in ui.NamedArguments)
			{
				if (argument.Key == "Description" && argument.Value.Value is string text && text.Length > 0)
				{
					output.Add(new KeyValuePair<string, string>(prefix + ".Description", text));
				}
			}

			return;
		}
	}

	public static List<KeyValuePair<string, string>> CollectAll(Compilation compilation)
	{
		List<KeyValuePair<string, string>> output = [];
		Visit(compilation.Assembly.GlobalNamespace, output);
		return output;
	}

	public static SortedDictionary<string, string> Merge(IEnumerable<KeyValuePair<string, string>> entries, List<string> conflicts)
	{
		var result = new SortedDictionary<string, string>(StringComparer.Ordinal);
		foreach (var entry in entries)
		{
			if (result.TryGetValue(entry.Key, out var existing))
			{
				if (existing != entry.Value && !conflicts.Contains(entry.Key))
				{
					conflicts.Add(entry.Key);
				}

				continue;
			}

			result[entry.Key] = entry.Value;
		}

		return result;
	}

	public static string TypeKey(INamedTypeSymbol type)
		=> type.ContainingType == null ? type.Name : TypeKey(type.ContainingType) + "." + type.Name;

	private static void Visit(INamespaceOrTypeSymbol container, List<KeyValuePair<string, string>> output)
	{
		foreach (var member in container.GetMembers())
		{
			switch (member)
			{
				case INamespaceSymbol ns:
				Visit(ns, output);
				break;

				case INamedTypeSymbol type:
				Collect(type, output);
				Visit(type, output);
				break;

				default:
				Collect(member, output);
				break;
			}
		}
	}

	private static bool IsExcluded(ISymbol symbol)
	{
		var ns = symbol.ContainingNamespace?.ToDisplayString();
		if (string.IsNullOrEmpty(ns))
		{
			return false;
		}

		foreach (var excluded in ExcludedNamespaces)
		{
			if (ns == excluded || ns!.StartsWith(excluded + ".", StringComparison.Ordinal))
			{
				return true;
			}
		}

		return false;
	}

	private static bool HasAnyDescription(INamedTypeSymbol enumType)
	{
		foreach (var member in enumType.GetMembers())
		{
			if (member is IFieldSymbol { HasConstantValue: true } field && FindAttribute(field, DescriptionAttribute) != null)
			{
				return true;
			}
		}

		return false;
	}

	private static AttributeData? FindAttribute(ISymbol symbol, string fullName)
	{
		foreach (var attribute in symbol.GetAttributes())
		{
			if (attribute.AttributeClass?.ToDisplayString() == fullName)
			{
				return attribute;
			}
		}

		return null;
	}

	private static string? FirstStringArgument(AttributeData? attribute)
		=> attribute is { ConstructorArguments.Length: > 0 } && attribute.ConstructorArguments[0].Value is string text
			? text
			: null;
}
