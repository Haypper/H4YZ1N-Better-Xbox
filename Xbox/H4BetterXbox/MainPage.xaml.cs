using System;
using Windows.Storage;
using Windows.UI.ViewManagement;
using Windows.UI.Xaml.Controls;

namespace H4BetterXbox {
 public sealed partial class MainPage : Page {
  private const string Url =
   "https://xbox.com/pt-BR/play/";

  public MainPage() {
   InitializeComponent();
   ApplicationView.GetForCurrentView()
    .TryEnterFullScreenMode();
   Navegador.Navigate(new Uri(Url));
  }

  private void Navegador_NewWindowRequested(
   WebView sender, WebViewNewWindowRequestedEventArgs args) {
   args.Handled = true;
   Navegador.Navigate(args.Uri);
  }

  private async void Navegador_NavigationCompleted(
   WebView sender, WebViewNavigationCompletedEventArgs args) {
   if (!args.IsSuccess) return;
   if (args.Uri == null ||
    !args.Uri.Host.EndsWith("xbox.com")) return;
   try {
    var arquivo = await StorageFile.GetFileFromApplicationUriAsync(
     new Uri("ms-appx:///better.js"));
    var script = await FileIO.ReadTextAsync(arquivo);
    await Navegador.InvokeScriptAsync("eval",
     new[] { script });
   } catch { }
  }
 }
}
