let dotNetReference;
let activateScanning = true;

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
        if (dotNetReference !== null && dotNetReference !== undefined && activateScanning) {
            dotNetReference.invokeMethodAsync('NavigateToProductDetailPage', qrCodeToSend);
        }
    },
    SimulateScan: function () {
        $(document).scannerDetection('21a3a668-aafb-4967-8b31-1f796df32190');
    },
    SetScannerStatus(scanEnabled) {
        if (scanEnabled) {
            activateScanning = true;
        }
        else {
            activateScanning = false;
        }
    }
}

window.ShowAlert = (message) => {
    alert(message);
}

