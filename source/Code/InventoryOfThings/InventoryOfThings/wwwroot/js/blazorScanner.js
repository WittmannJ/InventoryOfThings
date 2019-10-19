
//this method does nothing but listening for scan-events and doing some input-filtering
$(document).scannerDetection({

    //https://github.com/kabachello/jQuery-Scanner-Detection

    timeBeforeScanTest: 200, // wait for the next character for upto 200ms
    avgTimeByChar: 40, // it's not a barcode if a character takes longer than 100ms
    preventDefault: true,

    endChar: [13],
    onComplete: function (barcode, qty) {

        barcode = barcode.replace(/ß/g, '-');

        //pass the barcode to the jsinterop-script to be processed
        //window.exampleJsFunctions.SendQrCodeToCsharp(barcode);
        window.exampleJsFunctions.SendQrCodeToCsharpInstance(barcode);
        

    } // main callback function	,
    ,
    onError: function (string, qty) {
        console.log(error);
    }
});


