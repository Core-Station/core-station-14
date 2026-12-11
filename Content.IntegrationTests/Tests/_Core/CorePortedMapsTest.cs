using Robust.Shared.Utility;

namespace Content.IntegrationTests.Tests._Core;

/// <summary>
/// Loads the maps ported from the old Core build (RedShooter city and the Core debug maps).
/// </summary>
[TestFixture]
public sealed class CorePortedMapsTest : PostMapInitTestBase
{
    private static readonly string[] Maps =
    {
        "/Maps/_RedShooter/gm_bigcity2.yml",
        "/Maps/_Core/Test/core_dev.yml",
        "/Maps/_Core/Test/core_dev_planet.yml",
    };

    [Test, TestCaseSource(nameof(Maps))]
    public async Task CorePortedMapLoadable(string map) => await RunNonGameMapsLoadableTest(new ResPath(map));
}
