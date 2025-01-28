const tagDeletes = document.querySelectorAll(".tagDelete");

tagDeletes.forEach(deleteButton => {
    deleteButton.addEventListener('click', function () {
        const selectTagId = this.getAttribute('data-id');

        Swal.fire({
            title: "Do you want to delete the tag?",
            icon: "warning",
            showCancelButton: true,
            confirmButtonColor: "#3085d6",
            cancelButtonColor: "#d33",
            confirmButtonText: "Yes, delete it!"
        }).then((result) => {
            if (result.isConfirmed) {
                fetch(`https://localhost:7058/api/admin/tag/Delete/${selectTagId}`, {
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
