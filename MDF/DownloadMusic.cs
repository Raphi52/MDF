using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;

namespace MDF
{
    internal class DownloadMusic
    {
        public Action<string> OnLogMessage { get; set; }
        private readonly string ytDlpPath;

        public DownloadMusic()
        {
            // Chemin vers yt-dlp.exe (à placer dans le même dossier que votre exe)
            ytDlpPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "yt-dlp.exe");
        }

        public async Task DownloadMp3FromLinks(string filePath = "youtubelinks.txt", string outputFolder = "Downloads")
        {
            try
            {
                // Vérifier si yt-dlp existe
                if (!File.Exists(ytDlpPath))
                {
                    OnLogMessage?.Invoke($"ERREUR: yt-dlp.exe introuvable à l'emplacement : {ytDlpPath}");
                    OnLogMessage?.Invoke("Téléchargez yt-dlp depuis: https://github.com/yt-dlp/yt-dlp/releases/latest");
                    return;
                }

                // Vérifier si le fichier de liens existe
                if (!File.Exists(filePath))
                {
                    OnLogMessage?.Invoke($"Le fichier {filePath} n'existe pas !");
                    return;
                }

                // Créer le dossier de sortie
                if (!Directory.Exists(outputFolder))
                {
                    Directory.CreateDirectory(outputFolder);
                    OnLogMessage?.Invoke($"Dossier créé : {outputFolder}");
                }

                // Lire tous les liens
                string[] youtubeLinks = File.ReadAllLines(filePath);
                OnLogMessage?.Invoke($"Nombre de liens trouvés : {youtubeLinks.Length}");
                OnLogMessage?.Invoke("Démarrage des téléchargements...\n");

                int successCount = 0;
                int errorCount = 0;

                foreach (string link in youtubeLinks)
                {
                    // Ignorer les lignes vides ou les commentaires
                    if (string.IsNullOrWhiteSpace(link) || link.TrimStart().StartsWith("#"))
                    {
                        continue;
                    }

                    string trimmedLink = link.Trim();

                    // Vérifier que c'est un lien YouTube valide
                    if (!trimmedLink.Contains("youtube.com") && !trimmedLink.Contains("youtu.be"))
                    {
                        OnLogMessage?.Invoke($"⚠️ Lien ignoré (pas YouTube) : {trimmedLink}\n");
                        continue;
                    }

                    try
                    {
                        OnLogMessage?.Invoke($"📥 Téléchargement en cours : {trimmedLink}");

                        bool success = await DownloadSingleVideo(trimmedLink, outputFolder);

                        if (success)
                        {
                            successCount++;
                            OnLogMessage?.Invoke($"✅ Téléchargement réussi !\n");
                        }
                        else
                        {
                            errorCount++;
                            OnLogMessage?.Invoke($"❌ Échec du téléchargement\n");
                        }

                        // Pause entre chaque téléchargement
                        await Task.Delay(2000);
                    }
                    catch (Exception ex)
                    {
                        errorCount++;
                        OnLogMessage?.Invoke($"❌ Erreur : {ex.Message}\n");
                    }
                }

                OnLogMessage?.Invoke("═══════════════════════════════════════");
                OnLogMessage?.Invoke($"Téléchargements terminés !");
                OnLogMessage?.Invoke($"✅ Réussis : {successCount}");
                OnLogMessage?.Invoke($"❌ Échecs : {errorCount}");
                OnLogMessage?.Invoke("═══════════════════════════════════════");
            }
            catch (Exception ex)
            {
                OnLogMessage?.Invoke($"Erreur générale : {ex.Message}");
            }
        }

        private async Task<bool> DownloadSingleVideo(string url, string outputFolder)
        {
            try
            {
                // Arguments pour yt-dlp
                // -x : extraire l'audio
                // --audio-format mp3 : convertir en MP3
                // --audio-quality 0 : meilleure qualité (0-9, 0 = meilleur)
                // -o : template de sortie
                // --no-playlist : ne télécharger qu'une vidéo même si c'est un lien de playlist
                string outputTemplate = Path.Combine(outputFolder, "%(title)s.%(ext)s");
                string arguments = $"-x --audio-format mp3 --audio-quality 0 --no-playlist -o \"{outputTemplate}\" \"{url}\"";

                ProcessStartInfo startInfo = new ProcessStartInfo
                {
                    FileName = ytDlpPath,
                    Arguments = arguments,
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true,
                    StandardOutputEncoding = System.Text.Encoding.UTF8,
                    StandardErrorEncoding = System.Text.Encoding.UTF8
                };

                using (Process process = new Process { StartInfo = startInfo })
                {
                    process.OutputDataReceived += (sender, e) =>
                    {
                        if (!string.IsNullOrEmpty(e.Data))
                        {
                            OnLogMessage?.Invoke($"   {e.Data}");
                        }
                    };

                    process.ErrorDataReceived += (sender, e) =>
                    {
                        if (!string.IsNullOrEmpty(e.Data) && !e.Data.Contains("Deleting original file"))
                        {
                            OnLogMessage?.Invoke($"   ⚠️ {e.Data}");
                        }
                    };

                    process.Start();
                    process.BeginOutputReadLine();
                    process.BeginErrorReadLine();

                    await process.WaitForExitAsync();

                    return process.ExitCode == 0;
                }
            }
            catch (Exception ex)
            {
                OnLogMessage?.Invoke($"Erreur lors du téléchargement : {ex.Message}");
                return false;
            }
        }
    }

    // Extension pour supporter WaitForExitAsync sur .NET Framework
    public static class ProcessExtensions
    {
        public static Task WaitForExitAsync(this Process process)
        {
            var tcs = new TaskCompletionSource<bool>();
            process.EnableRaisingEvents = true;
            process.Exited += (sender, args) => tcs.TrySetResult(true);
            if (process.HasExited)
            {
                tcs.TrySetResult(true);
            }
            return tcs.Task;
        }
    }
}