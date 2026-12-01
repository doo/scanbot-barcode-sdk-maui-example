using ScanbotSDK.MAUI.Barcode.ClassicComponent;
using ScanbotSDK.MAUI.Common;

namespace ScanbotSDK.MAUI.Example;

public partial class Snippets
{
    public static BarcodeScannerView SetCameraZoom(BarcodeScannerView cameraView)
    {
        // @Tag("Set the zoom range and the zoom level")
        // Zoom factors from 1x to 3x. The default range is 1x to 12x.
        cameraView.CameraZoomRange = new ZoomRange(minZoom: 1f, maxZoom: 3f);
        // 0.0 is the lower end of the range, and 1.0 is the upper end.
        cameraView.CameraZoomLevel = 0.5f;
        // @EndTag("Set the zoom range and the zoom level")

        return cameraView;
    }
}
