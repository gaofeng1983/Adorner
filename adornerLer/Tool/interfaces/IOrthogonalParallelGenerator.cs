using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;

namespace adornerLer.Tool
{
    public interface IOrthogonalParallelGenerator
    {
        // 规范1：偏移量（控制平行线间距）
        double Offset { get; set; }

        // 规范2：偏移方向（统一用枚举，避免歧义）
        ParallelLineDirection Direction { get; set; }

        // 规范3：核心能力（基于原始拐点+方向生成平行路径）
        /// <param name="rawPoints">connectorInfo.ToPoints(true)获取的完整拐点集合</param>
        PathGeometry Generate(IEnumerable<Point> rawPoints);
    }
}
