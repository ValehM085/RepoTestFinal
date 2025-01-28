const bigsliderDeletes = document.querySelectorAll(".bigsliderDelete");

bigsliderDeletes.forEach(deleteButton => {
    deleteButton.addEventListener('click', function () {
        const selectbigsliderId = this.getAttribute('data-id');

        Swal.fire({
            title: "Do you want to delete the slider?",
            icon: "warning",
            showCancelButton: true,
            confirmButtonColor: "#3085d6",
            cancelButtonColor: "#d33",
            confirmButtonText: "Yes, delete it!"
        }).then((result) => {
            if (result.isConfirmed) {
                fetch(`https://localhost:7058/api/admin/bigslider/Delete/${selectbigsliderId}`, {
                    method: 'DELETE'
                })
                    .then(response => response.json())
                    .then(data => {
                        if (data.success) {
                            Swal.fire({
                                title: "Deleted!",
                                text: data.Message,
                                icon: "success"
                            }).then(() => {
                                location.reload();
                            });
                        } else {
                            Swal.fire({
                                icon: "error",
                                title: "Failed to delete!",
                                text: data.message,

                            });
                        }
                    })
            }
        });
    });
});
