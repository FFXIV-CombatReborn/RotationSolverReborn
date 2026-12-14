#:project ../RotationSolver.SourceGenerators/RotationSolver.SourceGenerators.csproj
#:package Microsoft.CodeAnalysis.CSharp@5.0.0

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using RotationSolver.SourceGenerators;
using System.Text;

var root = FindSolutionRoot(Environment.CurrentDirectory);
if (root == null)
{
	Console.Error.WriteLine("Run this from inside the RotationSolverReborn folder.");
	return 1;
}

var projectDir = Path.Combine(root, "RotationSolver");
var objDir = Path.Combine(projectDir, "obj");
var globalUsings = Directory.Exists(objDir)
	? Directory.EnumerateFiles(objDir, "RotationSolver.GlobalUsings.g.cs", SearchOption.AllDirectories)
		.OrderByDescending(File.GetLastWriteTimeUtc)
		.FirstOrDefault()
	: null;
if (globalUsings == null)
{
	Console.Error.WriteLine("Build RotationSolver once first, so its global usings file exists.");
	return 1;
}

var parseOptions = new CSharpParseOptions(LanguageVersion.Preview);
var sources = Directory.EnumerateFiles(projectDir, "*.cs", SearchOption.AllDirectories)
	.Where(path => !IsBuildOutput(projectDir, path))
	.Append(globalUsings)
	.Select(path => CSharpSyntaxTree.ParseText(File.ReadAllText(path), parseOptions, path));

var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
	.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries)
	.Select(path => MetadataReference.CreateFromFile(path));

var compilation = CSharpCompilation.Create(
	"RotationSolver",
	sources,
	references,
	new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

List<string> conflicts = [];
var entries = LocalizationKeys.Merge(LocalizationKeys.CollectAll(compilation), conflicts);

foreach (var key in conflicts)
{
	Console.Error.WriteLine($"Warning: '{key}' has different English text in more than one place.");
}

var outputPath = Path.Combine(root, "Localization", "en.json");
File.WriteAllText(outputPath, FlatJson.Write(entries), new UTF8Encoding(false));
Console.WriteLine($"Wrote {entries.Count} strings to {outputPath}");
return 0;

static string? FindSolutionRoot(string start)
{
	for (var dir = new DirectoryInfo(start); dir != null; dir = dir.Parent)
	{
		if (File.Exists(Path.Combine(dir.FullName, "RotationSolver.sln")))
		{
			return dir.FullName;
		}
	}

	return null;
}

static bool IsBuildOutput(string projectDir, string path)
{
	var relative = Path.GetRelativePath(projectDir, path);
	var first = relative.Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)[0];
	return first is "obj" or "bin";
}
