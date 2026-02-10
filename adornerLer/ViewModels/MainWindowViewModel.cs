using adornerLer.Command;
using adornerLer.Tool;
using Syncfusion.UI.Xaml.Diagram;
using Syncfusion.UI.Xaml.Diagram.Controls;
using Syncfusion.UI.Xaml.Diagram.Serializer;
using Syncfusion.Windows.Shared;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;

namespace adornerLer.ViewModels
{
    public class MainWindowViewModel : DiagramViewModel, INotifyPropertyChanged
    {



        public ICommand ConnectorEditingCommand { get; }

        public event Action<ConnectorViewModel, GeometryGroup> ParallelGeometryChanged;

        // 1. 平行线对应的原连线起点（纯数据）
        private Point _lineStart;
        public Point LineStart
        {
            get => _lineStart;
            set { _lineStart = value; OnPropertyChanged(nameof(LineStart)); }
        }

        // 2. 平行线对应的原连线终点（纯数据）
        private Point _lineEnd;
        public Point LineEnd
        {
            get => _lineEnd;
            set { _lineEnd = value; OnPropertyChanged(nameof(LineEnd)); }
        }

        // 3. 平行线显示状态（纯布尔值）
        private bool _isParallelLineVisible;
        public bool IsParallelLineVisible
        {
            get => _isParallelLineVisible;
            set { _isParallelLineVisible = value; OnPropertyChanged(nameof(IsParallelLineVisible)); }
        }
        ConnectorViewModel _connector;

        public ICommand AdornerCommand { get; set; }

        public event PropertyChangedEventHandler? PropertyChanged;

        private string _title = "adorner";
        public string Title
        {
            get { return _title; }

            set
            {

                if (_title == value) return;
                _title = value;
                OnPropertyChanged();
            }
        }
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
           PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));


        public MainWindowViewModel()
        {
            this.Nodes = new ObservableCollection<NodeViewModel>();
            this.Connectors = new ObservableCollection<ConnectorViewModel>();
            this.Groups = new ObservableCollection<GroupViewModel>();
            this.Constraints |= GraphConstraints.Undoable | GraphConstraints.AllowPan;
            this.SnapSettings = new SnapSettings()
            {
                SnapConstraints = SnapConstraints.ShowLines | SnapConstraints.SnapToLines,
                SnapToObject = SnapToObject.All,
            };
            AdornerCommand = new RelayCommand(DrawLine);

            AddCombinedPathToNodes(22, 50);

            AddCombinedPathToNodes(22, 200);

            AddCombinedPathToNodes(80, 200);

            ConnectorEditingCommand = new DelegateCommand<ConnectorEditingEventArgs>(OnConnectorEditing);

        }

        public void DrawLine(object parame)
        {




        }



        public void AddCombinedPathToNodes(double OffsetX, double OffsetY)
        {
            string pathData1 = "M16,0 L48,0 L48,2 L16,2 Z M16,60 L48,60 L48,62 L16,62 Z M31,2 L33,2 L33,60 L31,60 Z";
            string pathData2 = "M0,31 L64,31 L64,33 L0,33 Z";

            Geometry geometry1 = System.Windows.Media.Geometry.Parse(pathData1);
            Geometry geometry2 = System.Windows.Media.Geometry.Parse(pathData2);
            GeometryGroup geometryGroup = new GeometryGroup();
            geometryGroup.Children.Add(geometry1);
            geometryGroup.Children.Add(geometry2);

            int borderThickness = 2;
            double offsetY = -0.2;

            NodeViewModel combinedNode = new NodeViewModel
            {
                OffsetX = OffsetX,
                OffsetY = OffsetY,
                UnitWidth = 68,
                UnitHeight = 68,
                Content = new System.Windows.Shapes.Path
                {
                    Data = geometryGroup,
                    Fill = Brushes.Black,
                    Stretch = Stretch.Uniform
                },
                Annotations = new ObservableCollection<IAnnotation>
                {
                    new AnnotationEditorViewModel
                    {
                        Content = "齿轮轴",
                        Offset = new Point(0.2, offsetY),
                        FontSize = 12,
                        TextHorizontalAlignment = TextAlignment.Center,
                        TextVerticalAlignment = VerticalAlignment.Bottom
                    }
                }
            };


            Style shaftStyle = Application.Current.Resources["ShaftPort"] as Style;
            Style gearStyle = Application.Current.Resources["GearPort"] as Style;
            // 修复：不能在初始化器中赋值 Constraints，需单独赋值

            // 禁止移动，仅保留选中、连接、删除，且禁止缩放和旋转
            combinedNode.Constraints = NodeConstraints.Selectable
                              | NodeConstraints.Connectable
                              | NodeConstraints.InConnect
                              | NodeConstraints.Draggable;


            System.Windows.Media.Geometry ellipseGeometry = System.Windows.Media.Geometry.Parse("M10,0 A10,10 0 1 1 10,20 A10,10 0 1 1 10,0");

            Style pathStyle = new Style(typeof(System.Windows.Shapes.Path));
            pathStyle.Setters.Add(new Setter(System.Windows.Shapes.Path.FillProperty, Brushes.Red)); // 红色填充（高对比）
            pathStyle.Setters.Add(new Setter(System.Windows.Shapes.Path.StrokeProperty, Brushes.Black));
            pathStyle.Setters.Add(new Setter(System.Windows.Shapes.Path.StrokeThicknessProperty, 3.0));
            // pathStyle.Setters.Add(new Setter(System.Windows.Shapes.Path.StretchProperty, Stretch.Fill));

            // 上面路径不变，但强制设置 Path 的 RenderTransform 居中（关键！）
            pathStyle.Setters.Add(new Setter(System.Windows.Shapes.Path.RenderTransformProperty,
                new TranslateTransform { X = -0.5, Y = -0.5 })); // 向左上偏移 0.5 单位，让中心对齐
            pathStyle.Setters.Add(new Setter(System.Windows.Shapes.Path.RenderTransformOriginProperty, new Point(0.5, 0.5))); // 变换原点设为中心

            if (combinedNode.Ports is PortCollection ports)
            {
                ports.Add(new NodePortViewModel
                {
                    ID = $"_Lefta",
                    NodeOffsetX = 0,    // X=0 → 节点左边缘
                    NodeOffsetY = 0.5,  // Y=0.5 → 垂直居中
                    //Tag = "shaft",  // 标记为轴接口
                    //Width = 100,
                    //Height = 100,
                    //Visibility = Visibility.Visible,
                    //PortVisibility= PortVisibility.Visible,
                    //Background = Brushes.Red, // 临时加红色背景（关键标记）
                    //Shape = ellipseGeometry,
                    //Style = gearStyle
                });




                // 2. 右连接点（轴接口→用ShaftPortStyle）
                ports.Add(new NodePortViewModel
                {
                    ID = $"_Righta",
                    NodeOffsetX = 1,
                    NodeOffsetY = 0.5,
                    //Tag = "rightshaft",
                    //Style = gearStyle
                });

                ports.Add(new NodePortViewModel
                {
                    ID = $"_Topa",
                    NodeOffsetX = 0.5,
                    NodeOffsetY = 0,
                    //Tag = "TopGear",
                    //Style = shaftStyle
                });
                ports.Add(new NodePortViewModel
                {
                    ID = $"_Bottoma",
                    NodeOffsetX = 0.5,
                    NodeOffsetY = 1,
                    //Tag = "BottomGear",
                    //Style = shaftStyle
                });
                System.Diagnostics.Debug.WriteLine($"连接点总数：{ports.Count} 个");


            }
            if (shaftStyle == null)
                System.Diagnostics.Debug.WriteLine("❌ ShaftPort 样式未找到！");
            else
                System.Diagnostics.Debug.WriteLine("✅ ShaftPort 样式加载成功");

            if (gearStyle == null)
                System.Diagnostics.Debug.WriteLine("❌ GearPort 样式未找到！");
            else
                System.Diagnostics.Debug.WriteLine("✅ GearPort 样式加载成功");
            combinedNode.PortVisibility = PortVisibility.Visible;

            // 1. 左连接点（轴接口）- 水平居中，左侧

            if (Nodes is ObservableCollection<NodeViewModel> nodeCollection)
            {
                // 将以下代码：
                // (this.Info as IGraphInfo)?.Commands.Refresh.Execute(null);

                // 替换为：
                nodeCollection.Add(combinedNode);


            }
                    (this.Info as IGraphInfo)?.Commands.InvalidateLayout.Execute(null);

        }



        private void OnConnectorEditing(ConnectorEditingEventArgs args)
        {
            //if (args?.Item is not ConnectorViewModel connectorVM) return;

            //// 1. 纯数据层计算：生成原连接器PathGeometry（无UI依赖）
            //var originalGeo = DiagramGeometryService.CreateOrthogonalPathGeometry(
            //    connectorVM.SourcePoint,
            //    connectorVM.TargetPoint,
            //    connectorVM.Segments);
            //if (originalGeo == null) return;

            //// 2. 纯数据层计算：生成平行线GeometryGroup（无UI依赖）
            //var parallelGeo = DiagramGeometryService.CreateParallelLineGeometry(originalGeo);

            //// 3. 发布事件：通知视图层更新Adorner，不直接操作UI
            ////ParallelGeometryChanged?.Invoke(connectorVM, parallelGeo);

            //// 修复：需要通过 connectorVM 的 Info 属性（假设其类型为 IConnectorInfo）调用 ToPoints
            //if (connectorVM.Info is IConnectorInfo connectorInfo)
            //{
            //    var points = connectorInfo.ToPoints(true);
            //    // 你可以在这里继续使用 points
            //}
        }

    }
}
