var editBtn = document.querySelector("#order-status-edit-btn");
var changeStatus = document.querySelector("#change-status");
var statusLoading = document.querySelector("#status-loading");
editBtn.addEventListener('click', async function () {
    var statusOptions = document.querySelectorAll(".order-status-option");
    var selectedOptionValue = "";
    var orderId = parseInt(editBtn.getAttribute("data-id"));
    statusOptions.forEach(option => {
        if (option.selected) {
            selectedOptionValue = option.value;
        }
    })
    changeStatus.classList.add("d-none");
    statusLoading.classList.remove("d-none");
    var changeStatusResponse = await fetch(`https://localhost:7058/api/admin/Account/ChangeOrderStatus/${orderId}?status=${selectedOptionValue}`, {
        method : "GET"
    })

    if (changeStatusResponse.ok) {
        Swal.fire({
            title: "Status Successfully Changed!",
            icon: "success",
            draggable: true
        }).then(() => {
            setTimeout(() => {
                location.reload();
            }, 1000);
        });
    } else {
        Swal.fire({
            icon: "error",
            title: "Oops...",
            text: "Operation Failed!",
        });
    }
})