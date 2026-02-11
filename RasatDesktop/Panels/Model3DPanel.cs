using System.Windows.Forms.Integration;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using HelixToolkit.Wpf;
using _10OcakRASAT.Managers;

namespace _10OcakRASAT.Panels
{
    ///  
    /// HelixToolkit ile 3D silindir model görüntüleyici
    /// Pitch, Roll, Yaw değerlerine göre döner
    
    public class Model3DPanel : IPanelContent
    {
        private readonly TelemetryManager _telemetryManager;

        private System.Windows.Forms.Panel? _container;
        private ElementHost? _elementHost;
        private HelixViewport3D? _viewport;
        private ModelVisual3D? _cylinderModel;
        private RotateTransform3D? _rotateTransform;
        private QuaternionRotation3D? _rotation;

        public string PanelName => "🛰️ 3D Model";
        public string Description => "Uydu 3D silindir modeli (Pitch/Roll/Yaw)";

        public Model3DPanel(TelemetryManager telemetryManager)
        {
            _telemetryManager = telemetryManager;
        }

        public Control CreateControl()
        {
            _container = new System.Windows.Forms.Panel
            {
                Dock = DockStyle.Fill,
                BackColor = System.Drawing.Color.FromArgb(28, 28, 28)
            };

            // ElementHost ile WPF kontrolü gömme
            _elementHost = new ElementHost
            {
                Dock = DockStyle.Fill,
                BackColor = System.Drawing.Color.Transparent
            };

            // HelixViewport3D oluştur
            _viewport = new HelixViewport3D
            {
                Background = new SolidColorBrush(System.Windows.Media.Color.FromRgb(28, 28, 28)),
                ShowCoordinateSystem = true,
                ShowViewCube = true,
                ZoomExtentsWhenLoaded = true
            };

            // Işıklandırma
            SetupLighting();

            // Silindir modeli oluştur
            CreateCylinderModel();

            _elementHost.Child = _viewport;
            _container.Controls.Add(_elementHost);

            // Telemetry event'e abone ol
            _telemetryManager.OnDataReceived += OnNewData;

            return _container;
        }

        private void SetupLighting()
        {
            if (_viewport == null) return;

            // Ambient ışık
            var ambientLight = new AmbientLight(System.Windows.Media.Color.FromRgb(80, 80, 80));
            _viewport.Children.Add(new ModelVisual3D { Content = ambientLight });

            // Directional ışık
            var directionalLight = new DirectionalLight(
                System.Windows.Media.Colors.White,
                new Vector3D(-1, -1, -1));
            _viewport.Children.Add(new ModelVisual3D { Content = directionalLight });

            // İkinci directional ışık (karşı taraf)
            var directionalLight2 = new DirectionalLight(
                System.Windows.Media.Color.FromRgb(150, 150, 150),
                new Vector3D(1, 1, 1));
            _viewport.Children.Add(new ModelVisual3D { Content = directionalLight2 });
        }

        private void CreateCylinderModel()
        {
            if (_viewport == null) return;

            // Transform grubu (tüm modeller birlikte dönecek)
            var transformGroup = new Model3DGroup();

            // === SİLİNDİR (Açık Gri) ===
            var cylinderBuilder = new MeshBuilder();
            cylinderBuilder.AddCylinder(
                new Point3D(0, 0, -1),  // Alt merkez
                new Point3D(0, 0, 1),   // Üst merkez
                0.5,                     // Yarıçap
                36);                     // Segment sayısı

            // Alt ve üst kapaklar
            cylinderBuilder.AddCylinder(
                new Point3D(0, 0, 1),
                new Point3D(0, 0, 1.05),
                0.52, 36);

            cylinderBuilder.AddCylinder(
                new Point3D(0, 0, -1),
                new Point3D(0, 0, -1.05),
                0.52, 36);

            var cylinderMesh = cylinderBuilder.ToMesh();

            // Silindir materyali (Açık Gri)
            var cylinderMaterial = new MaterialGroup();
            cylinderMaterial.Children.Add(new DiffuseMaterial(
                new SolidColorBrush(System.Windows.Media.Color.FromRgb(180, 180, 180)))); // Açık gri
            cylinderMaterial.Children.Add(new SpecularMaterial(
                new SolidColorBrush(System.Windows.Media.Colors.White), 80));

            var cylinderModel = new GeometryModel3D(cylinderMesh, cylinderMaterial);
            cylinderModel.BackMaterial = cylinderMaterial;
            transformGroup.Children.Add(cylinderModel);

            // === KONİ (Kırmızı) ===
            var coneBuilder = new MeshBuilder();
            coneBuilder.AddCone(
                new Point3D(0, 0, 1.05),    // Taban merkezi
                new Vector3D(0, 0, 1),       // Yön (yukarı)
                0.4,                          // Taban yarıçapı
                0,                            // Tepe yarıçapı (sivri)
                0.8,                          // Yükseklik
                true,                         // Taban kapalı
                false,                        // Tepe kapalı değil (sivri)
                36);                          // Segment sayısı

            var coneMesh = coneBuilder.ToMesh();

            // Koni materyali (Kırmızı)
            var coneMaterial = new MaterialGroup();
            coneMaterial.Children.Add(new DiffuseMaterial(
                new SolidColorBrush(System.Windows.Media.Color.FromRgb(220, 50, 50)))); // Kırmızı
            coneMaterial.Children.Add(new SpecularMaterial(
                new SolidColorBrush(System.Windows.Media.Colors.White), 60));

            var coneModel = new GeometryModel3D(coneMesh, coneMaterial);
            coneModel.BackMaterial = coneMaterial;
            transformGroup.Children.Add(coneModel);

            // Transform (dönüş için)
            _rotation = new QuaternionRotation3D();
            _rotateTransform = new RotateTransform3D(_rotation);

            // Model grubuna transform uygula
            var modelVisual = new ModelVisual3D { Content = transformGroup };
            modelVisual.Transform = _rotateTransform;

            _cylinderModel = modelVisual;
            _viewport.Children.Add(_cylinderModel);

            // Referans eksenler
            AddReferenceAxes();
        }

        private void AddReferenceAxes()
        {
            if (_viewport == null) return;

            // X ekseni (kırmızı)
            var xAxis = new LinesVisual3D
            {
                Color = System.Windows.Media.Colors.Red,
                Thickness = 2
            };
            xAxis.Points.Add(new Point3D(0, 0, 0));
            xAxis.Points.Add(new Point3D(2, 0, 0));
            _viewport.Children.Add(xAxis);

            // Y ekseni (yeşil)
            var yAxis = new LinesVisual3D
            {
                Color = System.Windows.Media.Colors.Green,
                Thickness = 2
            };
            yAxis.Points.Add(new Point3D(0, 0, 0));
            yAxis.Points.Add(new Point3D(0, 2, 0));
            _viewport.Children.Add(yAxis);

            // Z ekseni (mavi)
            var zAxis = new LinesVisual3D
            {
                Color = System.Windows.Media.Colors.Blue,
                Thickness = 2
            };
            zAxis.Points.Add(new Point3D(0, 0, 0));
            zAxis.Points.Add(new Point3D(0, 0, 2));
            _viewport.Children.Add(zAxis);
        }

        private void OnNewData(TData data)
        {
            // Thread-safe UI güncelleme
            if (_container?.InvokeRequired == true)
            {
                _container.Invoke(new Action(() => UpdateRotation(data)));
            }
            else
            {
                UpdateRotation(data);
            }
        }

        private void UpdateRotation(TData data)
        {
            if (_rotation == null) return;

            // Euler açılarından Quaternion'a dönüştür
            double pitch = data.Pitch * Math.PI / 180.0;
            double roll = data.Roll * Math.PI / 180.0;
            double yaw = data.Yaw * Math.PI / 180.0;

            // Euler to Quaternion
            double cy = Math.Cos(yaw * 0.5);
            double sy = Math.Sin(yaw * 0.5);
            double cp = Math.Cos(pitch * 0.5);
            double sp = Math.Sin(pitch * 0.5);
            double cr = Math.Cos(roll * 0.5);
            double sr = Math.Sin(roll * 0.5);

            double w = cr * cp * cy + sr * sp * sy;
            double x = sr * cp * cy - cr * sp * sy;
            double y = cr * sp * cy + sr * cp * sy;
            double z = cr * cp * sy - sr * sp * cy;

            _rotation.Quaternion = new System.Windows.Media.Media3D.Quaternion(x, y, z, w);
        }

        public void Dispose()
        {
            _telemetryManager.OnDataReceived -= OnNewData;
            _elementHost?.Dispose();
            _container?.Dispose();
        }
    }
}
