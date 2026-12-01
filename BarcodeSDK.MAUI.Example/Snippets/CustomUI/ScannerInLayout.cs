using ScanbotSDK.MAUI.Barcode.ClassicComponent;

namespace ScanbotSDK.MAUI.Example;

public partial class Snippets
{
    public static Grid CreateScannerLayout()
    {
        // @Tag("Place the scanner view in a layout")
        var cameraView = new BarcodeScannerView();
        var resultLabel = new Label { Text = "Nothing scanned yet", Margin = 16 };
        cameraView.OnBarcodeScanResult += (_, barcodeItems) =>
        {
            if (barcodeItems.Length == 0) return;
            resultLabel.Text = barcodeItems[0].Text;
        };

        var layout = new Grid
        {
            RowDefinitions =
            {
                new RowDefinition(GridLength.Auto),
                // The scanner view takes the size of its row: 300 units high, full width.
                new RowDefinition(new GridLength(300)),
                new RowDefinition(GridLength.Star)
            }
        };
        layout.Add(new Label { Text = "Scan the code on the package", Margin = 16 }, column: 0, row: 0);
        layout.Add(cameraView, column: 0, row: 1);
        layout.Add(resultLabel, column: 0, row: 2);
        // @EndTag("Place the scanner view in a layout")

        return layout;
    }
}
