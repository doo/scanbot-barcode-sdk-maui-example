using IO.Scanbot.Sdk.Barcode.UI;
using Android.Graphics;

namespace BarcodeSDK.NET.Droid;

public static partial class Snippets
{
    public static BarcodeScannerView EnableMultiScanArOverlay(BarcodeScannerView barcodeScannerView)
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

        return barcodeScannerView;
    }
}