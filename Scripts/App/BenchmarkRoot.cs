namespace CampCheck;

/// <summary>Direct benchmark scene: always runs the fixed heavy scene, then writes and prints the report.</summary>
public partial class BenchmarkRoot : CampCheckApp
{
    protected override bool BenchmarkDefault => true;
}
