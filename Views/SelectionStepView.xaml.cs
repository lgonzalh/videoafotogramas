using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace VideoAFotogramas.Views
{
    public partial class SelectionStepView : UserControl
    {
        public SelectionStepView()
        {
            InitializeComponent();
        }

        // Recorta cada miniatura con el mismo radio que su borde redondeado:
        // sin esto, el fotograma (imagen rectangular) asoma en las esquinas.
        private void TileClip_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (sender is FrameworkElement element)
                element.Clip = new RectangleGeometry(new Rect(0, 0, element.ActualWidth, element.ActualHeight), 6, 6);
        }
    }
}
