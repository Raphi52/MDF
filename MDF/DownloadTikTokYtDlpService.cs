using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MDF
{
    public class DownloadTikTokYtDlpService
    {
        private readonly RichTextBox logTextBox;
        private readonly Form parentForm;
        private readonly ProgressBar progressBar;
        private readonly string ytDlpPath;

        public DownloadTikTokYtDlpService(RichTextBox logTextBox, Form parentForm, ProgressBar progressBar = null)
        {
            this.logTextBox = logTextBox;
            this.parentForm = parentForm;
            this.progressBar = progressBar;

            this.ytDlpPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "yt-dlp.exe");

            if (!File.Exists(ytDlpPath))
            {
                Log("❌ ERREUR: yt-dlp.exe introuvable!");
                Log($"   Téléchargez-le sur: https://github.com/yt-dlp/yt-dlp/releases");
                Log($"   Et placez-le dans: {AppDomain.CurrentDomain.BaseDirectory}");
            }
        }

        public async Task RunAsync()
        {
            var tiktokBotForm = parentForm as dynamic;
            if (tiktokBotForm == null)
            {
                Log("Erreur: Impossible d'accéder au formulaire parent.");
                return;
            }

            try
            {
                if (!File.Exists(ytDlpPath))
                {
                    Log("❌ yt-dlp.exe introuvable. Script annulé.");
                    return;
                }

                string destinationFolder = null;
                parentForm.Invoke(new Action(() =>
                {
                    try
                    {
                        var dialog = new FolderBrowserDialog
                        {
                            Description = "Choisir dossier de destination",
                            SelectedPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop)
                        };
                        if (dialog.ShowDialog() != DialogResult.OK || string.IsNullOrWhiteSpace(dialog.SelectedPath))
                        {
                            return;
                        }
                        destinationFolder = dialog.SelectedPath;
                    }
                    catch (Exception ex)
                    {
                        return;
                    }
                }));

                if (string.IsNullOrEmpty(destinationFolder))
                {
                    Log("Téléchargement annulé.");
                    return;
                }

                string targetsFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "downloadtargets.txt");
                if (!File.Exists(targetsFile))
                {
                    Log($"Erreur: {targetsFile} n'existe pas.");
                    return;
                }

                var targets = File.ReadAllLines(targetsFile)
                    .Select(l => l.Trim())
                    .Where(l => !string.IsNullOrEmpty(l) && !l.StartsWith("#"))
                    .ToList();

                if (targets.Count == 0)
                {
                    Log("Aucune cible.");
                    return;
                }

                Log($"✓ yt-dlp trouvé: {Path.GetFileName(ytDlpPath)}");
                Log($"✓ {targets.Count} cible(s) à télécharger");
                Log($"✓ Dossier: {destinationFolder}");

                string cookiesPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "cookies.txt");
                if (File.Exists(cookiesPath))
                {
                    Log($"✓ Cookies détectés");
                }
                else
                {
                    Log($"⚠ Cookies absents - téléchargement peut échouer");
                    Log($"  Créez cookies.txt avec extension 'Get cookies.txt LOCALLY'");
                }

                Log("");

                // Initialiser la barre de progression
                UpdateProgressBar(0, targets.Count);

                var successTargets = new List<string>();
                var failedTargets = new List<string>();

                for (int i = 0; i < targets.Count; i++)
                {
                    var target = targets[i];
                    bool isUrl = target.StartsWith("http://") || target.StartsWith("https://");
                    string displayName = isUrl ? target : $"@{target}";

                    Log($"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
                    Log($"📥 Téléchargement: {displayName} ({i + 1}/{targets.Count})");
                    Log($"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");

                    // Mettre à jour la barre de progression pour cette cible
                    UpdateProgressBar(i, targets.Count);

                    string targetFolder;
                    if (isUrl)
                    {
                        var match = Regex.Match(target, @"@([^/]+)");
                        string username = match.Success ? match.Groups[1].Value : "single_videos";
                        targetFolder = Path.Combine(destinationFolder, username);
                    }
                    else
                    {
                        targetFolder = Path.Combine(destinationFolder, target);
                    }

                    Directory.CreateDirectory(targetFolder);

                    bool success = await DownloadWithYtDlp(target, targetFolder, isUrl);

                    if (success)
                    {
                        successTargets.Add(displayName);
                        Log($"✓ {displayName} terminé avec succès");
                    }
                    else
                    {
                        failedTargets.Add(displayName);
                        Log($"✗ {displayName} a échoué");
                    }

                    Log("");

                    if (i < targets.Count - 1)
                    {
                        Log("⏸ Pause 5s avant prochain téléchargement...");
                        await Task.Delay(5000);
                    }
                }

                // Compléter la barre de progression
                UpdateProgressBar(targets.Count, targets.Count);

                Log("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
                Log("📊 RÉSUMÉ");
                Log("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
                Log($"✓ Succès: {successTargets.Count}");
                Log($"✗ Échecs: {failedTargets.Count}");

                if (failedTargets.Count > 0)
                {
                    Log("\n⚠ Cibles échouées:");
                    foreach (var name in failedTargets)
                    {
                        Log($"  - {name}");
                    }
                }

                Log("\n✓ Terminé!");

                // Réinitialiser la barre de progression
                UpdateProgressBar(0, 100);
            }
            catch (Exception ex)
            {
                Log($"❌ Erreur: {ex.Message}");
                UpdateProgressBar(0, 100);
            }
        }

        private async Task<bool> DownloadWithYtDlp(string target, string targetFolder, bool isDirectUrl)
        {
            try
            {
                List<string> urlsToTry;

                if (isDirectUrl)
                {
                    urlsToTry = new List<string> { target };
                    Log($"  🔗 URL directe détectée");
                }
                else
                {
                    urlsToTry = new List<string>
                    {
                        $"https://www.tiktok.com/@{target}",
                        $"https://www.tiktok.com/@{target}?is_from_webapp=1&sender_device=pc"
                    };
                }

                foreach (var url in urlsToTry)
                {
                    if (!isDirectUrl)
                    {
                        Log($"  🔄 Tentative: {url}");
                    }

                    string cookiesPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "cookies.txt");
                    bool hasCookies = File.Exists(cookiesPath);

                    var arguments = "--no-check-certificate " +
                                   (hasCookies ? "--cookies cookies.txt " : "") +
                                   "--user-agent \"Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36\" " +
                                   $"--output \"{targetFolder}/%(id)s.%(ext)s\" " +
                                   "--write-info-json " +
                                   "--write-thumbnail " +
                                   "--ignore-errors " +
                                   "--no-warnings " +
                                   "--newline " +
                                   "--progress " +
                                   "--concurrent-fragments 3 " +
                                   "--retries 10 " +
                                   "--fragment-retries 10 " +
                                   "--sleep-interval 3 " +
                                   "--max-sleep-interval 8 " +
                                   (isDirectUrl ? "" : "--playlist-end 50 ") +
                                   $"\"{url}\"";

                    var processInfo = new ProcessStartInfo
                    {
                        FileName = ytDlpPath,
                        Arguments = arguments,
                        UseShellExecute = false,
                        RedirectStandardOutput = true,
                        RedirectStandardError = true,
                        CreateNoWindow = true,
                        WorkingDirectory = AppDomain.CurrentDomain.BaseDirectory
                    };

                    var process = new Process { StartInfo = processInfo };
                    var outputLines = new List<string>();
                    var errorLines = new List<string>();
                    bool hasCriticalError = false;

                    int downloadedCount = 0;
                    int skippedCount = 0;
                    int totalVideos = 0;
                    int videoBeforeDownload = Directory.GetFiles(targetFolder, "*.mp4").Length;
                    int currentVideoIndex = 0;

                    process.OutputDataReceived += (sender, e) =>
                    {
                        if (!string.IsNullOrEmpty(e.Data))
                        {
                            outputLines.Add(e.Data);

                            if (e.Data.Contains("[download]") || e.Data.Contains("[info]"))
                            {
                                // Détection du nombre total de vidéos et index actuel
                                var totalMatch = Regex.Match(e.Data, @"Downloading video (\d+) of (\d+)");
                                if (totalMatch.Success)
                                {
                                    currentVideoIndex = int.Parse(totalMatch.Groups[1].Value);
                                    totalVideos = int.Parse(totalMatch.Groups[2].Value);
                                    Log($"  📹 Vidéo {currentVideoIndex}/{totalVideos}");

                                    // Mettre à jour la sous-progression
                                    UpdateVideoProgress(currentVideoIndex, totalVideos);
                                }

                                // Progression du téléchargement d'une vidéo
                                var match = Regex.Match(e.Data, @"(\d+\.?\d*)%");
                                if (match.Success && !e.Data.Contains("Downloading video"))
                                {
                                    double percentage = double.Parse(match.Groups[1].Value);
                                    Log($"  📊 {percentage}%");

                                    // Progression fine: vidéo actuelle + pourcentage
                                    if (totalVideos > 0 && currentVideoIndex > 0)
                                    {
                                        double overallProgress = ((currentVideoIndex - 1) + (percentage / 100.0)) / totalVideos * 100;
                                        UpdateVideoProgressDetailed((int)overallProgress);
                                    }
                                }

                                if (e.Data.Contains("Destination:") || e.Data.Contains("Downloading"))
                                {
                                    downloadedCount++;
                                }

                                var infoMatch = Regex.Match(e.Data, @"(\d+)\s+(?:item|video|entries)");
                                if (infoMatch.Success && totalVideos == 0)
                                {
                                    totalVideos = int.Parse(infoMatch.Groups[1].Value);
                                    Log($"  ℹ {totalVideos} vidéo(s) sur le profil");
                                }
                            }

                            if (e.Data.Contains("has already been downloaded") || e.Data.Contains("already been recorded"))
                            {
                                skippedCount++;
                                Log($"  ⊚ Vidéo #{skippedCount} déjà présente (ignorée)");
                            }
                        }
                    };

                    process.ErrorDataReceived += (sender, e) =>
                    {
                        if (!string.IsNullOrEmpty(e.Data))
                        {
                            errorLines.Add(e.Data);

                            if (e.Data.Contains("Unable to extract") ||
                                e.Data.Contains("Unsupported URL") ||
                                e.Data.Contains("Video unavailable"))
                            {
                                hasCriticalError = true;
                                Log($"  ❌ {e.Data}");
                            }
                            else if (e.Data.Contains("ERROR"))
                            {
                                Log($"  ⚠ {e.Data}");
                            }
                        }
                    };

                    process.Start();
                    process.BeginOutputReadLine();
                    process.BeginErrorReadLine();

                    await process.WaitForExitAsync();

                    // Réinitialiser la sous-progression
                    UpdateVideoProgressDetailed(0);

                    int videoCount = Directory.GetFiles(targetFolder, "*.mp4").Length;
                    int newVideos = videoCount - videoBeforeDownload;

                    if (videoCount > 0 || downloadedCount > 0 || skippedCount > 0)
                    {
                        Log($"  ✓ Résultat:");
                        Log($"    • Total dans dossier: {videoCount} vidéo(s)");
                        if (newVideos > 0) Log($"    • Nouvellement téléchargées: {newVideos}");
                        if (skippedCount > 0) Log($"    • Ignorées (déjà existantes): {skippedCount}");
                        if (totalVideos > 0) Log($"    • Total détecté sur profil: {totalVideos}");

                        if (totalVideos > 0 && videoCount < totalVideos && skippedCount == 0)
                        {
                            Log($"    ⚠ Attention: {totalVideos - videoCount} vidéo(s) manquante(s)");
                            Log($"    💡 Suggestion: Ajoutez cookies.txt ou re-téléchargez");
                        }

                        return true;
                    }

                    if (!hasCriticalError && process.ExitCode == 0)
                    {
                        Log($"  ℹ Aucune vidéo trouvée");
                        return true;
                    }

                    if (!isDirectUrl && urlsToTry.IndexOf(url) < urlsToTry.Count - 1)
                    {
                        Log($"  ✗ Tentative suivante...");
                        await Task.Delay(2000);
                    }
                }

                Log($"  ❌ Échec complet");
                Log($"  💡 Vérifiez que le compte existe: https://www.tiktok.com/@{target}");
                return false;
            }
            catch (Exception ex)
            {
                Log($"  ❌ Erreur: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Met à jour la barre de progression principale (targets traités)
        /// </summary>
        private void UpdateProgressBar(int current, int total)
        {
            if (progressBar == null) return;

            try
            {
                if (progressBar.InvokeRequired)
                {
                    progressBar.Invoke(new Action(() =>
                    {
                        if (total > 0)
                        {
                            int percentage = (int)((double)current / total * 100);
                            progressBar.Value = Math.Min(percentage, 100);
                        }
                        else
                        {
                            progressBar.Value = 0;
                        }
                    }));
                }
                else
                {
                    if (total > 0)
                    {
                        int percentage = (int)((double)current / total * 100);
                        progressBar.Value = Math.Min(percentage, 100);
                    }
                    else
                    {
                        progressBar.Value = 0;
                    }
                }
            }
            catch { }
        }

        /// <summary>
        /// Met à jour la sous-progression (vidéos dans un target)
        /// </summary>
        private void UpdateVideoProgress(int current, int total)
        {
            if (progressBar == null) return;

            try
            {
                if (progressBar.InvokeRequired)
                {
                    progressBar.Invoke(new Action(() =>
                    {
                        if (total > 0)
                        {
                            int percentage = (int)((double)current / total * 100);
                            progressBar.Value = Math.Min(percentage, 100);
                        }
                    }));
                }
                else
                {
                    if (total > 0)
                    {
                        int percentage = (int)((double)current / total * 100);
                        progressBar.Value = Math.Min(percentage, 100);
                    }
                }
            }
            catch { }
        }

        /// <summary>
        /// Met à jour la progression détaillée (pourcentage de téléchargement)
        /// </summary>
        private void UpdateVideoProgressDetailed(int percentage)
        {
            if (progressBar == null) return;

            try
            {
                if (progressBar.InvokeRequired)
                {
                    progressBar.Invoke(new Action(() =>
                    {
                        progressBar.Value = Math.Min(Math.Max(0, percentage), 100);
                    }));
                }
                else
                {
                    progressBar.Value = Math.Min(Math.Max(0, percentage), 100);
                }
            }
            catch { }
        }

        private void Log(string message)
        {
            try
            {
                if (logTextBox.InvokeRequired)
                {
                    logTextBox.Invoke(new Action(() =>
                    {
                        logTextBox.AppendText($"[YTDLP] {message}\r\n");
                        logTextBox.SelectionStart = logTextBox.Text.Length;
                        logTextBox.ScrollToCaret();
                    }));
                }
                else
                {
                    logTextBox.AppendText($"[YTDLP] {message}\r\n");
                    logTextBox.SelectionStart = logTextBox.Text.Length;
                    logTextBox.ScrollToCaret();
                }
            }
            catch { }
        }
    }
}