using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace adornerLer.Tool
{
    public enum ParallelLineDirection
    {
        /// <summary>
        /// 上平行线（水平段上移、垂直段左移）
        /// </summary>
        Top,
        /// <summary>
        /// 下平行线（水平段下移、垂直段右移）
        /// </summary>
        Bottom,
        Both // 新增：上下都要
    }
}
