using DocAnalyzer.Core.Diagnostics;

namespace DocAnalyzer.Gui;

/// <summary>
/// Belge Tarama eskiden WebAutomater uygulamasının bir sekmesiydi ve ayarlarını onun klasöründe tutuyordu.
/// DocAnalyzer ilk açılışta (kendi ayar dosyası henüz yoksa) bu dosyaları kendi klasörüne kopyalar; eski dosyalara dokunmaz.
/// </summary>
public static class LegacySettings
{
    private static readonly string[] Files = ["belge-tarama.json", "analiz-sonuclari.json"];

    public static void Migrate()
    {
        var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        var oldFolder = Path.Combine(appData, "WebAutomater");
        var newFolder = Path.Combine(appData, "DocAnalyzer");
        // Ayar dosyası varsa taşıma daha önce yapılmış ya da uygulama zaten kullanılmış demektir.
        if (File.Exists(Path.Combine(newFolder, Files[0])) || !File.Exists(Path.Combine(oldFolder, Files[0])))
            return;
        try
        {
            Directory.CreateDirectory(newFolder);
            foreach (var name in Files)
            {
                var source = Path.Combine(oldFolder, name);
                var target = Path.Combine(newFolder, name);
                if (File.Exists(source) && !File.Exists(target))
                    File.Copy(source, target);
            }

            AppLog.Info("Uygulama", $"WebAutomater'daki Belge Tarama ayarları ve analiz sonuçları kopyalandı: {oldFolder} → {newFolder}");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            AppLog.Warning("Uygulama", "Eski WebAutomater ayarları kopyalanamadı; varsayılanlarla devam ediliyor.", ex);
        }
    }
}
