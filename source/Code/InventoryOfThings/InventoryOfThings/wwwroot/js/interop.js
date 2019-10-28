let dotNetReference;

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
    },
    InitializeConnectionToCsharp: function (dotnetHelper) {
        dotNetReference = dotnetHelper;
    },
    SendQrCodeToCsharpInstance: function (qrCodeToSend) {
        if (dotNetReference !== null && dotNetReference !== undefined) {
            dotNetReference.invokeMethodAsync('NavigateToProductDetailPage', qrCodeToSend);
        }
    },
    SimulateScan: function () {
        $(document).scannerDetection('21a3a668-aafb-4967-8b31-1f796df32190');
    } 
}

window.ShowAlert = (message) => {
    alert(message);
}

