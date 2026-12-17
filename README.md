# Syncfusion WPF FolderBrowser on x64

The standalone sample reproduced a `System.AccessViolationException` on the first
click of **Choose folder...** with both tested versions of `Syncfusion.Tools.WPF`.
The project now references **36.1.28**. It does not export or write files.

## Confirmed results

Both runs used the same WPF application on Windows 11, .NET Framework 4.8,
Release x64. Only the NuGet package version changed.

| Syncfusion.Tools.WPF | Assembly file version | Result |
| --- | --- | --- |
| 36.1.28 | 36.1470.28.0 | Crashed on the first click |
| 35.2.17 | 35.2462.17.0 | Crashed on the first click |

Windows Event Viewer recorded the same exception code (`0xc0000005`), faulting
module (`windows.storage.dll` 10.0.26100.10248) and fault offset (`0xec748`)
in both runs. The relevant stack frames also matched the original WPF host.

## Run

1. On 64-bit Windows, open `FolderBrowserRepro.sln` in Visual Studio 2022 (17.8 or later)
   with the .NET desktop development workload and .NET Framework 4.8 targeting pack.
2. Restore NuGet packages and start the sample with F5. The title should say **64-bit**.
3. Click **Choose folder...**. On the test machine, no further interaction was needed.

**Expected:** The selected path or a cancellation message appears in the window,
and the application remains usable.

**Observed:** The process terminated while the dialog was handling a selection
change, before `ShowDialog` returned. Results may vary on other machines.

## Common stack frames

```text
System.AccessViolationException
   at Syncfusion.Windows.Tools.Controls.Interop+Shell32.SHGetPathFromIDList(IntPtr, System.Text.StringBuilder)
   at Syncfusion.Windows.Tools.Controls.FolderBrowser.OnSelectedChanged(IntPtr, Int32)
   at Syncfusion.Windows.Tools.Controls.FolderBrowser.BrowseCallbackProc(IntPtr, UInt32, Int32, Int32)
   at Syncfusion.Windows.Tools.Controls.Interop+Shell32.SHBrowseForFolder(BROWSEINFO ByRef)
   at Syncfusion.Windows.Tools.Controls.FolderBrowser.RunDialog(IntPtr)
   at Microsoft.Win32.CommonDialog.ShowDialog(System.Windows.Window)
```

The project targets .NET Framework 4.8 and explicitly sets `PlatformTarget` to
`x64` in both Debug and Release. No Syncfusion license key is included.
