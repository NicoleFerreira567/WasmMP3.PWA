using Microsoft.JSInterop;
using WasmMp3.Client.Features.GPS;

namespace WasmMp3.Client.Services
{
    public class DeviceService
    {
        private readonly IJSRuntime _js;
        public DeviceService(IJSRuntime js) => _js = js;

        public ValueTask<bool> IsOnlineAsync()
            => _js.InvokeAsync<bool>("device.isOnline");

        //método para vibrar o dispositivo por um determinado número de milissegundos, usando a API de vibração do navegador.
        public ValueTask VibrateAsync(int ms)
            => _js.InvokeVoidAsync("device.vibrate", ms);
        //método para registrar um listener para o evento de ficar online, usando a API de eventos do navegador.
        //O parâmetro dotNetObjRef é uma referência a um objeto .NET que será chamado quando o evento ocorrer.
        public ValueTask RegisterOnlineListenerAsync(IJSObjectReference dotNetObjRef)
            => _js.InvokeVoidAsync("device.onOnline", dotNetObjRef);

        //métodos do CopyText (Clipboard)
        //Lembrando que o bool retornado é para indicar se a operação de copiar foi bem sucedida ou não,
        //e o método ReadTextAsync é para ler o texto do clipboard.
        //bool: controle de fluxo
        public ValueTask<bool> CopyTextAsync(string txt)
            => _js.InvokeAsync<bool>("clipboard.copyText", txt);

        //string: o texto lido do clipboard
        public ValueTask<string> ReadTextAsync()
            => _js.InvokeAsync<string>("clipboard.readText");



        //nível bateria
        public ValueTask<double> GetBatteryAsync()
            => _js.InvokeAsync<double>("battery.getLevel");


        //gps

        public ValueTask<Localizacao> GetLocalizacaoAsync()
                => _js.InvokeAsync<Localizacao>("gps.getGeolocation");


        //camera
        public ValueTask StartVideoAsync(string videoElementId, bool useFrontCamera)
            => _js.InvokeVoidAsync("camera.startVideo", videoElementId, useFrontCamera);

        public ValueTask<string> TakePictureAsync(string videoElementId, string canvasElementId)
            => _js.InvokeAsync<string>("camera.takePicture", videoElementId, canvasElementId);

        public ValueTask StopVideoAsync(string videoElementId)
            => _js.InvokeVoidAsync("camera.stopVideo", videoElementId);



    }

}
