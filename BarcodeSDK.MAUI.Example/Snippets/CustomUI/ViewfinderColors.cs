using ScanbotSDK.MAUI.Barcode;
using ScanbotSDK.MAUI.Barcode.ClassicComponent;

namespace ScanbotSDK.MAUI.Example;

public partial class Snippets
{
    public static BarcodeScannerView SetViewfinderColors(BarcodeScannerView cameraView)
    {
        // @Tag("Change the overlay and the outline of the viewfinder")
        cameraView.FinderConfiguration = new FinderConfiguration
        {
            IsFinderEnabled = true,
            // Area around the viewfinder: dark blue at 60 % opacity.
            FinderOverlayColor = Colors.DarkBlue.WithAlpha(0.6f),
            // Line along the edge of the viewfinder.
            FinderLineColor = Colors.Orange,
            FinderLineWidth = 4f,
            FinderLineCornerRadius = 12f
        };
        // @EndTag("Change the overlay and the outline of the viewfinder")

        return cameraView;
    }
}
