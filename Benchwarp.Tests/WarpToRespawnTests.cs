using Benchwarp.Doors;
using Benchwarp.Doors.Obstacles;

namespace Benchwarp.Tests;

public sealed class WarpToRespawnTests
{
    [Fact]
    public void ClearsBenchStateAndLoadsOnSuccessfulSave()
    {
        TestGameManager gm = new();
        TestPlayerData player = new() { AtBench = true };
        TestModEvents events = new();
        using IDisposable _ = ChangeSceneDependencies.Override(new TestDependencies(gm, player, events));

        ChangeScene.WarpToRespawn();

        Assert.False(player.AtBench, "Warp should reset PlayerData.atBench.");
        Assert.True(events.BenchwarpInvoked, "Warp should invoke OnBenchwarp.");
        Assert.SequenceEqual(new[] { "SaveGame", "LoadGameFromUI", "PauseGameToggle(false)" }, gm.Invocations);
        Assert.Equal(gm.ProfileID, gm.LoadedProfileID);
        Assert.Equal(false, gm.LastPauseArgument);
    }

    [Fact]
    public void DoesNotLoadGameWhenSaveFails()
    {
        TestGameManager gm = new() { SaveResult = false };
        TestPlayerData player = new();
        TestModEvents events = new();
        using IDisposable _ = ChangeSceneDependencies.Override(new TestDependencies(gm, player, events));

        ChangeScene.WarpToRespawn();

        Assert.SequenceEqual(new[] { "SaveGame", "PauseGameToggle(false)" }, gm.Invocations);
        Assert.False(gm.LoadedProfileID.HasValue, "LoadGameFromUI should not be called when save fails.");
    }

    private sealed class TestDependencies(TestGameManager gm, TestPlayerData player, TestModEvents events) : IChangeSceneDependencies
    {
        public IGameManagerAdapter? GameManager => gm;
        public IPlayerDataAdapter PlayerData => player;
        public IModEventAdapter Events => events;
    }

    private sealed class TestGameManager : IGameManagerAdapter
    {
        private readonly List<string> invocations = new();

        public IReadOnlyList<string> Invocations => invocations;
        public bool SaveResult { get; set; } = true;
        public int ProfileID { get; set; } = 7;
        public int? LoadedProfileID { get; private set; }
        public bool? LastPauseArgument { get; private set; }

        public void SaveGame(Action<bool> callback)
        {
            invocations.Add("SaveGame");
            callback(SaveResult);
        }

        public void LoadGameFromUI(int profileID)
        {
            invocations.Add("LoadGameFromUI");
            LoadedProfileID = profileID;
        }

        public void PauseGameToggle(bool pause)
        {
            invocations.Add($"PauseGameToggle({pause.ToString().ToLowerInvariant()})");
            LastPauseArgument = pause;
        }
    }

    private sealed class TestPlayerData : IPlayerDataAdapter
    {
        public bool AtBench { get; set; }
    }

    private sealed class TestModEvents : IModEventAdapter
    {
        public bool BenchwarpInvoked { get; private set; }

        public void InvokeOnBenchwarp() => BenchwarpInvoked = true;

        public void InvokeOnDoorwarp(RoomData room, Doors.DoorData gate) => throw new NotImplementedException();

        public IObstacleHandler DoorwarpObstacleHandler => throw new NotImplementedException();
    }
}
