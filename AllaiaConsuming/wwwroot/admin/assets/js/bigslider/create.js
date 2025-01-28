
document.getElementById("submitBtn").addEventListener("click", async () => {
    const title = document.getElementById("title").value.trim();
    const description = document.getElementById("description").value.trim();
    const category = document.getElementById("category").value;
    const image = document.getElementById("image").files[0];

    if (!title) {
        return Swal.fire("Error", "Title cannot be empty.", "error");
    }
    if (!description) {
        return Swal.fire("Error", "Description cannot be empty.", "error");
    }
    if (!category) {
        return Swal.fire("Error", "You must select a category.", "error");
    }
    if (!image) {
        return Swal.fire("Error", "You must upload an image.", "error");
    }

    const formData = new FormData();
    formData.append("Title", title);
    formData.append("Description", description);
    formData.append("CategoryId", category);
    formData.append("UploadImage", image);

    try {
        const response = await fetch(`https://localhost:7058/api/admin/BigSlider/Create`, {
            method: 'POST',
            body: formData,
        });

        const result = await response.json();

        if (response.ok && result.success) {
            Swal.fire("Success", result.message || "Big Slider created successfully!", "success").then(() => {
                window.location.href = "/admin/bigslider";
            });
        } else {
            Swal.fire("Error", result.message || "Failed to create the Big Slider.", "error");
        }
    } catch (error) {
        console.error("Error:", error);
        Swal.fire("Error", "An unexpected error occurred.", "error");
    }
});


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

}


GetCategories();