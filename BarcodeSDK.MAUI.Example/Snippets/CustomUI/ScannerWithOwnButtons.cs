using ScanbotSDK.MAUI.Barcode.ClassicComponent;

namespace ScanbotSDK.MAUI.Example;

public partial class Snippets
{
    public static Grid AddOwnButtons(BarcodeScannerView cameraView)
    {
        // @Tag("Put your own buttons over the camera preview")
        var flashButton = new Button { Text = "Flash on" };
        flashButton.Clicked += (_, _) =>
        {
            cameraView.IsFlashEnabled = !cameraView.IsFlashEnabled;
            flashButton.Text = cameraView.IsFlashEnabled ? "Flash off" : "Flash on";
        };

        var isPaused = false;
        var pauseButton = new Button { Text = "Pause" };
        pauseButton.Clicked += (_, _) =>
        {
            isPaused = !isPaused;
            if (isPaused)
            {
                cameraView.StopDetection();
            }
            else
            {
                cameraView.StartDetection();
            }
            pauseButton.Text = isPaused ? "Resume" : "Pause";
        };

        var buttons = new HorizontalStackLayout
        {
            Spacing = 12,
            Margin = 24,
            HorizontalOptions = LayoutOptions.Center,
            VerticalOptions = LayoutOptions.End,
            Children = { flashButton, pauseButton }
        };

        // A Grid draws its children in order. The buttons come after the scanner view, so they lie on top.
        var layout = new Grid { Children = { cameraView, buttons } };
        // @EndTag("Put your own buttons over the camera preview")

        return layout;
    }
}
