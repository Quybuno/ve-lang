using System;
using System.IO;
using System.Linq;
using Godot;
using VeLang.Core;
using VeLang.Data;
using VeLang.Persistence;

namespace VeLang.Game;

/// <summary>
/// Gửi làng và quà qua lại với bạn bằng tệp: hỏi chỗ ghi, hỏi tệp cần mở, rồi báo kết quả. Kéo tệp thả vào cửa sổ game cũng mở được.
/// Đang hỏi thì giờ trong game dừng.
/// </summary>
public partial class FriendFiles : Node
{
    /// <summary>Các ký tự Windows không cho đặt trong tên tệp.</summary>
    private const string NotInFileNames = "<>:\"/\\|?*";

    private GameData _data = null!;
    private DisplayData _display = null!;
    private Action<string> _tell = null!;
    private Action<OpenedFile> _onOpened = null!;
    private FileDialog? _dialog;

    public bool Asking => _dialog != null;

    /// <param name="tell">Hiện một lời báo.</param>
    /// <param name="onOpened">Tệp vừa mở đã kiểm xong và dùng được.</param>
    public void Setup(GameData data, DisplayData display, Action<string> tell, Action<OpenedFile> onOpened)
    {
        (_data, _display, _tell, _onOpened) = (data, display, tell, onOpened);
        GetWindow().FilesDropped += OnDropped;
    }

    // Cửa sổ sống lâu hơn cảnh này: sang thăm làng khác là nạp lại cảnh.
    public override void _ExitTree() => GetWindow().FilesDropped -= OnDropped;

    public void AskWhatToOpen() => Ask(FileDialog.FileModeEnum.OpenFile, "", Open);

    /// <param name="name">Khóa của tên tệp gợi ý, có chỗ cho tên người chơi.</param>
    /// <param name="write">Ghi tệp ra đường dẫn này. Lỗi ổ đĩa thì báo ở đây, không cần lo.</param>
    /// <param name="done">Lời báo khi ghi xong.</param>
    public void AskWhereToSave(string name, string owner, Action<string> write, Func<string> done) =>
        Ask(FileDialog.FileModeEnum.SaveFile, $"{FileName(_display.Text(name, ("ten", owner)))}.{VillageFile.Extension}", path =>
        {
            if (!path.EndsWith("." + VillageFile.Extension, StringComparison.OrdinalIgnoreCase)) path += "." + VillageFile.Extension;
            if (Try(() => write(path))) _tell(done());
        });

    public void Open(string path)
    {
        OpenedFile? file = null;
        if (Try(() => file = VillageFile.Open(path, _data))) _onOpened(file!);
    }

    private void OnDropped(string[] files)
    {
        if (!Asking && files.Length > 0) Open(files[0]);
    }

    private bool Try(Action action)
    {
        try
        {
            action();
            return true;
        }
        catch (DamagedSaveException e)
        {
            GD.PrintErr(e.InnerException?.Message);
            _tell(_display.Chu["tin.tep_hong"]);
        }
        catch (OldVillageException)
        {
            _tell(_display.Chu["tin.tep_cu"]);
        }
        catch (NewerSaveException)
        {
            _tell(_display.Chu["tin.tep_moi_hon"]);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            GD.PrintErr(e.Message);
            _tell(_display.Chu["tin.tep_loi"]);
        }
        return false;
    }

    private void Ask(FileDialog.FileModeEnum mode, string name, Action<string> onPicked)
    {
        _dialog = new FileDialog
        {
            UseNativeDialog = true, Access = FileDialog.AccessEnum.Filesystem, FileMode = mode, CurrentFile = name,
            CurrentDir = OS.GetSystemDir(OS.SystemDir.Documents), Filters = [$"*.{VillageFile.Extension};{_display.Chu["tham.loai_tep"]}"],
        };
        _dialog.FileSelected += path =>
        {
            Close();
            onPicked(path);
        };
        _dialog.Canceled += Close;
        AddChild(_dialog);
        _dialog.PopupCentered(new Vector2I(1200, 800));
    }

    private void Close()
    {
        _dialog?.QueueFree();
        _dialog = null;
    }

    private static string FileName(string text) => string.Concat(text.Where(c => !NotInFileNames.Contains(c))).Trim(' ', '.');
}
