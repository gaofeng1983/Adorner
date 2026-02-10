using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;

namespace adornerLer.Tool
{
    public class ParallelLineHelper
    {
        // 通用：输入校验
        public static bool ValidateInput(IEnumerable<Point> rawPoints, out List<Point> pointList)
        {
            pointList = new List<Point>();
            if (rawPoints == null || !rawPoints.Any()) return false;
            pointList = rawPoints.ToList();
            return pointList.Count >= 2;
        }

        // 通用：点转PathGeometry
        public static PathGeometry ConvertPointsToPath(List<Point> points)
        {
            if (points.Count < 2) return null;
            var pathFigure = new PathFigure { StartPoint = points[0], IsClosed = false, IsFilled = false };
            for (int i = 1; i < points.Count; i++)
            {
                pathFigure.Segments.Add(new LineSegment(points[i], isStroked: true));
            }
            var pathGeo = new PathGeometry();
            pathGeo.Figures.Add(pathFigure);
            pathGeo.Freeze();
            return pathGeo;
        }
        // 通用：判断水平段
        public static bool IsHorizontalSegment(Point current, Point next)
        {
            return Math.Abs(current.Y - next.Y) < 1e-6;
        }

        // 通用：判断垂直段
        public static bool IsVerticalSegment(Point current, Point next)
        {
            return Math.Abs(current.X - next.X) < 1e-6;
        }

    }
}
