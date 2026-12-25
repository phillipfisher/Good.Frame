using Good.Family.Client;
using Good.Family.Client.Views;
using Good.Family.Core;
using Good.Family.Storage;
using Microsoft.Extensions.DependencyInjection;

namespace Good.Frame.Tests;

/// <summary>Compile-time and runtime contract with the packaged Good.Family.Client.</summary>
public class RegistrationTests
{
    [Fact]
    public void Family_client_is_always_registered_and_uses_the_game_as_its_host()
    {
        var builder = MauiApp.CreateBuilder(useDefaults: false).UseGoodFrame<Game>("game-a");
        builder.Services.AddSingleton<IFamilyStoreLocator, Locator>();
        using var services = builder.Services.BuildServiceProvider();
        Assert.Same(services.GetRequiredService<Game>(), services.GetRequiredService<IGameProfileHost>());
        Assert.Contains(builder.Services, d => d.ServiceType == typeof(FamilyClient));
        Assert.Contains(builder.Services, d => d.ServiceType == typeof(GoodFrameShell));
        Assert.Contains(builder.Services, d => d.ServiceType == typeof(FamilyDeleteGuard)); // Games inject it before every delete.
    }

    [Theory]
    [InlineData("Good Pixel")]
    [InlineData("com.phillipfisher.goodpixel")]
    [InlineData("")]
    public void Game_id_must_be_a_catalog_style_id(string id) =>
        Assert.Throws<ArgumentException>(() => MauiApp.CreateBuilder(useDefaults: false).UseGoodFrame<Game>(id));

    [Fact]
    public async Task Packaged_client_runs_a_session_against_the_shared_store()
    {
        var ct = TestContext.Current.CancellationToken;
        var dir = Directory.CreateTempSubdirectory("goodframe").FullName;
        try
        {
            var game = new Game();
            await using (var client = new FamilyClient(new FamilyClientOptions("game-a", Path.Combine(dir, "state.json")), new Locator(dir), game, new DirectDispatcher()))
            {
                await client.InitializeAsync(ct);
                Assert.Equal(FamilyClientState.Playing, client.State);
                Assert.Equal(client.CurrentProfile!.Id, game.Loaded);
                Assert.Equal(DeleteOutcome.Allowed, (await client.RequestDeleteAsync(ct)).Outcome);
                Assert.True(await client.SwitchPlayerAsync(ct));
                Assert.Null(game.Loaded);
            }
        }
        finally
        {
            Directory.Delete(dir, true);
        }
    }

    private sealed class Locator(string dir) : IFamilyStoreLocator
    {
        public Locator()
            : this(Path.GetTempPath())
        {
        }

        public event EventHandler? Changed
        {
            add { }
            remove { }
        }

        public Task<IFamilyClientStore?> LocateAsync(CancellationToken cancellationToken) =>
            Task.FromResult<IFamilyClientStore?>(new SqliteFamilyStore(Path.Combine(dir, "family.db")));
    }

    private sealed class Game : IGoodGame
    {
        public Guid? Loaded { get; private set; }

        public Page CreateMainPage(ProfileSummary player) => new ContentPage();

        public Task<GameProfileInfo> GetInfoAsync(Guid profileId, CancellationToken cancellationToken) => Task.FromResult(new GameProfileInfo());

        public Task LoadAsync(ProfileSummary profile, CancellationToken cancellationToken)
        {
            Loaded = profile.Id;
            return Task.CompletedTask;
        }

        public Task SaveAsync(Guid profileId, CancellationToken cancellationToken) => Task.CompletedTask;

        public Task SaveAndCloseAsync(Guid profileId, SessionEndReason reason, CancellationToken cancellationToken)
        {
            Loaded = null;
            return Task.CompletedTask;
        }

        public Task<MigrationResult> MigrateAsync(MigrationRequest request, CancellationToken cancellationToken) => Task.FromResult(MigrationResult.Completed);
    }
}
