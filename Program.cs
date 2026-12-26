#region

using System.Management;
using AutoDisplaySwitch.ASUS;

#endregion

DisplayManager manager = new();

if (manager.IsReady)
{
    Console.WriteLine("Ready");
    RegisterWatchers();
}
else
{
    Console.WriteLine("Not Ready");
    Environment.Exit(1);
}
Thread.Sleep(Timeout.Infinite);
return;

void LightroomStart()
{
    Console.WriteLine("Lightroom started, setting P3 ProArt preset");
    var success = manager.SetMonitorsProArtPreset(DisplayManager.ProArtPreset.P3);
    if (!success) Console.WriteLine("Failed to set P3 ProArt preset");
}

void LightroomStop()
{
    Console.WriteLine("Lightroom stopped, resetting ProArt preset");
    var success = manager.SetMonitorsProArtPreset(manager.CurrentPreset);
    if (!success) Console.WriteLine("Failed to set original ProArt preset");
}

void RegisterWatchers()
{
    //__InstanceCreationEvent//__InstanceDeletionEvent don't require admin rights
    const string startQuery =
        $" SELECT * FROM __InstanceCreationEvent WITHIN 3 WHERE TargetInstance ISA 'Win32_Process' AND TargetInstance.Name = 'Lightroom.exe'";
    const string stopQuery =
        $"SELECT * FROM __InstanceDeletionEvent WITHIN 3 WHERE TargetInstance ISA 'Win32_Process' AND TargetInstance.Name = 'Lightroom.exe'";

#pragma warning disable CA1416
    var startWatcher = new ManagementEventWatcher(new WqlEventQuery(startQuery));
    var stopWatcher = new ManagementEventWatcher(new WqlEventQuery(stopQuery));

    startWatcher.EventArrived += (_, _) => { LightroomStart(); };

    stopWatcher.EventArrived += (_, _) => { LightroomStop(); };

    startWatcher.Start();
    stopWatcher.Start();
#pragma warning restore CA1416

    Console.WriteLine("Watchers started");
}