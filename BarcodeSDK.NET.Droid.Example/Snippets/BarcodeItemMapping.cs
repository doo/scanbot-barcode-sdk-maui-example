using _Microsoft.Android.Resource.Designer;
using Android;
using Android.Content;
using Android.Graphics;
using AndroidX.AppCompat.App;
using AndroidX.Core.View;
using BarcodeSDK.NET.Droid.Activities;
using IO.Scanbot.Common;
using IO.Scanbot.Sdk.Barcode_scanner;
using IO.Scanbot.Sdk.Barcode;
using IO.Scanbot.Sdk.Barcode.UI;
using IO.Scanbot.Sdk.Camera;
using IO.Scanbot.Sdk.Image;
using ScanbotSDK.Droid.Helpers;

namespace BarcodeSDK.NET.Droid;

public class BarcodeItemMapping : AppCompatActivity
{
    private BarcodeScannerView _barcodeScannerView;
    private ImageView _resultView;

    private const int RequestPermissionCode = 200;
    private static readonly string[] Permissions = [Manifest.Permission.Camera];

    protected override void OnCreate(Bundle savedInstanceState)
    {
        SupportRequestWindowFeature(WindowCompat.FeatureActionBarOverlay);
        base.OnCreate(savedInstanceState);

        SetContentView(ResourceConstant.Layout.barcode_classic_activity);

        var barcodeFormatConfig = new BarcodeFormatCommonConfiguration
            { Formats = BarcodeTypes.Instance.AcceptedTypes };
        var barcodeScannerConfigs = new BarcodeScannerConfiguration
        {
            BarcodeFormatConfigurations = [barcodeFormatConfig],
            ExtractedDocumentFormats = BarcodeDocumentFormats.All,
            ReturnBarcodeImage = true
        };

        var barcodeScannerResult = new ScanbotBarcodeScannerSDK(this).CreateBarcodeScanner(barcodeScannerConfigs);
        var barcodeScanner = barcodeScannerResult.GetOrThrow<IBarcodeScanner>();

        _barcodeScannerView = FindViewById<BarcodeScannerView>(ResourceConstant.Id.camera);
        _barcodeScannerView?.InitCamera();
        _barcodeScannerView?.InitScanningBehavior(barcodeScanner: barcodeScanner,
            onBarcodeResult: OnBarcodeResult,
            scannerViewCallbacks: (
                onCameraOpen: OnCameraOpened,
                onPictureTaken: OnPictureTaken,
                onSelectionOverlayBarcodeClicked: OnSelectionOverlayBarcodeClicked
            ));
        
        _barcodeScannerView?.SelectionOverlayController.SetEnabled(true);
        
        // Configure unique AR overlay style for each BarcodeItem object, individually.
        _barcodeScannerView?.SelectionOverlayController.SetBarcodeAppearanceDelegate(getArOverlayStyle: ArOverlayStyleForBarcodeItem);

        _resultView = FindViewById<ImageView>(ResourceConstant.Id.result);
    }

    private BarcodePolygonsView.BarcodeAppearance ArOverlayStyleForBarcodeItem(BarcodePolygonsView.BarcodeAppearance appearance, BarcodeItem item)
    {
        // Use the barcode item (e.g. item.Format) to return a different style for individual barcodes.
        return appearance.Copy(
            // Set the polygon style
            polygonStyle: appearance.PolygonStyle.Copy(
                fillColor: Color.Transparent,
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
        );
    }

    private void OnSelectionOverlayBarcodeClicked(BarcodeItem e)
    {
        var intent = new Intent(this, typeof(BarcodeResultActivity));
        var result = new BaseBarcodeResult<BarcodeScannerResult>(new BarcodeScannerResult(new List<BarcodeItem> { e }, success: false, isTrackingFrame: false));
        intent.PutExtra(("BarcodeResult"), result.ToBundle());
        StartActivity(intent);
        Finish();
    }

    private bool OnBarcodeResult(IResult result, FrameHandler.Frame _)
    {
       // In this example,
       // We only focus on AR overlay i.e., OnSelectionOverlayBarcodeClicked method
        return false;
    }

    private void OnCameraOpened()
    {
        _barcodeScannerView.ViewController.ContinuousFocus();
    }

    private void OnPictureTaken(ImageRef image, CaptureInfo captureInfo)
    {
        // In this example,
        // We only focus on AR overlay i.e., OnSelectionOverlayBarcodeClicked method
    }
}