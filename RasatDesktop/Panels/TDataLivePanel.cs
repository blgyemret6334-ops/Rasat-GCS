using _10OcakRASAT.Managers;
using System.Drawing;

namespace _10OcakRASAT.Panels
{
    /// <summary>
    /// Konsol benzeri TData canlı akış paneli - legend ile
    /// </summary>
    public class TDataLivePanel : IPanelContent
    {
        private readonly TelemetryManager _telemetryManager;
        private Panel? _container;
        private ListBox? _listBox;
        private Label? _legendLabel;
        private Label? _commandMessageLabel;
        private const int MaxLines = 500;

        // Kısa başlıklar
        private const string LegendText = "PKT|STS|ERR|SAAT|BAR|YÜK|HIZ|SIC|PİL|LAT|LON|ALT|PIT|ROL|YAW|RH|TKM";

        public string PanelName => "📡 TData Canlı";
        public string Description => "Konsol benzeri telemetri akışı";

        public TDataLivePanel(TelemetryManager telemetryManager)
        {
            _telemetryManager = telemetryManager;
        }

        public Control CreateControl()
        {
            _container = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(20, 20, 20)
            };

            // Komut mesajı label'ı (en üstte)
            _commandMessageLabel = new Label
            {
                Dock = DockStyle.Top,
                Height = 25,
                BackColor = Color.FromArgb(50, 50, 60),
                ForeColor = Color.FromArgb(255, 200, 100),
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Text = "📡 Son Komut: 0R0G0B",
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(5, 0, 0, 0)
            };

            // Legend (en altta)
            _legendLabel = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 18,
                BackColor = Color.FromArgb(40, 40, 50),
                ForeColor = Color.FromArgb(150, 200, 255),
                Font = new Font("Consolas", 6.5f, FontStyle.Bold),
                Text = LegendText,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(2, 0, 0, 0)
            };

            _listBox = new ListBox
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(28, 28, 28),
                ForeColor = Color.FromArgb(0, 255, 100),
                Font = new Font("Consolas", 6.5f), // Daha küçük font
                BorderStyle = BorderStyle.None,
                IntegralHeight = false,
                HorizontalScrollbar = true // Yatay scroll
            };

            _container.Controls.Add(_listBox);
            _container.Controls.Add(_legendLabel);
            _container.Controls.Add(_commandMessageLabel);

            _telemetryManager.OnDataReceived += OnNewData;

            // CommandStateManager'ı dinle
            _10OcakRASAT.Managers.CommandStateManager.Instance.OnCommandChanged += UpdateCommandMessage;

            return _container;
        }

        private void OnNewData(TData data)
        {
            if (_listBox == null || _listBox.IsDisposed) return;

            // Kısa format - legend ile uyumlu
            string line = $"{data.PaketNumarasi,3}|{data.UyduStatusu,3}|{data.HataKodu,3}|{data.GondermeSaati,8}|" +
                          $"{data.Basinc,5:F0}|{data.Yukseklik,4:F0}|{data.InisHizi,4:F1}|{data.Sicaklik,3:F0}|" +
                          $"{data.PilGerilimi,4:F1}|{data.GpsLatitude,8:F4}|{data.GpsLongitude,8:F4}|{data.GpsAltitude,4:F0}|" +
                          $"{data.Pitch,5:F1}|{data.Roll,5:F1}|{data.Yaw,5:F1}|{data.RHRHRH,2}|{data.TakimNo,3}";

            if (_listBox.InvokeRequired)
            {
                _listBox.Invoke(new Action(() => AddLine(line)));
            }
            else
            {
                AddLine(line);
            }
        }

        private void AddLine(string line)
        {
            if (_listBox == null) return;

            _listBox.Items.Add(line);

            while (_listBox.Items.Count > MaxLines)
            {
                _listBox.Items.RemoveAt(0);
            }

            _listBox.TopIndex = _listBox.Items.Count - 1;
        }

        private void UpdateCommandMessage(string command, string message)
        {
            if (_commandMessageLabel == null) return;

            if (_commandMessageLabel.InvokeRequired)
            {
                _commandMessageLabel.Invoke(() => _commandMessageLabel.Text = $"📡 {message}");
            }
            else
            {
                _commandMessageLabel.Text = $"📡 {message}";
            }
        }

        public void Dispose()
        {
            _telemetryManager.OnDataReceived -= OnNewData;
            _10OcakRASAT.Managers.CommandStateManager.Instance.OnCommandChanged -= UpdateCommandMessage;
            _listBox?.Dispose();
            _legendLabel?.Dispose();
            _commandMessageLabel?.Dispose();
            _container?.Dispose();
        }
    }
}
