
//this method does nothing but listening for scan-events and doing some input-filtering
$(document).scannerDetection({

    //https://github.com/kabachello/jQuery-Scanner-Detection

    timeBeforeScanTest: 200, // wait for the next character for upto 200ms
    avgTimeByChar: 40, // it's not a barcode if a character takes longer than 100ms
    preventDefault: false,

    endChar: [13],
    onComplete: function (barcode, qty) {

        barcode = barcode.replace(/ß/g, '-');

        //pass the barcode to the jsinterop-script to be processed
        //window.exampleJsFunctions.SendQrCodeToCsharp(barcode);
        window.exampleJsFunctions.SendQrCodeToCsharpInstance(barcode);
        

    } // main callback function	,
    ,
    onError: function (string, qty) {
        //Todo: at the moment this onError-Event gets triggered everytime the user inputs characters via his/ her keyboard
        //--> we need to find a way to disable the scanner when it is not needed e.g. if someone wants to enter/ create a new product..if someone would scan an item at that moment, than all user input is lost..
    }
});


