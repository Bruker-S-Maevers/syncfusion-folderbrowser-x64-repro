using System;
using System.Windows;
using System.Windows.Controls;
using Syncfusion.Windows.Tools.Controls;

namespace FolderBrowserRepro;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        var app = new Application();
        var browse = new Button
        {
            Content = "Choose folder...",
            HorizontalAlignment = HorizontalAlignment.Left,
            Padding = new Thickness(14, 6, 14, 6)
        };
        var status = new TextBlock
        {
            Text = "No folder selected.",
            Margin = new Thickness(0, 12, 0, 0),
            TextWrapping = TextWrapping.Wrap
        };
        var window = new Window
        {
            Title = $"Syncfusion FolderBrowser ({IntPtr.Size * 8}-bit)",
            Width = 460,
            SizeToContent = SizeToContent.Height,
            WindowStartupLocation = WindowStartupLocation.CenterScreen,
            Content = new StackPanel { Margin = new Thickness(20), Children = { browse, status } }
        };

        browse.Click += (_, _) =>
        {
            var dialog = new FolderBrowser
            {
                DialogTitle = "Choose a folder",
                DescriptionText = "Select a destination folder.",
                RestrictToFilesystem = true,
                ShowNewFolderButton = true
            };
            status.Text = dialog.ShowDialog(window) == true
                ? dialog.SelectedDirectory
                : "Selection cancelled.";
        };

        app.Run(window);
    }
}
