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
    // TopParallelGenerator改造后
    public class TopParallelGenerator:IOrthogonalParallelGenerator
    {
        public double Offset { get; set; } = 8;
        public ParallelLineDirection Direction { get; set; } = ParallelLineDirection.Top;

        public PathGeometry Generate(IEnumerable<Point> rawPoints)
        {
            if (!ParallelLineHelper.ValidateInput(rawPoints, out var pointList))
            {
                Debug.WriteLine($"【Top生成器】原始拐点无效，终止生成");
                return null;
            }

            // 调用抽离的算法（核心逻辑一行搞定）
            var offsetPoints = ParallelOffsetAlgorith.CalculateOffsetPoints(pointList, ParallelLineDirection.Top, Offset);

            // 转成PathGeometry返回
            return ParallelLineHelper.ConvertPointsToPath(offsetPoints);
        }
    }

    // BottomParallelGenerator改造后（同理）
}
