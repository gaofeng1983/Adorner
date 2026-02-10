using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;

namespace adornerLer.Tool
{
    /// <summary>
    /// 向下平行线生成器（专属处理下方向偏移逻辑）
    /// 水平段：Y + Offset（下移）；垂直段：X + Offset（右移）
    /// </summary>
    public class BottomParallelGenerator : IOrthogonalParallelGenerator
    {
        /// <summary>
        /// 平行线偏移量（默认8像素，可动态调整）
        /// </summary>
        public double Offset { get; set; } = 8;

        /// <summary>
        /// 固定方向为Bottom（向下）
        /// </summary>
        public ParallelLineDirection Direction { get; set; } = ParallelLineDirection.Bottom;

        /// <summary>
        /// 核心方法：基于原始拐点生成向下的平行线路径
        /// </summary>
        /// <param name="rawPoints">connector.ToPoints(true)获取的原始拐点集合</param>
        /// <returns>向下平行的PathGeometry（可直接赋值给WPF的Path控件）</returns>
        public PathGeometry Generate(IEnumerable<Point> rawPoints)
        {
            // 1. 通用校验：输入点是否有效
            if (!ParallelLineHelper.ValidateInput(rawPoints, out var pointList))
            {
                Debug.WriteLine($"【Bottom生成器】原始拐点无效，终止生成");
                return null;
            }

            // 调用抽离的算法
            var offsetPoints = ParallelOffsetAlgorith.CalculateOffsetPoints(pointList, ParallelLineDirection.Bottom, Offset);

            return ParallelLineHelper.ConvertPointsToPath(offsetPoints);
        }
    }
}
