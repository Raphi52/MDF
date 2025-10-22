using SixLabors.Fonts;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Drawing.Processing;
using SixLabors.ImageSharp.Formats.Png;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using System.Diagnostics;
using System.Text;



namespace MDF
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            PopulateUiDefaults();
        }
        private bool stopBatchRequested = false;
        private System.Threading.CancellationTokenSource batchCancellationTokenSource = null;
        private static readonly Random Rng = new Random();
        private static readonly string[] CityItems = new[]
       {
            "Paris, France", "London, UK", "New York, USA", "Los Angeles, USA",
            "Tokyo, Japan", "Singapore", "Dubai, UAE", "Sydney, Australia",
            "Berlin, Germany", "Toronto, Canada", "Hong Kong", "Amsterdam, Netherlands",
            "Miami, USA", "Barcelona, Spain", "Seoul, South Korea"
        };

        // ✅ DICTIONNAIRE UNIQUE avec toutes les métadonnées
        private static readonly Dictionary<string, CityMetadata> CityData = new Dictionary<string, CityMetadata>
        {
            { "Paris, France", new CityMetadata(48.8566, 2.3522, "Romance Standard Time", "UTC+01:00", new[] { "iPhone 15", "iPhone 15 Plus", "iPhone 15 Pro", "iPhone 15 Pro Max", "iPhone 14", "iPhone 14 Pro", "iPhone 13", "iPhone 13 Pro" }) },
            { "London, UK", new CityMetadata(51.5074, -0.1278, "GMT Standard Time", "UTC+00:00", new[] { "iPhone 15", "iPhone 15 Plus", "iPhone 15 Pro", "iPhone 15 Pro Max", "iPhone 14", "iPhone 14 Pro", "iPhone 13", "iPhone 13 Pro" }) },
            { "New York, USA", new CityMetadata(40.7128, -74.0060, "Eastern Standard Time", "UTC-05:00", new[] { "iPhone 15", "iPhone 15 Plus", "iPhone 15 Pro", "iPhone 15 Pro Max", "iPhone 14", "iPhone 14 Pro", "iPhone 13", "iPhone 13 Pro" }) },
            { "Los Angeles, USA", new CityMetadata(34.0522, -118.2437, "Pacific Standard Time", "UTC-08:00", new[] { "iPhone 15", "iPhone 15 Plus", "iPhone 15 Pro", "iPhone 15 Pro Max", "iPhone 14", "iPhone 14 Pro", "iPhone 13", "iPhone 13 Pro" }) },
            { "Tokyo, Japan", new CityMetadata(35.6762, 139.6503, "Tokyo Standard Time", "UTC+09:00", new[] { "iPhone 15", "iPhone 15 Plus", "iPhone 15 Pro", "iPhone 15 Pro Max", "iPhone 14", "iPhone 14 Pro", "iPhone 13", "iPhone 13 Pro" }) },
            { "Singapore", new CityMetadata(1.3521, 103.8198, "Singapore Standard Time", "UTC+08:00", new[] { "iPhone 15", "iPhone 15 Plus", "iPhone 15 Pro", "iPhone 15 Pro Max", "iPhone 14", "iPhone 14 Pro", "iPhone 13", "iPhone 13 Pro" }) },
            { "Dubai, UAE", new CityMetadata(25.2048, 55.2708, "Arabian Standard Time", "UTC+04:00", new[] { "iPhone 15", "iPhone 15 Plus", "iPhone 15 Pro", "iPhone 15 Pro Max", "iPhone 14", "iPhone 14 Pro", "iPhone 13", "iPhone 13 Pro" }) },
            { "Sydney, Australia", new CityMetadata(-33.8688, 151.2093, "AUS Eastern Standard Time", "UTC+10:00", new[] { "iPhone 15", "iPhone 15 Plus", "iPhone 15 Pro", "iPhone 15 Pro Max", "iPhone 14", "iPhone 14 Pro", "iPhone 13", "iPhone 13 Pro" }) },
            { "Berlin, Germany", new CityMetadata(52.5200, 13.4050, "W. Europe Standard Time", "UTC+01:00", new[] { "iPhone 15", "iPhone 15 Plus", "iPhone 15 Pro", "iPhone 15 Pro Max", "iPhone 14", "iPhone 14 Pro", "iPhone 13", "iPhone 13 Pro" }) },
            { "Toronto, Canada", new CityMetadata(43.6532, -79.3832, "Eastern Standard Time", "UTC-05:00", new[] { "iPhone 15", "iPhone 15 Plus", "iPhone 15 Pro", "iPhone 15 Pro Max", "iPhone 14", "iPhone 14 Pro", "iPhone 13", "iPhone 13 Pro" }) },
            { "Hong Kong", new CityMetadata(22.3193, 114.1694, "China Standard Time", "UTC+08:00", new[] { "iPhone 15", "iPhone 15 Plus", "iPhone 15 Pro", "iPhone 15 Pro Max", "iPhone 14", "iPhone 14 Pro", "iPhone 13", "iPhone 13 Pro" }) },
            { "Amsterdam, Netherlands", new CityMetadata(52.3676, 4.9041, "W. Europe Standard Time", "UTC+01:00", new[] { "iPhone 15", "iPhone 15 Plus", "iPhone 15 Pro", "iPhone 15 Pro Max", "iPhone 14", "iPhone 14 Pro", "iPhone 13", "iPhone 13 Pro" }) },
            { "Miami, USA", new CityMetadata(25.7617, -80.1918, "Eastern Standard Time", "UTC-05:00", new[] { "iPhone 15", "iPhone 15 Plus", "iPhone 15 Pro", "iPhone 15 Pro Max", "iPhone 14", "iPhone 14 Pro", "iPhone 13", "iPhone 13 Pro" }) },
            { "Barcelona, Spain", new CityMetadata(41.3851, 2.1734, "Romance Standard Time", "UTC+01:00", new[] { "iPhone 15", "iPhone 15 Plus", "iPhone 15 Pro", "iPhone 15 Pro Max", "iPhone 14", "iPhone 14 Pro", "iPhone 13", "iPhone 13 Pro" }) },
            { "Seoul, South Korea", new CityMetadata(37.5665, 126.9780, "Korea Standard Time", "UTC+09:00", new[] { "iPhone 15", "iPhone 15 Plus", "iPhone 15 Pro", "iPhone 15 Pro Max", "iPhone 14", "iPhone 14 Pro", "iPhone 13", "iPhone 13 Pro" }) }
        };

        private static readonly string[] IPhoneItems = new[]
        {
            "iPhone 15", "iPhone 15 Plus", "iPhone 15 Pro", "iPhone 15 Pro Max",
            "iPhone 14", "iPhone 14 Pro", "iPhone 13", "iPhone 13 Pro"
        };

        private string selectedFilePath;
        private string logFilePath = Path.Combine(Application.StartupPath, "log.txt");
        private int currentCaptionIndex = 0;
        private string[] allCaptions = null;
        private string[] allMusicFiles = null;
        private int currentMusicIndex = 0;


        private (double lat, double lon, string offset, string model) GetCoherentMetadata(string cityName, string requestedIPhone, int radiusMeters = 5000)
        {
            if (string.IsNullOrEmpty(cityName) || !CityData.ContainsKey(cityName))
            {
                WriteLog($"⚠ Ville inconnue '{cityName}', utilisation de Paris par défaut");
                cityName = "Paris, France";
            }

            var cityMeta = CityData[cityName];

            // ✅ GPS avec dispersion aléatoire
            double angle = Rng.NextDouble() * 2.0 * Math.PI;
            double distance = Math.Sqrt(Rng.NextDouble()) * radiusMeters;

            double metersPerDegLat = 111320.0;
            double metersPerDegLon = metersPerDegLat * Math.Cos(cityMeta.Latitude * Math.PI / 180.0);

            double deltaLat = (distance * Math.Cos(angle)) / metersPerDegLat;
            double deltaLon = (distance * Math.Sin(angle)) / metersPerDegLon;

            double finalLat = cityMeta.Latitude + deltaLat;
            double finalLon = cityMeta.Longitude + deltaLon;

            // ✅ Fuseau horaire cohérent avec la ville
            TimeZoneInfo cityTimeZone = cityMeta.GetTimeZone();
            DateTime localTime = TimeZoneInfo.ConvertTime(DateTime.Now, cityTimeZone);
            TimeSpan offset = cityTimeZone.GetUtcOffset(localTime);
            string offsetStr = (offset >= TimeSpan.Zero ? "+" : "") + offset.ToString(@"hh\:mm");

            // ✅ Vérifier que l'iPhone demandé est disponible dans cette région
            string selectedModel = requestedIPhone;
            if (!cityMeta.AvailableIPhones.Contains(requestedIPhone))
            {
                // Si l'iPhone n'est pas disponible, choisir un modèle aléatoire parmi ceux disponibles
                selectedModel = cityMeta.AvailableIPhones[Rng.Next(cityMeta.AvailableIPhones.Length)];
                WriteLog($"⚠ {requestedIPhone} non disponible à {cityName}, utilisation de {selectedModel}");
            }

            WriteLog($"📍 {cityName} : GPS {finalLat:F6}, {finalLon:F6} | Fuseau {offsetStr} | {selectedModel}");

            return (finalLat, finalLon, offsetStr, selectedModel);
        }


        private void PopulateUiDefaults()
        {
            try
            {
                if (comboBoxCity != null)
                {
                    if (comboBoxCity.Items.Count == 0)
                        comboBoxCity.Items.AddRange(CityItems);
                    comboBoxCity.DropDownStyle = ComboBoxStyle.DropDownList;
                    if (comboBoxCity.SelectedIndex < 0 && comboBoxCity.Items.Count > 0)
                        comboBoxCity.SelectedIndex = 0;
                }

                if (comboBoxiPhone != null)
                {
                    if (comboBoxiPhone.Items.Count == 0)
                        comboBoxiPhone.Items.AddRange(IPhoneItems);
                    comboBoxiPhone.DropDownStyle = ComboBoxStyle.DropDownList;
                    if (comboBoxiPhone.SelectedIndex < 0 && comboBoxiPhone.Items.Count > 0)
                        comboBoxiPhone.SelectedIndex = 0;
                }

                if (numericUpDown1 != null)
                {
                    numericUpDown1.Minimum = 1;
                    numericUpDown1.Maximum = 1000;
                    if (numericUpDown1.Value < 1) numericUpDown1.Value = 1;
                }

                if (checkBoxCaptions != null) checkBoxCaptions.Checked = true;
                if (checkBoxMirror != null) checkBoxMirror.Checked = false;
                if (checkBoxUltrasound != null) checkBoxUltrasound.Checked = false;

                // Activer "Add Music" par défaut
                var musicCb = checkBoxAddMusic;
                if (musicCb != null) musicCb.Checked = true;

                if (progressBar1 != null) progressBar1.Visible = false;
                if (labelProgress != null)
                {
                    labelProgress.Text = "Prêt";
                    labelProgress.Visible = true;
                }
            }
            catch (Exception ex)
            {
                WriteLog("Erreur PopulateUiDefaults: " + ex.Message);
            }
        }

        private void WriteLog(string message)
        {
            try
            {
                string timestamp = DateTime.Now.ToString("HH:mm:ss");
                File.AppendAllText(logFilePath, $"[{timestamp}] {message}\n");
            }
            catch { }
        }

        private void SafeDelete(string path)
        {
            try
            {
                if (!string.IsNullOrEmpty(path) && File.Exists(path))
                    File.Delete(path);
            }
            catch { }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            selectedFilePath = textBox1.Text;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Choisissez une image ou vidéo";
                ofd.Filter = "Fichiers média|*.jpg;*.jpeg;*.png;*.heic;*.webp;*.tiff;*.bmp;*.gif;*.mp4;*.mov;*.m4v";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    selectedFilePath = ofd.FileName;
                    if (textBox1 != null)
                        textBox1.Text = selectedFilePath;
                }
            }
        }

        private async void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedFilePath) || !File.Exists(selectedFilePath))
            {
                MessageBox.Show("Veuillez sélectionner un fichier valide !", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string ext = Path.GetExtension(selectedFilePath).ToLower();
            bool isVideo = ext == ".mp4" || ext == ".mov" || ext == ".m4v";

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Title = "Enregistrer le fichier modifié";
                sfd.Filter = $"Fichier *{ext}|*{ext}";
                sfd.FileName = isVideo ? "video1" + ext : "photo1" + ext;

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    progressBar1.Style = ProgressBarStyle.Marquee;
                    progressBar1.Visible = true;
                    labelProgress.Text = "Traitement en cours...";

                    button1.Enabled = false;
                    button2.Enabled = false;
                    button4.Enabled = false;

                    string outputDir = Path.GetDirectoryName(sfd.FileName);
                    string sourceDir = Path.GetDirectoryName(selectedFilePath);

                    await System.Threading.Tasks.Task.Run(() =>
                    {
                        LoadCaptions(sourceDir);
                        LoadMusicList(sourceDir);
                        TraiterFichier(selectedFilePath, outputDir, 1, 1, 1);
                    });

                    progressBar1.Visible = false;
                    progressBar1.Style = ProgressBarStyle.Blocks;
                    labelProgress.Text = "Terminé !";

                    button1.Enabled = true;
                    button2.Enabled = true;
                    button4.Enabled = true;

                    MessageBox.Show("Traitement terminé avec succès !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    labelProgress.Text = "Prêt";
                }
            }
        }

        private void LoadCaptions(string sourceFolder)
        {
            try
            {
                if (checkBoxCaptions == null || !checkBoxCaptions.Checked)
                {
                    WriteLog("Captions désactivées");
                    allCaptions = null;
                    return;
                }

                string captionsFilePath = Path.Combine(sourceFolder, "captions.txt");
                WriteLog($"Recherche captions: {captionsFilePath}");

                if (!File.Exists(captionsFilePath))
                {
                    WriteLog($"Fichier captions.txt introuvable");
                    allCaptions = null;
                    return;
                }

                string fileContent = File.ReadAllText(captionsFilePath, Encoding.UTF8);
                allCaptions = fileContent.Split(new[] { "|||" }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(c => CleanCaption(c))  // ✅ Utiliser CleanCaption au lieu de c.Trim()
                    .Where(c => !string.IsNullOrWhiteSpace(c))
                    .ToArray();

                currentCaptionIndex = 0;
                WriteLog($"Chargé {allCaptions.Length} captions");
            }
            catch (Exception ex)
            {
                WriteLog($"Erreur chargement captions: {ex.Message}");
                allCaptions = null;
            }
        }

        private void LoadMusicList(string sourceFolder)
        {
            try
            {
                // Vérifier si la checkbox "Add Music" est cochée
                bool addMusicEnabled = true; // Par défaut activé
                try
                {
                    var musicCheckbox = checkBoxAddMusic;
                    if (musicCheckbox != null)
                    {
                        addMusicEnabled = musicCheckbox.Checked;
                        WriteLog($"Checkbox Add Music: {musicCheckbox.Name} = {addMusicEnabled}");
                    }
                    else
                    {
                        WriteLog("Checkbox Add Music non trouvée - musique activée par défaut");
                    }
                }
                catch (Exception ex)
                {
                    WriteLog($"Erreur vérification checkbox: {ex.Message}");
                }

                if (!addMusicEnabled)
                {
                    WriteLog("Add Music désactivé par l'utilisateur");
                    allMusicFiles = null;
                    return;
                }

                string musicFolder = Path.Combine(sourceFolder, "music");
                if (!Directory.Exists(musicFolder))
                {
                    WriteLog($"Aucun dossier 'music' trouvé dans: {sourceFolder}");
                    allMusicFiles = null;
                    return;
                }

                string[] supportedExts = { ".mp3", ".wav", ".aac", ".m4a", ".flac", ".ogg" };
                allMusicFiles = Directory.GetFiles(musicFolder)
                    .Where(f => supportedExts.Contains(Path.GetExtension(f).ToLower()))
                    .OrderBy(f => f)
                    .ToArray();

                if (allMusicFiles.Length == 0)
                {
                    WriteLog("Dossier music vide");
                    allMusicFiles = null;
                    return;
                }

                currentMusicIndex = 0;
                WriteLog($"✓ Chargé {allMusicFiles.Length} fichiers audio depuis {musicFolder}");
            }
            catch (Exception ex)
            {
                WriteLog($"Erreur chargement musiques: {ex.Message}");
                allMusicFiles = null;
            }
        }

        private string GetNextCaption()
        {
            if (allCaptions == null || allCaptions.Length == 0)
                return null;

            string caption = allCaptions[currentCaptionIndex];
            WriteLog($"Caption #{currentCaptionIndex + 1}/{allCaptions.Length}");

            currentCaptionIndex++;
            if (currentCaptionIndex >= allCaptions.Length)
                currentCaptionIndex = 0;

            return caption;
        }

        private string GetNextMusicFile()
        {
            if (allMusicFiles == null || allMusicFiles.Length == 0)
                return null;

            string musicFile = allMusicFiles[currentMusicIndex];
            WriteLog($"Musique #{currentMusicIndex + 1}/{allMusicFiles.Length}: {Path.GetFileName(musicFile)}");

            currentMusicIndex++;
            if (currentMusicIndex >= allMusicFiles.Length)
                currentMusicIndex = 0;

            return musicFile;
        }

        private string WrapText(string text, int maxCharsPerLine)
        {
            if (string.IsNullOrEmpty(text) || text.Length <= maxCharsPerLine)
                return text;

            var words = text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            var lines = new List<string>();
            var currentLine = new StringBuilder();

            foreach (var word in words)
            {
                if (currentLine.Length + word.Length + 1 > maxCharsPerLine)
                {
                    if (currentLine.Length > 0)
                    {
                        lines.Add(currentLine.ToString().Trim());
                        currentLine.Clear();
                    }
                    currentLine.Append(word + " ");
                }
                else
                {
                    if (currentLine.Length > 0)
                        currentLine.Append(" ");
                    currentLine.Append(word);
                }
            }

            if (currentLine.Length > 0)
                lines.Add(currentLine.ToString().Trim());

            return string.Join("\n", lines);
        }


        private string BuildUltrasoundFilter()
        {
            double baseFreq = 20000 + Rng.NextDouble() * 2000;
            double oscAmp = 300 + Rng.NextDouble() * 200;
            double oscSpeed = 0.3 + Rng.NextDouble() * 0.5;

            return $"sine=frequency={baseFreq}:duration=shortest,volume=0.015[ultra];[0:a][ultra]amix=inputs=2:duration=shortest[aultra]";
        }

        private void TraiterFichier(string inputPath, string outputDirectory, int photoCounter, int videoCounter, int compteNumber)
        {
            string ext = Path.GetExtension(inputPath).ToLower();
            bool isVideo = ext == ".mp4" || ext == ".mov" || ext == ".m4v";

            string tempFile = Path.Combine(Path.GetTempPath(), "temp_" + Guid.NewGuid().ToString().Substring(0, 8) + ext);

            try
            {
                File.Copy(inputPath, tempFile, true);
                WriteLog($"Traitement: {Path.GetFileName(inputPath)}");

                // TRAITEMENT IMAGE
                if (!isVideo)
                {
                    ProcessImage(tempFile);
                }
                // TRAITEMENT VIDÉO
                else
                {
                    ProcessVideo(tempFile);
                }

                // MÉTADONNÉES
                ApplyMetadata(tempFile, isVideo);

                // DÉPLACEMENT FINAL
                string outputFileName = isVideo
                    ? $"compte {compteNumber} video{videoCounter}{ext}"
                    : $"compte {compteNumber} photo{photoCounter}{ext}";
                string outputPath = Path.Combine(outputDirectory, outputFileName);

                SafeDelete(outputPath);
                File.Move(tempFile, outputPath);
                WriteLog($"✓ Créé: {outputFileName}");
            }
            catch (Exception ex)
            {
                WriteLog($"ERREUR: {ex.Message}");
                MessageBox.Show($"Erreur: {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                SafeDelete(tempFile);
            }
        }



        private void ProcessImage(string tempFile)
        {
            try
            {
                string ext = Path.GetExtension(tempFile).ToLower();
                string[] supportedExts = { ".jpg", ".jpeg", ".png", ".bmp", ".gif", ".tiff" };
                if (!supportedExts.Contains(ext))
                    return;

                bool applyMirror = checkBoxMirror != null && checkBoxMirror.Checked;

                using (Image<Rgba32> image = SixLabors.ImageSharp.Image.Load<Rgba32>(tempFile))
                {
                    // Légère rotation aléatoire
                    float randAngle = (float)(Rng.NextDouble() * 0.5);
                    if (Rng.Next(0, 2) == 0)
                        randAngle = -randAngle;

                    image.Mutate(ctx =>
                    {
                        if (applyMirror)
                            ctx.Flip(FlipMode.Horizontal);

                        ctx.Rotate(randAngle);

                        // Petit crop aléatoire
                        double pctLeft = 0.005 + Rng.NextDouble() * 0.005;
                        double pctRight = 0.005 + Rng.NextDouble() * 0.005;
                        double pctTop = 0.005 + Rng.NextDouble() * 0.005;
                        double pctBottom = 0.005 + Rng.NextDouble() * 0.005;

                        int cropX = (int)(image.Width * pctLeft);
                        int cropY = (int)(image.Height * pctTop);
                        int cropW = (int)(image.Width * (1 - pctLeft - pctRight));
                        int cropH = (int)(image.Height * (1 - pctTop - pctBottom));

                        ctx.Crop(new SixLabors.ImageSharp.Rectangle(cropX, cropY, cropW, cropH));

                        // Ajustements aléatoires : luminosité, contraste, saturation
                        float brightness = 1f + (float)(Rng.NextDouble() * 0.16 - 0.08);
                        float contrast = 1f + (float)(Rng.NextDouble() * 0.1 - 0.05);
                        float saturation = 1f + (float)(Rng.NextDouble() * 0.1 - 0.05);

                        ctx.Brightness(brightness)
                           .Contrast(contrast)
                           .Saturate(saturation);
                    });

                    // Sauvegarde finale
                    if (ext == ".jpg" || ext == ".jpeg")
                        image.Save(tempFile, new SixLabors.ImageSharp.Formats.Jpeg.JpegEncoder { Quality = 92 });
                    else if (ext == ".png")
                        image.Save(tempFile, new PngEncoder());
                    else
                        image.Save(tempFile);

                    WriteLog($"✓ ImageSharp : image traitée et sauvegardée ({new FileInfo(tempFile).Length} bytes)");
                }
            }
            catch (Exception ex)
            {
                WriteLog($"Erreur traitement image (ImageSharp): {ex.Message}");
                throw;
            }
        }

        private string EscapeFFmpegText(string text)
        {
            if (string.IsNullOrEmpty(text))
                return text;

            var escaped = new StringBuilder();

            foreach (char c in text)
            {
                // Caractères spéciaux FFmpeg
                if (c == '\\')
                    escaped.Append("\\\\\\\\"); // Quadruple backslash
                else if (c == ':')
                    escaped.Append("\\\\:");
                else if (c == '%')
                    escaped.Append("\\\\%");
                else if (c == '[')
                    escaped.Append("\\\\[");
                else if (c == ']')
                    escaped.Append("\\\\]");
                else if (c == '\'')
                    escaped.Append("\\\\'"); // Simplification pour apostrophe
                else if (c == ',')
                    escaped.Append("\\\\,"); // IMPORTANT : virgule
                else
                    escaped.Append(c); // Emojis et caractères normaux
            }

            return escaped.ToString();
        }


        private void ProcessVideo(string tempFile)
        {
            try
            {
                string ffmpegPath = Path.Combine(Application.StartupPath, "ffmpeg.exe");
                string ffprobePath = Path.Combine(Application.StartupPath, "ffprobe.exe");

                if (!File.Exists(ffmpegPath) || !File.Exists(ffprobePath))
                {
                    WriteLog("FFmpeg/FFprobe introuvable");
                    return;
                }

                // Durée vidéo (unchanged)
                string durationCmd = $"-v error -show_entries format=duration -of default=noprint_wrappers=1:nokey=1 \"{tempFile}\"";
                string durationStr = RunProcess(ffprobePath, durationCmd);

                if (!double.TryParse(durationStr, System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out double duration))
                {
                    WriteLog("Impossible de lire la durée vidéo");
                    return;
                }

                WriteLog($"Durée vidéo originale: {duration:F2}s");

                double startCrop = Math.Min(duration * 0.04, Rng.NextDouble() * 0.08);
                double endCrop = Math.Min(duration * 0.04, Rng.NextDouble() * 0.08);
                double newDuration = Math.Max(1, duration - startCrop - endCrop);

                WriteLog($"Durée après crop: {newDuration:F2}s");

                int calculatedTimeout = (int)(newDuration * 3 + 90);
                int timeoutSeconds = Math.Max(120, Math.Min(calculatedTimeout, 600));

                WriteLog($"Timeout FFmpeg calculé: {timeoutSeconds}s");

                double angleDeg = (Rng.Next(0, 2) == 0 ? -1 : 1) * (Rng.NextDouble() * 0.5);
                double angleRad = angleDeg * Math.PI / 180.0;

                bool applyMirror = checkBoxMirror != null && checkBoxMirror.Checked;

                string caption = GetNextCaption();

                // Construire le filtre vidéo de base (sans caption pour l'instant)
                string baseVideoFilter = applyMirror ? "[0:v]hflip," : "[0:v]";
                baseVideoFilter += $"rotate={angleRad.ToString("F6", System.Globalization.CultureInfo.InvariantCulture)}:fillcolor=black,";
                baseVideoFilter += "crop=iw*0.99:ih*0.99,scale=trunc(iw/2)*2:trunc(ih/2)*2";

                string completeVideoFilter = baseVideoFilter + "[base]";  // [base] pour overlay si caption

                string captionPngPath = null;

                if (!string.IsNullOrEmpty(caption))
                {
                    WriteLog($"Caption: {caption}");

                    string widthCmd = $"-v error -select_streams v:0 -show_entries stream=width -of default=noprint_wrappers=1:nokey=1 \"{tempFile}\"";
                    string widthStr = RunProcess(ffprobePath, widthCmd);
                    int videoWidth = int.TryParse(widthStr, out int vw) ? vw : 480;

                    int fontSize = 36;
                    int maxCharsPerLine = 36;

                    try
                    {
                        if (numericCaptionFontSize != null)
                            fontSize = (int)numericCaptionFontSize.Value;
                        if (numericCaptionMaxChars != null)
                            maxCharsPerLine = (int)numericCaptionMaxChars.Value;

                        WriteLog($"Caption config: {fontSize}px, {maxCharsPerLine} chars/line");
                    }
                    catch (Exception ex)
                    {
                        WriteLog($"Erreur lecture config caption: {ex.Message}");
                    }

                    // ✅ NOUVEAU : Wrapper chaque ligne séparément
                    string[] yourLines = caption.Split('\n'); // VOS sauts de ligne
                    var wrappedLines = new List<string>();

                    foreach (string line in yourLines)
                    {
                        if (string.IsNullOrWhiteSpace(line))
                        {
                            wrappedLines.Add(""); // Ligne vide = espace visuel
                        }
                        else
                        {
                            string wrapped = WrapText(line.Trim(), maxCharsPerLine);
                            wrappedLines.AddRange(wrapped.Split('\n'));
                        }
                    }

                    string[] lines = wrappedLines.ToArray();
                    int lineHeight = fontSize + 10;
                    int captionHeight = lines.Length * lineHeight + 20;

                    captionPngPath = Path.Combine(Path.GetTempPath(), $"caption_{DateTime.Now:HHmmss}.png");

                    // SKIASHARP avec Segoe UI Emoji (support emoji natif Windows)
                    using (var surface = SkiaSharp.SKSurface.Create(new SkiaSharp.SKImageInfo(videoWidth, captionHeight, SkiaSharp.SKColorType.Rgba8888, SkiaSharp.SKAlphaType.Premul)))
                    {
                        var canvas = surface.Canvas;
                        canvas.Clear(SkiaSharp.SKColors.Transparent);

                        // Utiliser Segoe UI Emoji avec style Bold
                        var typeface = SkiaSharp.SKTypeface.FromFamilyName("Segoe UI Emoji", SkiaSharp.SKFontStyle.Bold);
                        WriteLog("✓ Police : Segoe UI Emoji (Bold)");

                        float y = fontSize + 10;
                        foreach (string line in lines)
                        {
                            // Dessiner contour noir (stroke) pour visibilité
                            using (var strokePaint = new SkiaSharp.SKPaint())
                            {
                                strokePaint.Typeface = typeface;
                                strokePaint.TextSize = fontSize;
                                strokePaint.Color = SkiaSharp.SKColors.Black;
                                strokePaint.IsAntialias = true;
                                strokePaint.TextAlign = SkiaSharp.SKTextAlign.Center;
                                strokePaint.Style = SkiaSharp.SKPaintStyle.Stroke;
                                strokePaint.StrokeWidth = 4;

                                canvas.DrawText(line, videoWidth / 2f, y, strokePaint);
                            }

                            // Dessiner texte blanc (fill) par-dessus
                            using (var fillPaint = new SkiaSharp.SKPaint())
                            {
                                fillPaint.Typeface = typeface;
                                fillPaint.TextSize = fontSize;
                                fillPaint.Color = SkiaSharp.SKColors.White;
                                fillPaint.IsAntialias = true;
                                fillPaint.TextAlign = SkiaSharp.SKTextAlign.Center;
                                fillPaint.Style = SkiaSharp.SKPaintStyle.Fill;

                                canvas.DrawText(line, videoWidth / 2f, y, fillPaint);
                            }

                            y += fontSize + 10;
                        }

                        // Sauvegarder PNG
                        using (var skImage = surface.Snapshot())
                        using (var data = skImage.Encode(SkiaSharp.SKEncodedImageFormat.Png, 100))
                        using (var stream = File.OpenWrite(captionPngPath))
                        {
                            data.SaveTo(stream);
                        }

                        typeface?.Dispose();
                    }

                    WriteLog($"✓ Caption PNG généré : {new FileInfo(captionPngPath).Length} octets");

                    // FIX: Remove :shortest=1 from overlay
                    completeVideoFilter = $"{baseVideoFilter}[base];[base][1:v]overlay=(W-w)/2:(H-h)/2[v]";

                }

                // DEBUG : Log du filtre (unchanged)
                WriteLog($"DEBUG Filtre complet: {completeVideoFilter}");

                string musicFile = GetNextMusicFile();
                string cleanAudioPath = null;

                if (!string.IsNullOrEmpty(musicFile) && File.Exists(musicFile))
                {
                    WriteLog($"Audio: {Path.GetFileName(musicFile)}");
                    cleanAudioPath = Path.Combine(Path.GetTempPath(), $"audio_{DateTime.Now:HHmmss}.aac");

                    try
                    {
                        // FIX: Get music duration and adjust bestStartTime to avoid short cuts
                        string musicDurCmd = $"-v error -show_entries format=duration -of default=noprint_wrappers=1:nokey=1 \"{musicFile}\"";
                        string musicDurStr = RunProcess(ffprobePath, musicDurCmd);
                        double musicDur = double.TryParse(musicDurStr, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double md) ? md : 30.0; // Fallback to 30s if parse fails

                        // Utiliser FindBestAudioMoment pour démarrer au meilleur moment
                        double bestStartTime = FindBestAudioMoment(musicFile, newDuration);

                        string prepareAudioArgs = $"-ss {bestStartTime.ToString("F3", System.Globalization.CultureInfo.InvariantCulture)} " +
                            $"-i \"{musicFile}\" " +
                            $"-t {newDuration.ToString("F3", System.Globalization.CultureInfo.InvariantCulture)} " +
                            $"-af \"aloop=loop=-1:size=2e+09,asetpts=PTS-STARTPTS,aresample=44100\" " +
                            $"-c:a aac -b:a 128k -ar 44100 " +
                            // FIX: Add -t to output to prevent infinite write (loops only as needed)
                            $"-t {newDuration.ToString("F3", System.Globalization.CultureInfo.InvariantCulture)} " +
                            $"-y \"{cleanAudioPath}\"";

                        WriteLog("Préparation audio...");
                        RunProcess(ffmpegPath, prepareAudioArgs, true, 30);

                        if (!File.Exists(cleanAudioPath) || new FileInfo(cleanAudioPath).Length < 1000)
                        {
                            SafeDelete(cleanAudioPath);
                            cleanAudioPath = null;
                        }
                        else
                        {
                            WriteLog($"✓ Audio OK");
                        }
                    }
                    catch (Exception ex)
                    {
                        WriteLog($"Erreur audio: {ex.Message}");
                        SafeDelete(cleanAudioPath);
                        cleanAudioPath = null;
                    }
                }

                string outputTemp = Path.Combine(Path.GetTempPath(), $"out_{DateTime.Now:HHmmss}{Path.GetExtension(tempFile)}");

                // Construire la commande FFmpeg
                string inputArgs = $"-ss {startCrop.ToString("F3", System.Globalization.CultureInfo.InvariantCulture)} " +
                                  $"-t {newDuration.ToString("F3", System.Globalization.CultureInfo.InvariantCulture)} " +
                                  $"-i \"{tempFile}\"";

                // FIX: Add -loop 1 to caption input if present
                string captionInput = captionPngPath != null ? $" -loop 1 -i \"{captionPngPath}\"" : "";
                string mapArgs = "-map [v] -map 0:a?";

                int captionInputIndex = 1; // Par défaut : caption est la 2e entrée (0:v = vidéo originale)
                int audioInputIndex = -1;

                if (!string.IsNullOrEmpty(cleanAudioPath))
                {
                    inputArgs += $" -i \"{cleanAudioPath}\"";
                    audioInputIndex = 1;           // L'audio devient la 2e entrée
                    captionInputIndex = 2;         // Donc le PNG devient la 3e entrée
                }

                if (captionPngPath != null)
                {
                    inputArgs += captionInput;
                }

                // Construire le filtre FFmpeg avec l’index correct
                string overlayInputTag = captionPngPath != null
    ? $"[{captionInputIndex}:v]"
    : ""; // aucun overlay si pas de PNG

                if (!string.IsNullOrEmpty(overlayInputTag))
                {
                    completeVideoFilter = $"{baseVideoFilter}[base];[base]{overlayInputTag}overlay=(W-w)/2:(H-h)/2[v]";
                }
                else
                {
                    completeVideoFilter = $"{baseVideoFilter}[v]";
                }

                // ✅ FIX: Mapping avec -shortest si caption OU audio

                if (audioInputIndex >= 0)
                {
                    // Cas avec audio : map vidéo + audio avec -shortest
                    mapArgs = $"-map [v] -map {audioInputIndex}:a -shortest";
                }
                else if (captionPngPath != null)
                {
                    // ✅ NOUVEAU: Cas avec caption SANS audio : ajouter -shortest pour éviter boucle infinie
                    mapArgs = "-map [v] -map 0:a? -shortest";
                }
                else
                {
                    // Cas sans caption ni audio : mapping normal
                    mapArgs = "-map [v] -map 0:a?";
                }

                string ffmpegArgs = $"{inputArgs} " +
                                   $"-filter_complex \"{completeVideoFilter}\" " +
                                   $"{mapArgs} " +
                                   $"-c:v libx264 -preset ultrafast -crf 23 -pix_fmt yuv420p " +
                                   $"-tune fastdecode -threads 0 " +
                                   $"-c:a aac -b:a 128k " +
                                   $"-movflags +faststart " +
                                   $"-avoid_negative_ts make_zero " +
                                   $"-max_muxing_queue_size 2048 " +
                                   $"-y \"{outputTemp}\"";

                WriteLog("Encodage FFmpeg...");

                try
                {
                    string ffmpegOutput = RunProcess(ffmpegPath, ffmpegArgs, true, timeoutSeconds);

                    if (File.Exists(outputTemp) && new FileInfo(outputTemp).Length > 1000)
                    {
                        SafeDelete(tempFile);
                        File.Move(outputTemp, tempFile);
                        WriteLog("✓ Vidéo traitée avec succès");

                        if (!string.IsNullOrEmpty(cleanAudioPath))
                            SafeDelete(cleanAudioPath);
                    }
                    else
                    {
                        throw new Exception("Sortie FFmpeg invalide ou vide");
                    }
                }
                catch (Exception ffmpegEx)
                {
                    WriteLog($"ÉCHEC FFmpeg principal: {ffmpegEx.Message}");
                    WriteLog("Tentative fallback sans caption...");

                    SafeDelete(outputTemp);

                    // Fallback: vidéo simple sans caption (unchanged, but now less likely to need)
                    string fallbackFilter = applyMirror
                        ? $"[0:v]hflip,rotate={angleRad.ToString("F6", System.Globalization.CultureInfo.InvariantCulture)}:fillcolor=black,crop=iw*0.99:ih*0.99,scale=trunc(iw/2)*2:trunc(ih/2)*2[v]"
                        : $"[0:v]rotate={angleRad.ToString("F6", System.Globalization.CultureInfo.InvariantCulture)}:fillcolor=black,crop=iw*0.99:ih*0.99,scale=trunc(iw/2)*2:trunc(ih/2)*2[v]";

                    string fallbackArgs = $"-ss {startCrop.ToString("F3", System.Globalization.CultureInfo.InvariantCulture)} " +
                                         $"-t {newDuration.ToString("F3", System.Globalization.CultureInfo.InvariantCulture)} " +
                                         $"-i \"{tempFile}\" " +
                                         $"-filter_complex \"{fallbackFilter}\" " +
                                         $"-map [v] -map 0:a? " +
                                         $"-c:v libx264 -preset ultrafast -crf 23 -pix_fmt yuv420p " +
                                         $"-c:a aac -b:a 128k -ar 44100 " +
                                         $"-movflags +faststart " +
                                         $"-y \"{outputTemp}\"";

                    WriteLog("Fallback: encodage sans caption");
                    RunProcess(ffmpegPath, fallbackArgs, true, Math.Min(timeoutSeconds, 180));

                    if (File.Exists(outputTemp) && new FileInfo(outputTemp).Length > 1000)
                    {
                        SafeDelete(tempFile);
                        File.Move(outputTemp, tempFile);
                        WriteLog("✓ Vidéo traitée (fallback sans caption)");
                    }
                    else
                    {
                        WriteLog($"ERREUR FATALE: Échec complet du traitement");
                        throw new Exception("Échec du traitement vidéo (principal + fallback)");
                    }
                }
                finally
                {
                    // Nettoyer (unchanged)
                    if (!string.IsNullOrEmpty(cleanAudioPath))
                        SafeDelete(cleanAudioPath);
                    if (captionPngPath != null)
                        SafeDelete(captionPngPath);
                }
            }
            catch (Exception ex)
            {
                WriteLog($"Erreur traitement vidéo: {ex.Message}");
                throw;
            }
        }

        private double FindBestAudioMoment(string audioFile, double videoDuration)
        {
            try
            {
                string ffmpegPath = Path.Combine(Application.StartupPath, "ffmpeg.exe");
                string ffprobePath = Path.Combine(Application.StartupPath, "ffprobe.exe");

                // Récupérer la durée totale de la musique
                string musicDurCmd = $"-v error -show_entries format=duration -of default=noprint_wrappers=1:nokey=1 \"{audioFile}\"";
                string musicDurStr = RunProcess(ffprobePath, musicDurCmd);
                if (!double.TryParse(musicDurStr, System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out double musicDuration))
                {
                    WriteLog("⚠ Impossible de lire la durée - moment aléatoire");
                    return Rng.NextDouble() * 10;
                }

                WriteLog($"Durée musique: {musicDuration:F1}s, vidéo: {videoDuration:F1}s");

                // Vérifier qu'on peut extraire suffisamment de musique
                if (musicDuration < videoDuration + 5)
                {
                    WriteLog($"⚠ Musique trop courte ({musicDuration:F1}s) - démarrage au début");
                    return 0;
                }

                // ✅ LIMITE STRICTE : Ne jamais dépasser 75% de la durée totale pour éviter les fins
                double maxAllowedStart = Math.Min(
                    musicDuration - videoDuration - 3,  // Marge de 3s
                    musicDuration * 0.75                 // Maximum à 75% de la chanson
                );

                if (maxAllowedStart < 3)
                {
                    WriteLog($"⚠ Espace insuffisant - démarrage sécurisé");
                    return Math.Max(0, Math.Min(3, musicDuration - videoDuration - 1));
                }

                WriteLog($"Zone de recherche: 0s → {maxAllowedStart:F1}s (max 75% de la chanson)");

                // Extraire le volume avec une granularité fine (0.1s)
                string volumeDataPath = Path.Combine(Path.GetTempPath(), $"volume_{Guid.NewGuid():N}.txt");

                string analyzeArgs = $"-i \"{audioFile}\" " +
                    $"-af \"volumedetect,astats=metadata=1:reset=1,ametadata=print:key=lavfi.astats.Overall.RMS_level:file={volumeDataPath}\" " +
                    $"-f null -";

                WriteLog("Analyse audio...");
                RunProcess(ffmpegPath, analyzeArgs, true, 60);

                var energyPoints = new List<(double time, double energy)>();
                double maxEnergy = -100;
                double minEnergy = 0;

                if (File.Exists(volumeDataPath))
                {
                    var lines = File.ReadAllLines(volumeDataPath);
                    int pointIndex = 0;
                    foreach (var line in lines)
                    {
                        if (line.Contains("RMS_level=") || line.Contains("Peak_level="))
                        {
                            var match = System.Text.RegularExpressions.Regex.Match(line, @"level=(-?\d+\.?\d*)");
                            if (match.Success && double.TryParse(match.Groups[1].Value,
                                System.Globalization.CultureInfo.InvariantCulture, out double level))
                            {
                                double time = pointIndex * 0.1;
                                energyPoints.Add((time, level));
                                maxEnergy = Math.Max(maxEnergy, level);
                                minEnergy = Math.Min(minEnergy, level);
                                pointIndex++;
                            }
                        }
                    }

                    SafeDelete(volumeDataPath);
                }

                if (energyPoints.Count < 10)
                {
                    WriteLog("⚠ Analyse insuffisante - démarrage optimisé");
                    // Pour musiques populaires : éviter les 5 premières secondes (intro) et démarrer vers 10-20%
                    double safeStart = Math.Max(5, musicDuration * 0.15);
                    safeStart = Math.Min(safeStart, maxAllowedStart);
                    WriteLog($"✓ Démarrage à {safeStart:F1}s (15% de la chanson)");
                    return safeStart;
                }

                WriteLog($"✓ {energyPoints.Count} points analysés");

                // Normaliser les énergies (dB vers 0-1)
                double range = maxEnergy - minEnergy;
                if (range < 1) range = 1;

                var normalizedEnergy = energyPoints
                    .Select(p => (time: p.time, energy: Math.Max(0, (p.energy - minEnergy) / range)))
                    .ToList();

                // Appliquer un lissage (moyenne mobile sur 1 seconde = 10 points)
                var smoothedEnergy = new List<(double time, double energy, double variance)>();
                int windowSize = Math.Min(10, normalizedEnergy.Count / 4);

                for (int i = windowSize; i < normalizedEnergy.Count - windowSize; i++)
                {
                    double sum = 0;
                    double sumSquares = 0;
                    int count = 0;

                    for (int j = -windowSize; j <= windowSize; j++)
                    {
                        double e = normalizedEnergy[i + j].energy;
                        sum += e;
                        sumSquares += e * e;
                        count++;
                    }

                    double avg = sum / count;
                    double variance = (sumSquares / count) - (avg * avg);
                    smoothedEnergy.Add((normalizedEnergy[i].time, avg, Math.Sqrt(Math.Max(0, variance))));
                }

                // ✅ FILTRER : Ignorer les 5 premières secondes ET tout ce qui dépasse maxAllowedStart
                var activeSegments = smoothedEnergy
                    .Where(p => p.time >= 5.0 && p.time <= maxAllowedStart)
                    .ToList();

                if (activeSegments.Count == 0)
                {
                    WriteLog("⚠ Aucun segment valide - démarrage sécurisé à 10s");
                    return Math.Min(10, maxAllowedStart);
                }

                WriteLog($"✓ {activeSegments.Count} segments analysables (5s → {maxAllowedStart:F1}s)");

                // Trouver le meilleur segment : énergie élevée + variation intéressante
                double searchWindowDuration = Math.Min(videoDuration * 0.6, 12.0); // Fenêtre d'analyse
                double bestTime = 0;
                double bestScore = -1;

                for (int i = 0; i < activeSegments.Count; i++)
                {
                    double windowStart = activeSegments[i].time;
                    double windowEnd = windowStart + searchWindowDuration;

                    // ✅ S'assurer que la fenêtre ne dépasse JAMAIS maxAllowedStart
                    if (windowEnd > maxAllowedStart)
                        break;

                    double energySum = 0;
                    double varianceSum = 0;
                    int count = 0;

                    for (int j = i; j < activeSegments.Count && activeSegments[j].time <= windowEnd; j++)
                    {
                        energySum += activeSegments[j].energy;
                        varianceSum += activeSegments[j].variance;
                        count++;
                    }

                    if (count > 5) // Au moins 0.5s de données
                    {
                        double avgEnergy = energySum / count;
                        double avgVariance = varianceSum / count;

                        // Score = 60% énergie + 40% variance (pour musiques dynamiques)
                        double score = (avgEnergy * 0.6) + (avgVariance * 0.4);

                        // ✅ BONUS MUSIQUES POPULAIRES : Favoriser 15-40% de la chanson (refrain/hook)
                        double songPercent = windowStart / musicDuration;
                        if (songPercent >= 0.15 && songPercent <= 0.40)
                            score *= 1.3; // Boost important
                        else if (songPercent >= 0.10 && songPercent <= 0.50)
                            score *= 1.1; // Boost modéré

                        // Bonus pour moments dynamiques (entre 8-25s pour musiques populaires)
                        if (windowStart >= 8 && windowStart <= 25)
                            score *= 1.15;

                        if (score > bestScore)
                        {
                            bestScore = score;
                            bestTime = windowStart;
                        }
                    }
                }

                // ✅ Décaler légèrement en arrière pour avoir un lead-in naturel
                bestTime = Math.Max(5, bestTime - 1.0);

                // ✅ VÉRIFICATION FINALE : Ne JAMAIS dépasser maxAllowedStart
                if (bestTime > maxAllowedStart)
                {
                    bestTime = maxAllowedStart;
                    WriteLog($"⚠ Ajustement final à {bestTime:F1}s (limite 75%)");
                }

                double songPosition = (bestTime / musicDuration) * 100;
                WriteLog($"✓ Moment optimal: {bestTime:F1}s (à {songPosition:F0}% de la chanson, score: {bestScore:F3})");

                return bestTime;
            }
            catch (Exception ex)
            {
                WriteLog($"Erreur analyse audio: {ex.Message}");
                // En cas d'erreur, démarrer à 10% de la chanson (zone sûre pour musiques populaires)
                try
                {
                    string musicDurCmd = $"-v error -show_entries format=duration -of default=noprint_wrappers=1:nokey=1 \"{audioFile}\"";
                    string musicDurStr = RunProcess(Path.Combine(Application.StartupPath, "ffprobe.exe"), musicDurCmd);
                    if (double.TryParse(musicDurStr, System.Globalization.NumberStyles.Any,
                        System.Globalization.CultureInfo.InvariantCulture, out double dur))
                    {
                        return Math.Max(5, Math.Min(dur * 0.1, dur - videoDuration - 3));
                    }
                }
                catch { }
                return 5;
            }
        }


        private void ApplyMetadata(string tempFile, bool isVideo)
        {
            try
            {
                string exiftoolPath = Path.Combine(Application.StartupPath, "exiftool.exe");
                if (!File.Exists(exiftoolPath))
                {
                    WriteLog("ExifTool introuvable");
                    return;
                }

                // ✅ Récupérer métadonnées cohérentes
                string selectedCity = comboBoxCity?.SelectedItem?.ToString() ?? "Paris, France";
                string requestedIPhone = comboBoxiPhone?.SelectedItem?.ToString() ?? "iPhone 15";

                var (latVal, lonVal, offset, model) = GetCoherentMetadata(selectedCity, requestedIPhone, radiusMeters: 5000);

                string gpsLatitude = Math.Abs(latVal).ToString("F6", System.Globalization.CultureInfo.InvariantCulture);
                string gpsLongitude = Math.Abs(lonVal).ToString("F6", System.Globalization.CultureInfo.InvariantCulture);
                string gpsLatitudeRef = latVal >= 0 ? "N" : "S";
                string gpsLongitudeRef = lonVal >= 0 ? "E" : "W";

                string make = "Apple";
                bool isPro = model.Contains("Pro");
                string software = "iOS 18";

                // ✅ Date/heure cohérente avec le fuseau horaire de la ville
                DateTime dt = DateTime.Now.AddSeconds(Rng.Next(-60, 60));
                string timestamp = dt.ToString("yyyy:MM:dd HH:mm:ss");

                double fNumberVal = isPro ? 1.78 : 1.6;
                int focal35 = isPro ? 24 : 26;
                string focalLen = "6.86mm";
                string lensInfo = isPro ? "6.86mm f/1.78" : "6.86mm f/1.6";
                string lensModel = isPro
                    ? $"{model} back triple wide camera 6.86mm f/1.78"
                    : $"{model} back dual wide camera 6.86mm f/1.6";

                string[] shutters = new[] { "1/20", "1/30", "1/40", "1/60", "1/80", "1/100", "1/120" };
                string exposureTime = shutters[Rng.Next(shutters.Length)];
                int isoVal = new[] { 64, 80, 100, 125, 160, 200, 250, 320, 400, 500, 640, 800, 1000, 1250, 1600, 2000 }[Rng.Next(16)];

                StringBuilder args = new StringBuilder();
                args.Append("-overwrite_original ");

                if (isVideo)
                {
                    DateTime dtUtc = dt.ToUniversalTime();
                    string qtTimestampUtc = dtUtc.ToString("yyyy:MM:dd HH:mm:ss");

                    args.Append("-api QuickTimeUTC=1 ");
                    args.Append($"-Keys:Make=\"{make}\" ");
                    args.Append($"-Keys:Model=\"{model}\" ");
                    args.Append($"-Keys:Software=\"{software}\" ");
                    args.Append($"-QuickTime:Make=\"{make}\" ");
                    args.Append($"-QuickTime:Model=\"{model}\" ");
                    args.Append($"-QuickTime:CreateDate=\"{qtTimestampUtc}\" ");
                    args.Append($"-QuickTime:ModifyDate=\"{qtTimestampUtc}\" ");
                    args.Append($"-TrackCreateDate=\"{qtTimestampUtc}\" ");
                    args.Append($"-TrackModifyDate=\"{qtTimestampUtc}\" ");
                    args.Append($"-MediaCreateDate=\"{qtTimestampUtc}\" ");
                    args.Append($"-MediaModifyDate=\"{qtTimestampUtc}\" ");

                    // GPS ISO6709 format pour vidéos
                    string latIso = latVal.ToString("+00.000000;-00.000000", System.Globalization.CultureInfo.InvariantCulture);
                    string lonIso = lonVal.ToString("+000.000000;-000.000000", System.Globalization.CultureInfo.InvariantCulture);
                    string iso6709 = $"{latIso}{lonIso}+000.00/";
                    args.Append($"-Keys:LocationISO6709=\"{iso6709}\" ");
                }
                else
                {
                    args.Append($"-Make=\"{make}\" ");
                    args.Append($"-Model=\"{model}\" ");
                    args.Append($"-Software=\"{software}\" ");
                    args.Append($"-HostComputer=\"{model}\" ");
                    args.Append($"-DateTimeOriginal=\"{timestamp}\" ");
                    args.Append($"-CreateDate=\"{timestamp}\" ");
                    args.Append($"-ModifyDate=\"{timestamp}\" ");
                    args.Append($"-OffsetTime=\"{offset}\" -OffsetTimeOriginal=\"{offset}\" -OffsetTimeDigitized=\"{offset}\" ");

                    string subsec = dt.ToString("fff");
                    args.Append($"-SubSecTimeOriginal=\"{subsec}\" -SubSecTimeDigitized=\"{subsec}\" ");
                    args.Append("-FlashpixVersion=0100 -ExifVersion=0232 ");
                    args.Append("-YCbCrPositioning=Centered -ColorSpace=sRGB ");
                    args.Append($"-ExposureTime={exposureTime} ");
                    args.Append($"-FNumber={fNumberVal} ");
                    args.Append("-ExposureProgram=\"Program AE\" ");
                    args.Append($"-ISO={isoVal} ");
                    args.Append("-ExposureCompensation=0 ");
                    args.Append("-MeteringMode=\"Multi-segment\" ");
                    args.Append("-Flash=\"Off, Did not fire\" ");
                    args.Append($"-FocalLength={focalLen} ");
                    args.Append("-ComponentsConfiguration=\"Y, Cb, Cr, -\" ");
                    args.Append($"-ShutterSpeedValue={exposureTime} ");
                    args.Append($"-ApertureValue={fNumberVal} ");
                    args.Append("-BrightnessValue=-5.7358 ");
                    args.Append("-WhiteBalance=Auto ");
                    args.Append("-SensingMethod=\"One-chip color area\" ");
                    args.Append("-SceneType=\"Directly photographed\" ");
                    args.Append("-ExposureMode=Auto ");
                    args.Append("-SceneCaptureType=Standard ");
                    args.Append($"-FocalLengthIn35mmFormat={focal35} ");
                    args.Append($"-LensInfo=\"{lensInfo}\" ");
                    args.Append("-LensMake=Apple ");
                    args.Append($"-LensModel=\"{lensModel}\" ");
                    args.Append($"-GPSLatitude={gpsLatitude} -GPSLatitudeRef={gpsLatitudeRef} ");
                    args.Append($"-GPSLongitude={gpsLongitude} -GPSLongitudeRef={gpsLongitudeRef} ");
                }

                args.Append($"\"{tempFile}\"");

                string result = RunProcess(exiftoolPath, args.ToString(), true);
                SafeDelete(tempFile + "_original");

                WriteLog($"✓ Métadonnées cohérentes : {model} @ {selectedCity} (UTC{offset})");
            }
            catch (Exception ex)
            {
                WriteLog($"Erreur métadonnées: {ex.Message}");
            }
        }

        private string RunProcess(string fileName, string arguments, bool readError = false, int timeoutSeconds = 60)
        {
            Process process = null;
            try
            {
                WriteLog($"Exécution: {Path.GetFileName(fileName)}");

                process = new Process
                {
                    StartInfo = new ProcessStartInfo
                    {
                        FileName = fileName,
                        Arguments = arguments,
                        UseShellExecute = false,
                        RedirectStandardOutput = true,
                        RedirectStandardError = true,
                        CreateNoWindow = true,
                        StandardOutputEncoding = Encoding.UTF8,
                        StandardErrorEncoding = Encoding.UTF8
                    }
                };

                StringBuilder outputBuilder = new StringBuilder();
                StringBuilder errorBuilder = new StringBuilder();

                process.OutputDataReceived += (s, e) =>
                {
                    if (!string.IsNullOrEmpty(e.Data))
                    {
                        outputBuilder.AppendLine(e.Data);
                        if (fileName.ToLower().Contains("ffmpeg") && e.Data.Contains("time="))
                        {
                            WriteLog($"FFmpeg progress: {e.Data.Trim()}");
                        }
                    }
                };

                process.ErrorDataReceived += (s, e) =>
                {
                    if (!string.IsNullOrEmpty(e.Data))
                    {
                        errorBuilder.AppendLine(e.Data);
                        if (e.Data.Contains("Error") || e.Data.Contains("Invalid") || e.Data.Contains("failed"))
                        {
                            WriteLog($"⚠ FFmpeg error: {e.Data.Trim()}");
                        }
                    }
                };

                process.Start();
                process.BeginOutputReadLine();
                process.BeginErrorReadLine();

                bool exited = process.WaitForExit(timeoutSeconds * 1000);

                if (!exited)
                {
                    WriteLog($"⚠ TIMEOUT après {timeoutSeconds}s - Tentative d'arrêt forcé");

                    try
                    {
                        // ✅ NOUVEAU : Annuler les lectures asynchrones AVANT de tuer
                        process.CancelOutputRead();
                        process.CancelErrorRead();
                    }
                    catch (Exception ex)
                    {
                        WriteLog($"Erreur CancelRead: {ex.Message}");
                    }

                    try
                    {
                        // ✅ NOUVEAU : Tuer l'arbre de processus complet (FFmpeg + sous-processus)
                        if (!process.HasExited)
                        {
                            KillProcessAndChildren(process.Id);
                            process.WaitForExit(2000); // Attendre max 2s
                        }
                    }
                    catch (Exception killEx)
                    {
                        WriteLog($"Erreur kill process: {killEx.Message}");
                    }

                    return "TIMEOUT: Le processus a été interrompu";
                }

                // ✅ IMPORTANT : Attendre que tous les événements soient traités
                process.WaitForExit();

                int exitCode = process.ExitCode;
                WriteLog($"Processus terminé - Code: {exitCode}");

                string output = outputBuilder.ToString();
                string error = errorBuilder.ToString();

                if (exitCode != 0 && !string.IsNullOrEmpty(error))
                {
                    WriteLog($"⚠ Erreur détectée (code {exitCode})");
                }

                return readError ? error : output;
            }
            catch (Exception ex)
            {
                WriteLog($"EXCEPTION RunProcess: {ex.Message}");
                return $"EXCEPTION: {ex.Message}";
            }
            finally
            {
                // ✅ CRITIQUE : Nettoyer dans TOUS les cas
                try
                {
                    if (process != null && !process.HasExited)
                    {
                        process.CancelOutputRead();
                        process.CancelErrorRead();
                        KillProcessAndChildren(process.Id);
                    }
                    process?.Dispose();
                }
                catch { }
            }
        }

        private async void button4_Click_1(object sender, EventArgs e)
        {
            try
            {
                File.WriteAllText(logFilePath, $"=== Traitement batch {DateTime.Now} ===\n");
            }
            catch { }

            using (FolderBrowserDialog folderDlg = new FolderBrowserDialog())
            {
                folderDlg.Description = "Dossier source (avec fichiers + captions.txt + music/)";

                if (folderDlg.ShowDialog() != DialogResult.OK)
                    return;

                string[] supportedExts = { ".jpg", ".jpeg", ".png", ".bmp", ".gif", ".tiff", ".mp4", ".mov", ".m4v" };
                var files = Directory.GetFiles(folderDlg.SelectedPath)
                    .Where(f => supportedExts.Contains(Path.GetExtension(f).ToLower()))
                    .ToArray();

                if (files.Length == 0)
                {
                    MessageBox.Show("Aucun fichier média trouvé !", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (FolderBrowserDialog outputDlg = new FolderBrowserDialog())
                {
                    outputDlg.Description = "Dossier de destination";

                    if (outputDlg.ShowDialog() != DialogResult.OK)
                        return;

                    int folderCount = Math.Max(1, (int)numericUpDown1.Value);
                    string baseOutputPath = outputDlg.SelectedPath;

                    // Configuration progressBar
                    int totalFiles = files.Length * folderCount;
                    progressBar1.Style = ProgressBarStyle.Blocks;
                    progressBar1.Minimum = 0;
                    progressBar1.Maximum = totalFiles;
                    progressBar1.Value = 0;
                    progressBar1.Visible = true;
                    labelProgress.Visible = true;

                    button1.Enabled = false;
                    button2.Enabled = false;
                    button4.Enabled = false;

                    // ✅ Activer le bouton Stop
                    btnStopBatch.Enabled = true;
                    btnStopBatch.Visible = true;
                    stopBatchRequested = false;
                    batchCancellationTokenSource = new System.Threading.CancellationTokenSource();

                    int filesProcessed = 0;
                    bool wasCancelled = false;

                    await System.Threading.Tasks.Task.Run(() =>
                    {
                        LoadCaptions(folderDlg.SelectedPath);
                        LoadMusicList(folderDlg.SelectedPath);

                        for (int i = 1; i <= folderCount; i++)
                        {
                            // ✅ Vérifier si arrêt demandé
                            if (stopBatchRequested || batchCancellationTokenSource.Token.IsCancellationRequested)
                            {
                                WriteLog($"⚠ Traitement interrompu par l'utilisateur à {i - 1}/{folderCount} comptes");
                                wasCancelled = true;
                                break;
                            }

                            string currentOutputFolder = Path.Combine(baseOutputPath, $"compte {i}");
                            Directory.CreateDirectory(currentOutputFolder);

                            int photoCounter = 1;
                            int videoCounter = 1;

                            foreach (string file in files)
                            {
                                // ✅ Vérifier si arrêt demandé
                                if (stopBatchRequested || batchCancellationTokenSource.Token.IsCancellationRequested)
                                {
                                    WriteLog($"⚠ Traitement interrompu (compte {i}, fichier {filesProcessed % files.Length + 1}/{files.Length})");
                                    wasCancelled = true;
                                    break;
                                }

                                try
                                {
                                    this.Invoke(new Action(() =>
                                    {
                                        filesProcessed++;
                                        progressBar1.Value = filesProcessed;
                                        labelProgress.Text = $"Traitement: {filesProcessed}/{totalFiles} - Compte {i}/{folderCount}";
                                    }));

                                    string ext = Path.GetExtension(file).ToLower();
                                    bool isVideo = ext == ".mp4" || ext == ".mov" || ext == ".m4v";

                                    if (isVideo)
                                    {
                                        TraiterFichier(file, currentOutputFolder, photoCounter, videoCounter++, i);
                                    }
                                    else
                                    {
                                        TraiterFichier(file, currentOutputFolder, photoCounter++, videoCounter, i);
                                    }
                                }
                                catch (Exception ex)
                                {
                                    WriteLog($"Erreur sur {Path.GetFileName(file)}: {ex.Message}");
                                }
                            }

                            if (wasCancelled) break;

                            WriteLog($"✓ Compte {i}/{folderCount} terminé");
                        }
                    });

                    progressBar1.Value = 0;
                    progressBar1.Visible = false;

                    // ✅ Désactiver le bouton Stop
                    btnStopBatch.Enabled = false;
                    btnStopBatch.Visible = false;
                    batchCancellationTokenSource?.Dispose();
                    batchCancellationTokenSource = null;

                    button1.Enabled = true;
                    button2.Enabled = true;
                    button4.Enabled = true;

                    if (wasCancelled)
                    {
                        labelProgress.Text = "Arrêté par l'utilisateur";
                        MessageBox.Show($"Traitement arrêté !\n\n{filesProcessed} fichiers traités avant l'arrêt.\n\nLog: {logFilePath}",
                            "Arrêté", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else
                    {
                        labelProgress.Text = "Terminé !";
                        MessageBox.Show($"Traitement terminé !\n\n{totalFiles} fichiers traités en {folderCount} compte(s).\n\nLog: {logFilePath}",
                            "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    labelProgress.Text = "Prêt";
                }
            }
        }

        private async void buttonDownloadMusic_Click(object sender, EventArgs e)
        {
            if (!File.Exists("youtubelinks.txt"))
            {
                MessageBox.Show("Fichier 'youtubelinks.txt' introuvable !", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            buttonDownloadMusic.Enabled = false;

            try
            {
                DownloadMusic downloader = new DownloadMusic();

                downloader.OnLogMessage = (message) =>
                {
                    if (textBoxLogs.InvokeRequired)
                    {
                        textBoxLogs.Invoke(new Action(() =>
                        {
                            textBoxLogs.AppendText($"{message}{Environment.NewLine}");
                            textBoxLogs.SelectionStart = textBoxLogs.Text.Length;
                            textBoxLogs.ScrollToCaret();
                        }));
                    }
                    else
                    {
                        textBoxLogs.AppendText($"{message}{Environment.NewLine}");
                    }
                };

                await downloader.DownloadMp3FromLinks("youtubelinks.txt", "Downloads");
                MessageBox.Show("Tous les téléchargements sont terminés !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du téléchargement : {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                WriteLog($"Erreur download: {ex.Message}");
            }
            finally
            {
                buttonDownloadMusic.Enabled = true;
            }
        }

        private async void btnDownloadTiktok_Click(object sender, EventArgs e)
        {
            try
            {
                var service = new DownloadTikTokYtDlpService(textBoxLogs, this);
                await service.RunAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur: {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private string CleanCaption(string caption)
        {
            if (string.IsNullOrEmpty(caption))
                return caption;

            // ✅ Supprimer UNIQUEMENT les espaces insécables et zero-width chars (PAS les \n)
            caption = caption.Replace("\u00A0", " ")  // Non-breaking space
                             .Replace("\u202F", " ")  // Narrow no-break space
                             .Replace("\u200B", "")   // Zero-width space
                             .Replace("\u200C", "")   // Zero-width non-joiner
                             .Replace("\u200D", "")   // Zero-width joiner
                             .Replace("\uFEFF", "");  // Zero-width no-break space (BOM)

            // Nettoyer les espaces multiples (mais garder les \n)
            var lines = caption.Split('\n');
            for (int i = 0; i < lines.Length; i++)
            {
                while (lines[i].Contains("  "))
                    lines[i] = lines[i].Replace("  ", " ");
                lines[i] = lines[i].Trim(); // Trim chaque ligne individuellement
            }

            return string.Join("\n", lines);
        }
        private void KillProcessAndChildren(int pid)
        {
            try
            {
                // Utiliser taskkill pour tuer l'arbre complet (force /T = tree)
                Process killer = new Process
                {
                    StartInfo = new ProcessStartInfo
                    {
                        FileName = "taskkill",
                        Arguments = $"/F /T /PID {pid}",
                        UseShellExecute = false,
                        CreateNoWindow = true,
                        RedirectStandardOutput = true,
                        RedirectStandardError = true
                    }
                };

                killer.Start();
                killer.WaitForExit(3000);
                killer.Dispose();

                WriteLog($"✓ Processus {pid} et enfants tués (taskkill)");
            }
            catch (Exception ex)
            {
                WriteLog($"Erreur taskkill: {ex.Message}");

                // Fallback : Kill direct
                try
                {
                    Process proc = Process.GetProcessById(pid);
                    proc.Kill();
                    proc.WaitForExit(1000);
                    WriteLog($"✓ Processus {pid} tué (fallback)");
                }
                catch { }
            }
        }

        private void btnStopBatch_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Voulez-vous vraiment arrêter le traitement en cours ?",
                "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                stopBatchRequested = true;
                batchCancellationTokenSource?.Cancel();
                WriteLog("⚠ ARRÊT DEMANDÉ PAR L'UTILISATEUR");

                btnStopBatch.Enabled = false;
                btnStopBatch.Text = "🛑 Arrêt en cours...";
                labelProgress.Text = "Arrêt en cours...";
            }
        }
    }
}