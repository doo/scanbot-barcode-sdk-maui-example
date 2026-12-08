using Android.Graphics;
using IO.Scanbot.Sdk.Barcode;
using IO.Scanbot.Sdk.Barcode.UI;

namespace BarcodeSDK.NET.Droid;

public static partial class Snippets
{
    public static BarcodeScannerView EnableSelectScanArOverlay(BarcodeScannerView barcodeScannerView, IBarcodeScanner barcodeScanner)
    {
        if (barcodeScannerView == null)
            return null;

        // Enable the selection overlay (AR Overlay) to show the contours of detected barcodes
        barcodeScannerView.SelectionOverlayController.SetEnabled(true);

        // Disable the finder view to hide the barcode scanner viewfinder
        // It allows to locate the barcodes on the full screen
        barcodeScannerView.FinderViewController.SetFinderEnabled(false);

        // Required for the AR overlay to work faster
        barcodeScannerView.ViewController.BarcodeScanningInterval = 0;

        barcodeScannerView.SelectionOverlayController.SetBarcodeAppearanceDelegate(
            getArOverlayStyle: (appearance, _) => appearance.Copy(
                // Set the polygon style
                polygonStyle: appearance.PolygonStyle.Copy(
                    fillColor: Color.Yellow,
                    strokeColor: Color.Yellow),
                // Set the text style
                textStyle: appearance.TextStyle.Copy(
                    textColor: Color.Yellow,
                    textContainerColor: Color.Black),
                // Text displayed inside the text container of the AR overlay. By default, the text is the barcode info.
                // Pass a custom string instead (e.g. "Some text") to override it.
                textOverride: appearance.TextOverride,

                // Keep the default values for shouldHighlight and viewPosition. You can customize them based on your requirements.
                shouldHighlight: appearance.ShouldHighlight,
                viewPosition: appearance.ViewPosition
            ));

        barcodeScannerView.InitCamera();
        barcodeScannerView.InitScanningBehavior(barcodeScanner: barcodeScanner,
            onBarcodeResult: (_, _) => false,
            scannerViewCallbacks: (
                onCameraOpen: () => { },
                onPictureTaken: (_, _) => { },
                onSelectionOverlayBarcodeClicked: OnSelectionOverlayBarcodeClicked
            ));

        return barcodeScannerView;
    }

    private static void OnSelectionOverlayBarcodeClicked(BarcodeItem e)
    {
        // Handle selected barcode item
        Console.WriteLine(e);
    }
}