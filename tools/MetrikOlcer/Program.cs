using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeMetrics;
using Microsoft.CodeAnalysis.MSBuild;

// Kullanım: dotnet run --project tools/MetrikOlcer -- <proje.csproj> [ad alanı filtresi]
// Çıktı Markdown tablosudur. Değerleri Microsoft'un kod metrikleri kütüphanesi hesaplar.

if (args.Length == 0)
{
    Console.Error.WriteLine("Kullanım: MetrikOlcer <proje.csproj> [ad alanı filtresi]");
    return 1;
}

var filtre = args.Length > 1 ? args[1] : "";

using var calismaAlani = MSBuildWorkspace.Create();
var proje = await calismaAlani.OpenProjectAsync(args[0]);
var derleme = await proje.GetCompilationAsync()
    ?? throw new InvalidOperationException("Proje derlenemedi.");

var hata = derleme.GetDiagnostics().FirstOrDefault(d => d.Severity == DiagnosticSeverity.Error);
if (hata is not null)
{
    Console.Error.WriteLine($"Derleme hatası, ölçüm yapılmadı: {hata}");
    return 1;
}

var tipler = Tipler(await CodeAnalysisMetricData.ComputeAsync(new CodeMetricsAnalysisContext(derleme, CancellationToken.None)))
    .Where(t => t.Symbol.ToDisplayString().Contains(filtre))
    .OrderBy(t => t.Symbol.ToDisplayString())
    .ToList();

Console.WriteLine("| Tür | MI | CC | En yüksek metot CC | DIT | Bağlaşım | Kaynak satırı |");
Console.WriteLine("|---|---|---|---|---|---|---|");
foreach (var tip in tipler)
    Console.WriteLine(
        $"| `{tip.Symbol.Name}` | {tip.MaintainabilityIndex} | {tip.CyclomaticComplexity} | {EnYuksekMetotCc(tip)} " +
        $"| {tip.DepthOfInheritance} | {tip.CoupledNamedTypes.Count} | {tip.SourceLines} |");

Console.WriteLine(
    $"| **Toplam ({tipler.Count} tür)** | | {tipler.Sum(t => t.CyclomaticComplexity)} " +
    $"| {tipler.Select(EnYuksekMetotCc).DefaultIfEmpty().Max()} | | | {tipler.Sum(t => t.SourceLines)} |");
return 0;

static IEnumerable<CodeAnalysisMetricData> Tipler(CodeAnalysisMetricData dugum) =>
    dugum.Children.SelectMany(Tipler).Concat(dugum.Symbol is INamedTypeSymbol ? [dugum] : []);

static int EnYuksekMetotCc(CodeAnalysisMetricData tip) =>
    tip.Children
        .Where(c => c.Symbol is IMethodSymbol or IPropertySymbol)
        .Select(c => c.CyclomaticComplexity)
        .DefaultIfEmpty()
        .Max();
