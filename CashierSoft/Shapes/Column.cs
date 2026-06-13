using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Shapes;
using System.Windows;
using System.Windows.Media;

namespace CashierSoft.Shapes
{
    class Column : Shape
    {
        #region dependency properties

        // X
        public static readonly DependencyProperty LeftXProperty = DependencyProperty.Register("LeftXProperty", typeof(double), typeof(Column),
            new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.AffectsMeasure));
        public double LeftX
        {
            get { return (double)GetValue(LeftXProperty); }
            set { SetValue(LeftXProperty, value); }
        }

        // Y
        public static readonly DependencyProperty LeftYProperty = DependencyProperty.Register("LeftYProperty", typeof(double), typeof(Column),
            new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.AffectsMeasure));
        public double LeftY
        {
            get { return (double)GetValue(LeftYProperty); }
            set { SetValue(LeftYProperty, value); }
        }

        // Height 
        public static readonly DependencyProperty _HeightProperty = DependencyProperty.Register("HeightProperty", typeof(double), typeof(Column),
            new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.AffectsMeasure));
        public double _Height
        {
            get { return (double)GetValue(_HeightProperty); }
            set { SetValue(_HeightProperty, value); }
        }

        // Width
        public static readonly DependencyProperty _WidthProperty = DependencyProperty.Register("WidthProperty", typeof(double), typeof(Column),
            new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.AffectsMeasure));
        public double _Width
        {
            get { return (double)GetValue(_WidthProperty); }
            set { SetValue(_WidthProperty, value); }
        }
        
        # endregion
        protected override Geometry DefiningGeometry
        {
            get
            {
                // Create a StreamGeometry for describing the shape
                StreamGeometry geometry = new StreamGeometry();
                geometry.FillRule = FillRule.EvenOdd;

                using (StreamGeometryContext context = geometry.Open())
                {
                    DrawGeometry(context);
                }

                // Freeze the geometry for performance benefits
                geometry.Freeze();

                return geometry;
            }
        }

        private void DrawGeometry(StreamGeometryContext context)
        {
            Point leftPoint = new Point(LeftX, LeftY);
            Point rightPoint = new Point(LeftX + _Width, LeftY);
            Point leftHightPoint = new Point(LeftX, LeftY - _Height);
            Point rightHightPoint = new Point(LeftX + _Width, LeftY - _Height);

            context.BeginFigure(leftPoint, true, true);
            context.LineTo(rightPoint, true, true);
            context.LineTo(rightHightPoint, true, true);
            context.LineTo(leftHightPoint, true, true);
            context.LineTo(leftPoint, true, true);
        }
    }
}
