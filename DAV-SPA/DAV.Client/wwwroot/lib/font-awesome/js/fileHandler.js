//window.downloadFileFromStream = async (fileName, contentStreamReference) ;
window.downloadFileFromBytes = (fileName, byteArray) => {
    const blob = new Blob([new Uint8Array(byteArray)]);
    const url = URL.createObjectURL(blob);
    const anchorElement = document.createElement('a');
    anchorElement.href = url;
    anchorElement.download = fileName ?? '';
    anchorElement.click();
    anchorElement.remove();
    URL.revokeObjectURL(url);
};

window.showModal = (modal) => {
    const modalElement = modal.querySelector('.modal');
    const modalInstance = new bootstrap.Modal(modalElement);
    modalInstance.show();
};




