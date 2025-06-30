//function printSelectedDoc(divId) {
//    var divToPrint = document.getElementById(divId);
//    var newWin = window.open('', 'Print-Window');
//    newWin.document.open();
//    newWin.document.write('<html><head><title>Print</title></head><body onload="window.print()">' + divToPrint.innerHTML + '</body></html>');
//    newWin.document.close();
//    setTimeout(function () { newWin.close(); }, 10);
//}

function printSelectedDoc(elementId) {
    var printContents = document.getElementById(elementId).innerHTML;
    var originalContents = document.body.innerHTML;

    document.body.innerHTML = printContents;

    window.print();

    document.body.innerHTML = originalContents;
    location.reload(); // Reload to restore original state
}
function printDoc(contentId) {
    var printContents = document.getElementById(contentId).innerHTML;
    var originalContents = document.body.innerHTML;
    document.body.innerHTML = printContents;
    window.print();
    document.body.innerHTML = originalContents;
}
