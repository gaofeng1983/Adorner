
using adornerLer.Tool;
using Syncfusion.UI.Xaml.Diagram;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;

namespace adornerLer
{
    // 纯数据层服务，无任何WPF UI引用，可在BL/DL/ViewModel层任意调用
    public  class DiagramGeometryService
    {

        /// <summary>
        /// 统一的单侧/双侧平行线生成入口（大厂策略模式）
        /// </summary>
        /// <param name="rawPoints">原始拐点</param>
        /// <param name="direction">生成方向（Top/Bottom/Both）</param>
        /// <param name="offset">偏移量</param>
        /// <returns>对应方向的PathGeometry（双侧则合并）</returns>
        public PathGeometry CreateParallelLineGeometry(IEnumerable<Point> rawPoints,
                                                                ParallelLineDirection direction,
                                                                double offset = 8)
        {
            // 1. 基础校验
            if (!ParallelLineHelper.ValidateInput(rawPoints, out var pointList)) return null;

            // 2. 策略调度：按方向调用对应生成器
            PathGeometry resultGeo = null;
            switch (direction)
            {
                case ParallelLineDirection.Top:
                    var topGenerator = new TopParallelGenerator { Offset = offset };
                    resultGeo = topGenerator.Generate(rawPoints);
                    break;
                case ParallelLineDirection.Bottom:
                    var bottomGenerator = new BottomParallelGenerator { Offset = offset };
                    resultGeo = bottomGenerator.Generate(rawPoints);
                    break;
                case ParallelLineDirection.Both: // 新增：同时生成上下两条
                    var topGeo = new TopParallelGenerator { Offset = offset }.Generate(rawPoints);
                    var bottomGeo = new BottomParallelGenerator { Offset = offset }.Generate(rawPoints);

                    // 合并两条路径（大厂合并多路径的标准写法）
                    var combinedGeo = new PathGeometry();
                    if (topGeo != null)
                        foreach (var fig in topGeo.Figures)
                            combinedGeo.Figures.Add(fig);
                    if (bottomGeo != null)
                        foreach (var fig in bottomGeo.Figures)
                            combinedGeo.Figures.Add(fig);


                    if (combinedGeo.Figures.Count == 0)
                        resultGeo = null;
                    else
                    {
                        combinedGeo.Freeze();
                        resultGeo = combinedGeo;
                    }
                    break;
            }

            return resultGeo;
        }
    }
}
