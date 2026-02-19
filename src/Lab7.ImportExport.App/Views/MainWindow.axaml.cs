using Avalonia.Controls;
using Avalonia.Platform.Storage;
using System.Threading.Tasks;
using System.Linq;

namespace Lab7.ImportExport.App.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    public async Task<string?> OpenFilePickerAsync()
    {
        var files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Select Text File",
            AllowMultiple = false,
            FileTypeFilter = new[] { FilePickerFileTypes.TextPlain }
        });

        return files.Count >= 1 ? files[0].Path.LocalPath : null;
    }
    
    public async Task<string?> SaveFilePickerAsync()
    {
        var file = await StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = "Export Data As...",
            DefaultExtension = ".txt",
            FileTypeChoices = new[] { FilePickerFileTypes.TextPlain }
        });

        return file?.Path.LocalPath;
    }
}