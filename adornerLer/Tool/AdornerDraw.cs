using Syncfusion.UI.Xaml.Diagram;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;

namespace adornerLer.Tool
{
    public class AdornerDraw : Adorner, IDisposable
    {
        // 核心属性：外面传进来的几何组，赋值就重绘
        private GeometryGroup _geometryGroup;
        public GeometryGroup GeometryGroup
        {
            get => _geometryGroup;
            set
            {
                _geometryGroup = value;
                InvalidateVisual(); // 赋值立即触发重绘
            }
        }

        // 统一画笔（极简配置，够用就行）
        private readonly Pen _pen;

        #region 构造函数 + 初始化
        public AdornerDraw(UIElement adornedElement) : base(adornedElement)
        {
            IsHitTestVisible = false; // 不响应点击，只做渲染

            // 初始化画笔（冻结提升性能）
            _pen = new Pen
            {
                Thickness = 2, // 线宽2px，确保能看见
                DashStyle = DashStyles.Solid,
                // 使用正确的属性名：Pen 使用 Brush 而不是 Stroke
                Brush = new SolidColorBrush(Colors.Red),
                // 正确的行连接属性名是 LineJoin
                LineJoin = PenLineJoin.Round
            };
            _pen.Freeze();

            // 初始化几何组
            _geometryGroup = new GeometryGroup();
            _geometryGroup.Freeze();
        }
        #endregion

        #region 核心渲染（只画GeometryGroup）
        protected override void OnRender(DrawingContext drawingContext)
        {
            base.OnRender(drawingContext);

            // 空值防护：几何组为空则不画
            if (GeometryGroup == null || _pen == null) return;

            // 核心逻辑：直接绘制外面传进来的GeometryGroup
            drawingContext.DrawGeometry(null, _pen, GeometryGroup);
        }
        #endregion

        #region 释放资源（极简版）
        public void Dispose()
        {
            // 清空几何组，释放资源
            GeometryGroup = null;
            GC.SuppressFinalize(this);
        }
        #endregion
    }
}