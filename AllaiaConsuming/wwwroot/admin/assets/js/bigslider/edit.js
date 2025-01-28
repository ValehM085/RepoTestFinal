async function GetCategories() {
    const categorySelect = document.querySelector("#category");
    await fetch("https://localhost:7058/api/admin/Category/GetAll", {
        method: "GET"
    })
        .then(response => response.json())
        .then(data => {
            data.forEach(category => {
                const option = document.createElement("option");
                option.innerHTML = category.name;
                option.value = category.id;
                categorySelect.appendChild(option);
            })
        })
    const categoryOptions = document.querySelectorAll("#category option");
    const categoryId = document.querySelector("#category").getAttribute("data-categoryId");
    categoryOptions.forEach(option => {
        if (option.value == categoryId) {
            option.selected = true;
        }
    })
}

GetCategories();

const submitBtn = document.querySelector("#submitBtn");
console.log(document.getElementById("title"));

submitBtn.addEventListener('click', async function () {
    const title = document.getElementById("title").value.trim();
    const Id = parseInt(document.getElementById("title").getAttribute("data-id"));
    const description = document.getElementById("description").value.trim();
    const category = document.getElementById("category").value;
    const image = document.getElementById("image").files[0];

    const formData = new FormData();
    formData.append("Title", title);
    formData.append("Description", description);
    formData.append("CategoryId", category);
    formData.append("UploadImage", image);

    try {
        const response = await fetch(`https://localhost:7058/api/admin/BigSlider/Update/${Id}`, {
            method: 'PUT',
            body: formData,
        });

        const result = await response.json();

        if (response.ok && result.success) {
            Swal.fire("Success", result.message || "Big Slider updated successfully!", "success").then(() => {
                window.location.href = "/admin/bigslider";
            });
        } else {
            Swal.fire("Error", result.message || "Failed to update the Big Slider.", "error");
        }
    } catch (error) {
        console.error("Error:", error);
        Swal.fire("Error", "An unexpected error occurred.", "error");
    }
})
