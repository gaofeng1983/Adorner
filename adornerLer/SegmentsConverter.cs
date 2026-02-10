using Syncfusion.UI.Xaml.Diagram;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace adornerLer
{
    public class SegmentsConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // 空值校验
            if (value == null) return new ObservableCollection<OrthogonalSegment>();

            // 尝试转换为ObservableCollection<OrthogonalSegment>
            var orthogonalSegments = value as ObservableCollection<OrthogonalSegment>;
            if (orthogonalSegments != null) return orthogonalSegments;

            // 兼容其他类型（比如List<Segment>），转换为正交线段集合
            var segments = value as System.Collections.IList;
            var result = new ObservableCollection<OrthogonalSegment>();
            if (segments == null) return result;

            foreach (var item in segments)
            {
                var orthoSeg = item as OrthogonalSegment;
                if (orthoSeg != null) result.Add(orthoSeg);
            }
            return result;
        }

        // 反向转换（单向绑定用不到，直接抛异常）
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException("仅支持单向转换（Connector→Adorner）");
        }
    }
}
