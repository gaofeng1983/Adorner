using adornerLer.Tool;
using adornerLer.ViewModels;
using Syncfusion.UI.Xaml.Diagram;
using Syncfusion.UI.Xaml.Diagram.Serializer;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace adornerLer.Views
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindowView : Window
    {
        private AdornerLayer? _layer;
        private AdornerDraw? _adorner;

        // 在 MainWindowView 类内新增字段（紧跟现有私有字段）
        private ConnectorViewModel? _currentConnector;



        public MainWindowView()
        {
            InitializeComponent();

            var context = this.DataContext;
            InitializeViewModelEvent();


        }

        private void InitializeViewModelEvent()
        {
            if (DataContext is not MainWindowViewModel vm) return;
            // 监听ViewModel的几何变更事件，更新Adorner
            vm.ParallelGeometryChanged += OnParallelGeometryChanged;
        }

        private void OnParallelGeometryChanged(ConnectorViewModel connectorVM, GeometryGroup geometry)
        {
            if (Diagram == null || geometry == null) return;

            // 直接在 Diagram 上添加/更新 Adorner —— 不再查找单个 Connector 控件
            AdornerManager.RemoveAllAdorners(Diagram); // 清除 Diagram 上的旧 Adorner

            var adorner = new AdornerDraw(Diagram) { GeometryGroup = geometry };
            AdornerManager.AddAdorner(Diagram, adorner);
        }


        /// <summary>
        /// 优化版：按钮点击触发Adorner绘制/移除逻辑
        /// </summary>
        private void MyButton_Click(object sender, RoutedEventArgs e)
        {
            if (MyButton == null || Diagram == null) return;

            _layer ??= AdornerLayer.GetAdornerLayer(Diagram);
            if (_layer == null)
            {
                Debug.WriteLine("无法获取AdornerLayer，绘制失败");
                return;
            }

            // 第二步：获取选中的ConnectorViewModel（简化嵌套，提升可读性）
            var selectItems = Diagram.SelectedItems as Syncfusion.UI.Xaml.Diagram.SelectorViewModel;
            var selectedConnector = selectItems?.SelectedItem as Syncfusion.UI.Xaml.Diagram.ConnectorViewModel;
            if (selectedConnector == null)
            {
                Debug.WriteLine("未选中有效Connector，跳过绘制");
                return;
            }

            // 第三步：校验Connector的核心数据（避免空Segments导致绘制异常）
            if (selectedConnector.Segments == null ||
                selectedConnector.SourcePoint == default || selectedConnector.TargetPoint == default)
            {
                Debug.WriteLine("Connector数据不完整（无Segments/起点/终点）");
                return;
            }

           
            IEnumerable<Point> rawPoints = (selectedConnector?.Info as IConnectorInfo)?.ToPoints(true);

            DiagramGeometryService diagramGeometryService = new DiagramGeometryService();

            var parallelGeo = diagramGeometryService.CreateParallelLineGeometry(rawPoints, ParallelLineDirection.Top);





            // 👇👇👇 核心调试打印代码 👇👇👇
            System.Diagnostics.Debug.WriteLine($"=== 平行线几何调试信息 ===");
            System.Diagnostics.Debug.WriteLine($"parallelGeo 是否为null：{parallelGeo == null}");


            if (_adorner != null)
            {
                System.Diagnostics.Debug.WriteLine($"Adorner绑定的元素：{_adorner.AdornedElement?.ToString() ?? "无绑定元素"}");
                System.Diagnostics.Debug.WriteLine($"Adorner的GeometryGroup 是否为null：{_adorner.GeometryGroup == null}");
            }
            System.Diagnostics.Debug.WriteLine($"===========================");
            // ☝️☝️☝️ 核心调试打印代码 ☝️☝️☝️


            // 复用已有 Adorner（若存在）以避免频繁 Add/Remove
            var geoGroup = new GeometryGroup();
            if (parallelGeo != null)
            {
                geoGroup.Children.Add(parallelGeo);
            }
            if (_adorner == null)
            {
                _adorner = new AdornerDraw(Diagram) { GeometryGroup = geoGroup };
                _layer.Add(_adorner);
            }
            else
            {
                // 仅更新几何，Adorner 内部会 InvalidateVisual
                _adorner.GeometryGroup = geoGroup;
                _adorner.InvalidateVisual(); 
            }
            System.Diagnostics.Debug.WriteLine($"当前Adorner实例 是否为null：{_adorner == null}");
            if (parallelGeo != null)
            {
                System.Diagnostics.Debug.WriteLine($"parallelGeo Bounds（几何范围）：{parallelGeo.Bounds}");
                System.Diagnostics.Debug.WriteLine($"parallelGeo Children数量：{(geoGroup as GeometryGroup)?.Children.Count ?? 0}");
            }
            System.Diagnostics.Debug.WriteLine($"AdornerLayer 是否为null：{_layer == null}");

            _currentConnector = selectedConnector;
            Debug.WriteLine("已创建/更新 Adorner（绑定到 Diagram），并关联选中 Connector");
        }
    }
}