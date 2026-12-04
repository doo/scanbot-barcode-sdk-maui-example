namespace BarcodeSDK.NET.iOS
{
    [Register("AppDelegate")]
    public class AppDelegate : UIApplicationDelegate
    {
        // Without a license key, the Scanbot Barcode SDK will work for 1 minute.
        // To scan longer, register for a trial license key here: https://scanbot.io/trial/
        private const string LicenseKey = "";

        public override bool FinishedLaunching(UIApplication application, NSDictionary launchOptions)
        {
            ScanbotSDK.iOS.ScanbotSDKGlobal.LoggingEnabled = true;

            if (!string.IsNullOrEmpty(LicenseKey))
            {
                ScanbotSDK.iOS.ScanbotSDKGlobal.SetLicense(LicenseKey);
            }

            // The UIWindow is created in SceneDelegate.WillConnect, as iOS 27+ requires the UIKit scene lifecycle.
            return true;
        }
    }
}