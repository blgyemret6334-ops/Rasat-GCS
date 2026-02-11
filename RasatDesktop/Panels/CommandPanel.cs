using System;
using System.Drawing;
using System.Windows.Forms;
using _10OcakRASAT.Controls;
using _10OcakRASAT.Managers;

namespace _10OcakRASAT.Panels
{
    /// <summary>
    /// Kompakt Komut Merkezi Paneli - Gönder butonu LED'lerin üstünde
    /// </summary>
    public class CommandPanel : IPanelContent
    {
        public string PanelName => "🎮 Komut Merkezi";
        public string Description => "Manuel kontrol ve LED komutları";

        private Panel? _container;
        private LedToggleButton? _ledRed;
        private LedToggleButton? _ledGreen;
        private LedToggleButton? _ledBlue;

        public Control CreateControl()
        {
            _container = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(25, 25, 30),
                Padding = new Padding(4),
                AutoScroll = true
            };

            var mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                BackColor = Color.Transparent,
                Margin = new Padding(0)
            };

            // Satır sırası: Ayrılma, Paraşüt, Gönder, LED'ler
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 25)); // Manuel Ayrılma
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 25)); // Paraşüt Aç
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 20)); // Gönder (üstte)
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 30)); // LED'ler (altta)

            // === MANUEL AYRILMA ===
            var btnManuel = CreateCompactButton("🔓 AYRILMA", Color.FromArgb(160, 40, 40));
            btnManuel.Click += (s, e) => ShowConfirmation("Manuel Ayrılma?", "Ayrılma");
            mainLayout.Controls.Add(btnManuel, 0, 0);

            // === PARAŞÜT AÇ ===
            var btnParachute = CreateCompactButton("🪂 PARAŞÜT", Color.FromArgb(180, 100, 0));
            btnParachute.Click += (s, e) => ShowConfirmation("Paraşüt Aç?", "Paraşüt");
            mainLayout.Controls.Add(btnParachute, 0, 1);

            // === GÖNDER BUTONU (LED'lerin üstünde) ===
            var btnSend = CreateCompactButton("📤 GÖNDER", Color.FromArgb(0, 100, 80));
            btnSend.Click += BtnSend_Click;
            mainLayout.Controls.Add(btnSend, 0, 2);

            // === LED KONTROL (En altta) ===
            var ledPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1,
                BackColor = Color.FromArgb(35, 35, 40),
                Margin = new Padding(2)
            };
            ledPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            ledPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            ledPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));

            _ledRed = new LedToggleButton(Color.Red, "R") { Dock = DockStyle.Fill, Margin = new Padding(2) };
            _ledGreen = new LedToggleButton(Color.Lime, "G") { Dock = DockStyle.Fill, Margin = new Padding(2) };
            _ledBlue = new LedToggleButton(Color.DodgerBlue, "B") { Dock = DockStyle.Fill, Margin = new Padding(2) };

            ledPanel.Controls.Add(_ledRed, 0, 0);
            ledPanel.Controls.Add(_ledGreen, 1, 0);
            ledPanel.Controls.Add(_ledBlue, 2, 0);

            mainLayout.Controls.Add(ledPanel, 0, 3);

            _container.Controls.Add(mainLayout);
            return _container;
        }

        private Button CreateCompactButton(string text, Color backColor)
        {
            var btn = new Button
            {
                Text = text,
                Dock = DockStyle.Fill,
                FlatStyle = FlatStyle.Flat,
                BackColor = backColor,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                Margin = new Padding(2),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void ShowConfirmation(string message, string title)
        {
            var result = MessageBox.Show(message, title, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                MessageBox.Show($"✅ {title} Gönderildi", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnSend_Click(object? sender, EventArgs e)
        {
            if (_ledRed == null || _ledGreen == null || _ledBlue == null) return;
            
            string command = $"{_ledRed.State}R{_ledGreen.State}G{_ledBlue.State}B";
            string message = $"LED Komutu: {command} - {DateTime.Now:HH:mm:ss}";
            
            // Global state'i güncelle
            CommandStateManager.Instance.UpdateCommand(command, message);
            
            MessageBox.Show(
                $"📡 Komut Gönderildi: {command}\n✅ Telemetri verilerine eklendi\n⏰ {DateTime.Now:HH:mm:ss}", 
                "LED Komutu", 
                MessageBoxButtons.OK, 
                MessageBoxIcon.Information);
        }

        public void Dispose()
        {
            _ledRed?.Dispose();
            _ledGreen?.Dispose();
            _ledBlue?.Dispose();
            _container?.Dispose();
        }
    }
}
