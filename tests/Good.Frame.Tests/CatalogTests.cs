using System.Text.Json;
using Good.Family.Core;

namespace Good.Frame.Tests;

public class CatalogTests
{
    private static readonly string Folder = Path.Combine(AppContext.BaseDirectory, "catalog");

    private static GameCatalog Load() => CatalogParser.Parse(File.ReadAllBytes(Path.Combine(Folder, "games.json")));

    [Fact]
    public void Catalog_passes_the_validation_that_Good_Family_applies() => Assert.NotEmpty(Load().Games);

    [Fact]
    public void Published_ids_are_never_removed_or_renamed()
    {
        // Adding a game means adding its ID here too. Retiring one means changing its status, never its ID.
        var permanent = File.ReadAllLines(Path.Combine(Folder, "permanent-ids.txt")).Where(l => l.Length > 0);
        Assert.Equal(permanent.Order(StringComparer.Ordinal), Load().Games.Select(g => g.Id).Order(StringComparer.Ordinal));
    }

    [Fact]
    public void Only_good_pixel_is_released() =>
        Assert.Equal(["good-pixel"], Load().Games.Where(g => g.Status == GameStatus.Released).Select(g => g.Id));

    [Fact]
    public void Snapshot_bundled_in_the_family_package_is_not_newer_than_the_source()
    {
        var bundled = CatalogParser.Bundled();
        Assert.InRange(bundled.Revision, 3, Load().Revision);
        Assert.Contains(bundled.Games, game => game is { Id: "good-puzzles", Status: GameStatus.Planned, Description: "Sliding picture and numbered puzzles, and traditional jigsaw puzzles." });
        Assert.Contains(Load().Games, game => game is { Id: "good-puzzles", Status: GameStatus.Planned, Description: "Sliding picture and numbered puzzles, and traditional jigsaw puzzles." });
        Assert.Contains(bundled.Games, game => game is { Id: "good-draw", Status: GameStatus.Planned });
    }

    [Fact]
    public void Schema_and_parser_agree_on_the_essentials()
    {
        using var schema = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(Folder, "games.schema.json")));
        var root = schema.RootElement.GetProperty("properties");
        var game = root.GetProperty("games").GetProperty("items").GetProperty("properties");
        Assert.Equal(CatalogParser.SupportedVersion, root.GetProperty("schemaVersion").GetProperty("const").GetInt32());
        Assert.Equal(GameIds.MaxLength, game.GetProperty("id").GetProperty("maxLength").GetInt32());
        Assert.Equal(["planned", "released", "retired"], game.GetProperty("status").GetProperty("enum").EnumerateArray().Select(e => e.GetString()).Order(StringComparer.Ordinal));
    }

    [Theory]
    [InlineData("token")]
    [InlineData("password")]
    [InlineData("@")]
    public void Catalog_holds_no_credentials_or_personal_data(string text) =>
        Assert.DoesNotContain(text, File.ReadAllText(Path.Combine(Folder, "games.json")), StringComparison.OrdinalIgnoreCase);
}
