function saveFile(fileName, byteArray) {
    const blob = new Blob([byteArray], { type: 'application/pdf' });
    const url = window.URL.createObjectURL(blob);
    const link = document.createElement('a');
    link.href = url;
    document.body.appendChild(link);
    link.download = fileName;
    link.click();
    document.body.removeChild(link);
}
function printPdf(byteArray) {
    const blob = new Blob([byteArray], { type: 'application/pdf' });
    const url = window.URL.createObjectURL(blob);
    const iframe = document.createElement('iframe');
    iframe.style.display = 'none';
    iframe.src = url;
    iframe.onload = function () {
        console.log('Iframe loaded');
        iframe.contentWindow.focus();
        iframe.contentWindow.print();
    };
    document.body.appendChild(iframe);

    //setTimeout(() => {
    //    document.body.removeChild(iframe);
    //}, 100000);
}

function previewPdf(byteArray) {
    const blob = new Blob([byteArray], { type: 'application/pdf' });
    const url = window.URL.createObjectURL(blob);
    window.open(url);
}
function previewPdfInDom(byteArray, elementId) {
    const targetDiv = document.getElementById(elementId);
    const blob = new Blob([byteArray], { type: 'application/pdf' });
    const url = window.URL.createObjectURL(blob);
    const iframe = document.createElement('iframe');
    //iframe.style.display = 'none';
    iframe.src = url;
    //iframe.onload = function () {
    //    console.log('Iframe loaded');
    //    iframe.contentWindow.focus();
    //    iframe.contentWindow.print();
    //};
    targetDiv.innerHTML = '';
    targetDiv.appendChild(iframe);
    //document.body.appendChild(iframe);

    //setTimeout(() => {
    //    document.body.removeChild(iframe);
    //}, 100000);
}