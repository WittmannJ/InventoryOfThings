window.exampleJsFunctions = {
    showAlertWithScannedQrCode: function (inputFromScanner) {
        alert(inputFromScanner); 
    },
    SendQrCodeToCsharp: function (qrCodeToSend) {
        DotNet.invokeMethodAsync('InventoryOfThings', 'CallAnotherCsharpMethodToReturnJavascriptInput', qrCodeToSend)
            .then(data => {
                data.push(4);
                console.log(data);
            });
    }
}