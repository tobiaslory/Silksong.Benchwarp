using System;
using Benchwarp.Doors;
using Benchwarp.Doors.Obstacles;
using Benchwarp.Events;

namespace Benchwarp;

internal static class ChangeSceneDependencies
{
    private static IChangeSceneDependencies current = new RuntimeChangeSceneDependencies();

    public static IChangeSceneDependencies Current
    {
        get => current;
        set => current = value ?? throw new ArgumentNullException(nameof(value));
    }

    public static IDisposable Override(IChangeSceneDependencies dependencies) => new DependencyScope(dependencies);

    private sealed class DependencyScope : IDisposable
    {
        private readonly IChangeSceneDependencies previous;
        private bool disposed;

        public DependencyScope(IChangeSceneDependencies dependencies)
        {
            previous = current;
            current = dependencies ?? throw new ArgumentNullException(nameof(dependencies));
        }

        public void Dispose()
        {
            if (disposed) return;
            disposed = true;
            current = previous;
        }
    }

    private sealed class RuntimeChangeSceneDependencies : IChangeSceneDependencies
    {
        public IGameManagerAdapter? GameManager => global::GameManager.instance is GameManager gm ? new RuntimeGameManagerAdapter(gm) : null;

        public IPlayerDataAdapter PlayerData =>
            global::PlayerData.instance is PlayerData player
                ? new RuntimePlayerDataAdapter(player)
                : throw new NullReferenceException("PlayerData.instance is null");

        public IModEventAdapter Events { get; } = new RuntimeModEventAdapter();
    }

    private sealed class RuntimeGameManagerAdapter(GameManager gm) : IGameManagerAdapter
    {
        public int ProfileID => gm.profileID;

        public void LoadGameFromUI(int profileID) => gm.LoadGameFromUI(profileID);

        public void PauseGameToggle(bool pause) => gm.PauseGameToggle(pause);

        public void SaveGame(Action<bool> callback) => gm.SaveGame(callback);
    }

    private sealed class RuntimePlayerDataAdapter(PlayerData player) : IPlayerDataAdapter
    {
        public bool AtBench
        {
            get => player.atBench;
            set => player.atBench = value;
        }
    }

    private sealed class RuntimeModEventAdapter : IModEventAdapter
    {
        public void InvokeOnBenchwarp() => ModEvents.InvokeOnBenchwarp();

        public void InvokeOnDoorwarp(RoomData room, Doors.DoorData gate) => ModEvents.InvokeOnDoorwarp(room, gate);

        public IObstacleHandler DoorwarpObstacleHandler => ModEvents.DoorwarpObstacleHandler;
    }
}

internal interface IChangeSceneDependencies
{
    IGameManagerAdapter? GameManager { get; }
    IPlayerDataAdapter PlayerData { get; }
    IModEventAdapter Events { get; }
}

internal interface IGameManagerAdapter
{
    int ProfileID { get; }
    void SaveGame(Action<bool> callback);
    void LoadGameFromUI(int profileID);
    void PauseGameToggle(bool pause);
}

internal interface IPlayerDataAdapter
{
    bool AtBench { get; set; }
}

internal interface IModEventAdapter
{
    void InvokeOnBenchwarp();
    void InvokeOnDoorwarp(RoomData room, Doors.DoorData gate);
    IObstacleHandler DoorwarpObstacleHandler { get; }
}
