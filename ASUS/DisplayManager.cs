#region

using System.Diagnostics;

#endregion

namespace AutoDisplaySwitch.ASUS;

// https://github.com/ASUS-Display/asus-display-control/blob/main/docs/CLI_REFERENCE.md
// Terrible quick thing for my use case, don't complain :)
public class DisplayManager
{
    public enum ProArtPreset
    {
        Native,
        sRGB,
        AdobeRGB,
        Rec2020,
        P3,
        DICOM,
        Rec709
    }

    public readonly bool IsReady;

    public ProArtPreset CurrentPreset;

    public DisplayManager()
    {
        var values = Environment.GetEnvironmentVariable("PATH");

        //Check if ASUS dwc.exe is available
        if (values != null)
            if (!values.Split(Path.PathSeparator).Select(path => Path.Combine(path, "dwc.exe")).Any(File.Exists))
            {
                IsReady = false;
                return;
            }

        var startInfo = new ProcessStartInfo
        {
            WindowStyle = ProcessWindowStyle.Hidden,
            FileName = "dwc.exe",
            Arguments = "-v",
            CreateNoWindow = true,
            UseShellExecute = false,
            WorkingDirectory = Directory.GetCurrentDirectory()
        };

        var process = new Process();
        process.StartInfo = startInfo;
        process.Start();
        process.WaitForExit();

        if (!process.HasExited) return;
        IsReady = true;

        var infoPreset = new ProcessStartInfo
        {
            WindowStyle = ProcessWindowStyle.Hidden,
            FileName = "dwc.exe",
            Arguments = "get ProArtPreset",
            CreateNoWindow = true,
            UseShellExecute = false,
            WorkingDirectory = Directory.GetCurrentDirectory(),
            RedirectStandardError = true,
            RedirectStandardOutput = true,
            RedirectStandardInput = true
        };

        var presetProcess = Process.Start(infoPreset);
        presetProcess?.WaitForExit();

        var output = presetProcess?.StandardOutput.ReadToEnd();
        //Monitor 1: 1
        var currPreset = output?.Split(" ")[2];
        
        if (currPreset != null)
            CurrentPreset = (ProArtPreset)int.Parse(currPreset);
        else
            CurrentPreset = ProArtPreset.Native;
        
        Console.WriteLine(CurrentPreset);
    }

    public bool SetMonitorsProArtPreset(ProArtPreset preset)
    {
        if (!IsReady) return false;

        ProcessStartInfo startInfo = new()
        {
            FileName = "dwc.exe",
            Arguments = "set ProArtPreset " + (int)preset,
            CreateNoWindow = true,
            UseShellExecute = false,
            WorkingDirectory = Directory.GetCurrentDirectory(),
            RedirectStandardError = true,
            RedirectStandardOutput = true,
            RedirectStandardInput = true
        };

        var process = Process.Start(startInfo);
        process?.WaitForExit();

        var output = process?.StandardOutput.ReadToEnd();

        /*Success looks like:
             Setting ProArtPreset to 1 on all monitors:
                Monitor 1: Success
         */

        return output != null && output.Contains("Monitor") && output.Contains("Success");
    }
}