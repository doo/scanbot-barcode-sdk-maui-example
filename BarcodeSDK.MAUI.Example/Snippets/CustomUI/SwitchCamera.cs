using ScanbotSDK.MAUI.Barcode.ClassicComponent;
using ScanbotSDK.MAUI.Common;

namespace ScanbotSDK.MAUI.Example;

public partial class Snippets
{
    public static BarcodeScannerView SwitchCamera(BarcodeScannerView cameraView)
    {
        // @Tag("Switch between the back and the front camera")
        // The back camera is the default. The scanner view switches while the camera runs.
        cameraView.CameraModule = cameraView.CameraModule == CameraModule.Back
            ? CameraModule.Front
            : CameraModule.Back;
        // @EndTag("Switch between the back and the front camera")

        return cameraView;
    }
}
