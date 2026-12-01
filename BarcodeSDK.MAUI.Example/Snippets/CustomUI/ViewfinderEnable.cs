using ScanbotSDK.MAUI.Barcode;
using ScanbotSDK.MAUI.Barcode.ClassicComponent;

namespace ScanbotSDK.MAUI.Example;

public partial class Snippets
{
    public static BarcodeScannerView EnableViewfinder(BarcodeScannerView cameraView)
    {
        // @Tag("Turn on the viewfinder")
        cameraView.FinderConfiguration = new FinderConfiguration
        {
            // The viewfinder is off by default.
            IsFinderEnabled = true
        };
        // @EndTag("Turn on the viewfinder")

        return cameraView;
    }
}
