# Syncfusion WPF FolderBrowser on x64

Minimal Windows sample for reporting an intermittent `System.AccessViolationException`
during folder selection with `Syncfusion.Tools.WPF` 35.2.17. The sample opens the
dialog from a WPF button and displays the result. It does not export or write files.

## Run

1. On 64-bit Windows, open `FolderBrowserRepro.sln` in Visual Studio 2022 (17.8 or later)
   with the .NET desktop development workload and .NET Framework 4.8 targeting pack.
2. Restore NuGet packages and start the sample with F5. The title should say **64-bit**.
3. Click **Choose folder...**, navigate between folders and select a directory.
4. Reopen the dialog and try cancelling the selection.

**Expected:** The selected path or a cancellation message appears in the window,
and the application remains usable.

**Reported behavior:** In the original x64 WPF host on Windows 11, the process
terminated while the dialog was handling a selection change, before `ShowDialog`
returned. The failure may not occur on every machine or every invocation.

## Relevant stack from the original host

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
