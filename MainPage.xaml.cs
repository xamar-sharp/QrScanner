using ZXing.Net.Maui;
using ZXing.Net.Maui.Controls;
namespace QrScanner
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }
        protected override void OnAppearing()
        {
            base.OnAppearing();

            // Проверка разрешений
            if (Permissions.RequestAsync<Permissions.Camera>().Result != PermissionStatus.Granted)
            {
                DisplayAlert("Error", "Camera permission required", "OK");
                return;
            }
        }
        // В коде:
        private void BarcodesDetected(object sender, BarcodeDetectionEventArgs e)
        {
            var first = e.Results?.FirstOrDefault();
            if (first is null) return;

            Dispatcher.Dispatch(() => {
                scanResultLabel.Text = first.Value;
                // Остановить сканирование после обнаружения
                cameraBarcodeReaderView.IsDetecting = false;
            });
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            scanResultLabel.Text = "Empty...";
            cameraBarcodeReaderView.IsDetecting = true;
        }

        // Для запуска сканирования:

    }

}
