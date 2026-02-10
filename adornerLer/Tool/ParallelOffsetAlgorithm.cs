using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace adornerLer.Tool
{
    /// <summary>
    /// 平行线偏移算法工具类（纯算法，无任何业务依赖）
    /// </summary>
    public static class ParallelOffsetAlgorith
    {
        // 替换原有的 DistinctBy 匿名类型声明
        /// <summary>
        /// 核心算法：计算指定方向的偏移点集合
        /// </summary>
        /// <param name="pointList">校验后的有效拐点集合</param>
        /// <param name="direction">偏移方向（Top/Bottom/Left/Right）</param>
        /// <param name="offset">偏移量</param>
        /// <returns>偏移后的拐点集合</returns>
        public static List<Point> CalculateOffsetPoints(List<Point> pointList, ParallelLineDirection direction, double offset)
        {
            //offset = 0;
            var offsetPoints = new List<Point>();

            // 校验入参（算法层最后一道防护）
            if (pointList == null || pointList.Count < 2) return offsetPoints;

            for (int i = 0; i < pointList.Count - 1; i++)
            {
                var current = pointList[i];
                var next = pointList[i + 1];

                // 核心偏移逻辑（抽离后的核心）
                if (ParallelLineHelper.IsHorizontalSegment(current, next))
                {
                    // 修复：每一段水平线段都添加 current + next 偏移点
                    offsetPoints.Add(CalculateHorizontalOffset(current, direction, offset));
                    offsetPoints.Add(CalculateHorizontalOffset(next, direction, offset));
                }
                else if (ParallelLineHelper.IsVerticalSegment(current, next))
                {
                    // 修复：每一段垂直线段都添加 current + next 偏移点
                    offsetPoints.Add(CalculateVerticalOffset(current, direction, offset));
                    offsetPoints.Add(CalculateVerticalOffset(next, direction, offset));
                }
                else
                {
                    // 斜线段兜底：同样添加 current + next 保证线段完整
                    Debug.WriteLine($"【偏移算法】非水平/垂直线段：current={current}, next={next}，暂用原坐标");
                    offsetPoints.Add(current);
                    offsetPoints.Add(next);
                }
            }
            offsetPoints = offsetPoints.DistinctBy(p => new { X = Math.Round(p.X, 2), Y = Math.Round(p.Y, 2) }).ToList();
            return offsetPoints;
        }

        // 子方法：计算水平线段偏移（按方向区分正负）
        private static Point CalculateHorizontalOffset(Point point, ParallelLineDirection direction, double offset)
        {
            //offset = 0;
            return direction switch
            {
                ParallelLineDirection.Top => new Point(point.X, point.Y - offset),
               // ParallelLineDirection.Bottom => new Point(point.X, point.Y + offset),
                // 后续扩展Left/Right直接加case，不用动核心循环
                _ => point
            };
        }

        // 子方法：计算垂直线段偏移（按方向区分正负）
        private static Point CalculateVerticalOffset(Point point, ParallelLineDirection direction, double offset)
        {
            offset = 0;
            return direction switch
            {
                ParallelLineDirection.Top => new Point(point.X - offset, point.Y),
               // ParallelLineDirection.Bottom => new Point(point.X + offset, point.Y),
                // 后续扩展Left/Right直接加case
                _ => point
            };
        }
    }
}
