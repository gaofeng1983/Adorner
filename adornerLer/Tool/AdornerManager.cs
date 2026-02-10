using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;

namespace adornerLer.Tool
{
    public static class AdornerManager
    {
        /// <summary>
        /// 为指定UI元素添加装饰器（封装视觉树操作）
        /// </summary>
        public static void AddAdorner<T>(UIElement adornedElement, T adorner) where T : Adorner
        {
            if (adornedElement == null || adorner == null) return;
            var layer = AdornerLayer.GetAdornerLayer(adornedElement);
            layer?.Add(adorner);
        }

        /// <summary>
        /// 移除指定UI元素的所有装饰器
        /// </summary>
        public static void RemoveAllAdorners(UIElement adornedElement)
        {
            if (adornedElement == null) return;
            var layer = AdornerLayer.GetAdornerLayer(adornedElement);
            var adorners = layer?.GetAdorners(adornedElement);
            if (adorners == null) return;
            foreach (var adorner in adorners) layer.Remove(adorner);
        }

        /// <summary>
        /// 更新指定UI元素的装饰器几何（直接赋值，自动重绘）
        /// </summary>
        public static void UpdateAdornerGeometry(UIElement adornedElement, GeometryGroup geometry)
        {
            if (adornedElement == null || geometry == null) return;
            var layer = AdornerLayer.GetAdornerLayer(adornedElement);
            var adorners = layer?.GetAdorners(adornedElement);
            var drawAdorner = adorners?.FirstOrDefault(a => a is AdornerDraw) as AdornerDraw;
            if (drawAdorner != null) drawAdorner.GeometryGroup = geometry;
        }
    }
}
