using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.Integration;
using _10OcakRASAT.Managers;
using _10OcakRASAT.Panels;
using System.IO;

namespace _10OcakRASAT
{
    public partial class Form1 : Form
    {
        private ElementHost? _elementHostA;
        private UserControl1? _wpfControlA;
        private DragDropPanelManager? _dragDropManager;
        private TelemetryManager? _telemetryManager;
        private TestDataWriter? _testDataWriter;
        private CsvTelemetryReader? _csvReader;
        
        // Seçilen CSV dosya yolu
        private string _currentCsvPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            "TMUY2026_6334_TLM.csv"
        );

        public Form1()
        {
            InitializeComponent();
            InitializeTelemetryManager();
            InitializeTestDataWriter();
            InitializeCsvReader();
            // Buton özelleştirmeleri artık Designer.cs'de
            InitializeDragDropManager();
        }


        // Telemetri yöneticisini başlatır (Read) 
        private void InitializeTelemetryManager()
        {
            var labels = new Dictionary<string, Label>
            {
                { "Basinc", lblBasincValue },
                { "Yukseklik", lblYukseklikValue },
                { "InisHizi", lblInisHiziValue },
                { "Sicaklik", lblSicaklikValue },
                { "Pil", lblPilValue },
                { "GpsLat", lblGpsLatValue },
                { "GpsLon", lblGpsLonValue },
                { "Pitch", lblPitchValue },
                { "Roll", lblRollValue },
                { "Yaw", lblYawValue }
            };

            _telemetryManager = new TelemetryManager(labels);
            
            // PanelFactory'ye TelemetryManager'ı ver
            PanelFactory.SetTelemetryManager(_telemetryManager);
        }

        // Test veri yazıcısını başlatır (Write - sadece test için)
        // Artık doğrudan TelemetryManager'a bağlamıyoruz, CSV üzerinden okuyacağız
        private void InitializeTestDataWriter()
        {
            _testDataWriter = new TestDataWriter(_currentCsvPath);
            // Event bağlantısı kaldırıldı - CSV üzerinden okuyacağız
        }

        /// <summary>
        /// CSV okuyucuyu başlatır (Read - gerçek veri kaynağı)
        /// Otomatik başlatılmaz, Dosya Oku butonu ile manuel başlatılır
        /// </summary>
        private void InitializeCsvReader()
        {
            _csvReader = new CsvTelemetryReader(_currentCsvPath);
            _csvReader.OnNewDataRead += (data) =>
            {
                _telemetryManager?.ProcessData(data);
            };
            // Otomatik başlatma kaldırıldı - Dosya Oku butonu ile başlatılacak
        }

        ///  
        /// Sürükle-bırak panel yöneticisini başlatır
        
        private void InitializeDragDropManager()
        {
            var targetContainers = new List<GroupBox>
            {
                gbMainScreen,
                gbCellA,
                gbCellB,
                gbCellC,
                gbCellD,
                gbCellE,
                gbCellF,
                gbCellG,
                gbCellH
            };

            _dragDropManager = new DragDropPanelManager(panelListBox, targetContainers);
        }



        private void BtnGenerator_Click(object? sender, EventArgs e)
        {
            if (_testDataWriter == null) return;

            if (_testDataWriter.IsRunning)
            {
                _testDataWriter.Stop();
                btnGenerator.Text = "▶ Generator";
                btnGenerator.BackColor = Color.FromArgb(0, 100, 80);
            }
            else
            {
                _testDataWriter.Start();
                btnGenerator.Text = "⏹ Durdur";
                btnGenerator.BackColor = Color.FromArgb(200, 50, 50);
            }
        }

        private void BtnFileRead_Click(object? sender, EventArgs e)
        {
            // CSV Reader'ı başlat ve dosyayı oku
            if (_csvReader != null)
            {
                // Önce durdur (eğer çalışıyorsa)
                _csvReader.Stop();
                
                // Geçmişi temizle
                _csvReader.Reset();
                _telemetryManager?.ClearHistory();
                
                // Yeniden başlat ve oku
                _csvReader.Start();
                
                MessageBox.Show(
                    "✅ CSV dosyası okunuyor...\n" +
                    $"📂 Dosya: {Path.GetFileName(_currentCsvPath)}\n" +
                    $"📍 Konum: {Path.GetDirectoryName(_currentCsvPath)}\n\n" +
                    "💡 Veriler ekrana basılıyor!",
                    "Dosya Okuma",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(
                    "❌ CSV okuyucu başlatılamadı!",
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void BtnAction2_Click(object? sender, EventArgs e)
        {
            // Dosya Sil butonu - CSV dosyasını ve Firebase verisini siler
            var result = MessageBox.Show(
                "⚠️ Tüm veriler silinecek!\n\n" +
                $"📂 CSV Dosyası: {Path.GetFileName(_currentCsvPath)}\n" +
                "🔥 Firebase Veritabanı: telemetry/latest\n\n" +
                "Tüm kayıtlar silinecek. Emin misiniz?",
                "Verileri Sil",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    // CSV Reader'ı durdur
                    _csvReader?.Stop();
                    
                    // CSV dosyasını sil
                    bool csvDeleted = false;
                    if (File.Exists(_currentCsvPath))
                    {
                        File.Delete(_currentCsvPath);
                        csvDeleted = true;
                    }
                    
                    // Firebase verisini sil
                    bool firebaseDeleted = await FirebaseManager.Instance.DeleteTelemetryDataAsync();
                    
                    // Ekranı temizle
                    _telemetryManager?.ClearHistory();
                    
                    string message = "✅ Silme işlemi tamamlandı!\n\n";
                    message += csvDeleted ? "📂 CSV dosyası silindi.\n" : "📂 CSV dosyası bulunamadı.\n";
                    message += firebaseDeleted ? "🔥 Firebase verisi silindi.\n" : "🔥 Firebase silme başarısız (credentials yok veya hata).\n";
                    message += "\n💡 Yeni bir başlangıç için Generator'ı başlatabilirsiniz.";
                    
                    MessageBox.Show(message, "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        $"❌ Silme işlemi başarısız!\n\n{ex.Message}",
                        "Hata",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private void BtnFilePath_Click(object? sender, EventArgs e)
        {
            // Dosya Yolu seçme butonu
            using (var openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Title = "CSV Dosyası Seç";
                openFileDialog.Filter = "CSV Dosyaları (*.csv)|*.csv|Tüm Dosyalar (*.*)|*.*";
                openFileDialog.InitialDirectory = Path.GetDirectoryName(_currentCsvPath) ?? Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                openFileDialog.FileName = Path.GetFileName(_currentCsvPath);
                openFileDialog.CheckFileExists = false; // Yeni dosya oluşturulabilir

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    // Eski reader'ı durdur
                    _csvReader?.Stop();
                    
                    // Yeni yolu kaydet
                    _currentCsvPath = openFileDialog.FileName;
                    
                    // CSV Reader'ı güncelle
                    InitializeCsvReader();
                    
                    // Generator'ı (TestDataWriter) güncelle
                    _testDataWriter?.UpdateFilePath(_currentCsvPath);
                    
                    MessageBox.Show(
                        "✅ Dosya yolu güncellendi!\n\n" +
                        $"📂 Yeni Dosya: {Path.GetFileName(_currentCsvPath)}\n" +
                        $"📍 Konum: {Path.GetDirectoryName(_currentCsvPath)}\n\n" +
                        "💡 Generator ve Dosya Oku bu yolu kullanacak.",
                        "Dosya Yolu",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
        }

        ///  
        /// Panel A'ya WPF kontrolü yerleştirir (isteğe bağlı)
        
        private void InitializeElementHostInA()
        {
            if (gbCellA == null) return;

            _elementHostA = new ElementHost
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent
            };

            _wpfControlA = new UserControl1();
            _elementHostA.Child = _wpfControlA;
            gbCellA.Controls.Add(_elementHostA);
            _elementHostA.BringToFront();
        }
    }
}
