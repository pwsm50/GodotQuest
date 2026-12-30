namespace CampCheck;

/// <summary>
/// Whether this is the game from the project folder. Only that one has the private world, servers by address, the checks and the benchmark
/// (Paul's choice). In the setup that players get, the common login is the only way in. It is a constant, so that build does not even
/// contain what stands behind it. docs/reference/packaging.md.
/// </summary>
internal static class ProjectCopy
{
#if TOOLS
    internal const bool Is = true;
#else
    internal const bool Is = false;
#endif
}
