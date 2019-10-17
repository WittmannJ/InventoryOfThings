using Microsoft.JSInterop;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryOfThings.JsInterOpClasses
{
    public class ExampleJsInterop
    {
        private readonly IJSRuntime _jsRuntime;

        public ExampleJsInterop(IJSRuntime jsRuntime)
        {
            _jsRuntime = jsRuntime;
        }

        //public ValueTask<object> CallHelloHelperSayHello(string inputFromScanner)
        //{
        //    return _jsRuntime.InvokeVoidAsync("showAlertWithScannedQrCode", inputFromScanner); 
        //}
    }
}
