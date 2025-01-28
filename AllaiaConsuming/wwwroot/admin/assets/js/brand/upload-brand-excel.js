document.getElementById("uploadBtn").addEventListener("click", async () => {
    const fileInput = document.getElementById("excelFile");
    const file = fileInput.files[0];

    if (!file) {
        Swal.fire({
            icon: 'error',
            title: 'Oops...',
            text: 'Please select a file before uploading.',
        });
        return;
    }

    const formData = new FormData();
    formData.append("file", file);


    try {
        const response = await fetch(`https://localhost:7058/api/admin/Excel/TransferBrands`, {
            method: 'POST',
            body: formData,
        });

        if (response.ok) {
            Swal.fire({
                icon: 'success',
                title: 'Success!',
                text: 'File uploaded successfully!',
            });
        } else {
            Swal.fire({
                icon: 'error',
                title: 'Error!',
                text: 'File upload failed!',
            });
        }
    } catch (error) {
        Swal.fire({
            icon: 'error',
            title: 'Error!',
            text: `An error occurred: ${error.message}`,
        });
    }
});
