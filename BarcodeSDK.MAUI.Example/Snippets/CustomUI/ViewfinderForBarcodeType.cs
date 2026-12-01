using ScanbotSDK.MAUI.Barcode;
using ScanbotSDK.MAUI.Barcode.ClassicComponent;
using ScanbotSDK.MAUI.Core.Barcode;
using ScanbotSDK.MAUI.Core.Geometry;

namespace ScanbotSDK.MAUI.Example;

public partial class Snippets
{
    public static BarcodeScannerView MatchViewfinderToBarcodeType(BarcodeScannerView cameraView, bool scansTwoD)
    {
        // @Tag("Match the viewfinder to the barcode type")
        // Assign new objects. The scanner view applies a configuration when you assign it.
        cameraView.FinderConfiguration = new FinderConfiguration
        {
            IsFinderEnabled = true,
            // Square for 2D barcodes, wide and flat for 1D barcodes.
            RequiredAspectRatio = scansTwoD ? new AspectRatio(1, 1) : new AspectRatio(3, 1)
        };

        // Accepts only the barcode formats that fit the shape.
        cameraView.BarcodeFormatConfigurations =
        [
            new BarcodeFormatCommonConfiguration
            {
                Formats = scansTwoD ? BarcodeFormats.Twod : BarcodeFormats.Oned
            }
        ];
        // @EndTag("Match the viewfinder to the barcode type")

        return cameraView;
    }
}
