const categorySelect = document.querySelector("#category");
const subCategorySelect = document.querySelector("#subCategory");

categorySelect.addEventListener('change', function () {
    subCategorySelect.querySelectorAll("option:not(:first-child)").forEach(option => option.remove());

    var categoryId = parseInt(categorySelect.value);
    fetch(`https://localhost:7058/api/admin/SubCategory/GetAllByCategoryId/${categoryId}`, {
        method: 'GET'
    })
        .then(response => {
            if (!response.ok) {
                throw new Error('Internal Server Error');
            }
            return response.json();
        })
        .then(data => {
            data.forEach(subCategory => {
                const option = document.createElement("option");
                option.value = subCategory.id;
                option.textContent = subCategory.name;

                subCategorySelect.appendChild(option);
            });
        })
        .catch(error => {
            console.error('Error:', error);
        });
});


const productCreateButton = document.querySelector(".product-create-button");

productCreateButton.addEventListener('click', async function () {
    const productNameInput = document.querySelector("#productName");
    const categoryInput = document.querySelector("#category");
    const subCategoryInput = document.querySelector("#subCategory");
    const brandInput = document.querySelector("#brand");
    const sizesCheckboxes = document.querySelectorAll(".product-size-checkbox");
    const tagsCheckboxes = document.querySelectorAll(".product-tag-checkbox");
    const colorsCheckboxes = document.querySelectorAll(".product-color-checkbox");
    const priceInput = document.querySelector("input[name='price']");
    const discountInput = document.querySelector("input[name='discount']");
    const fileInput = document.querySelector("#example-fileinput");
    const descriptionInput = document.querySelector("#snow-editor .ql-editor");
    const productDateInput = document.querySelector("#product-date");
    const productTimeInput = document.querySelector("#product-time");

    if (!productNameInput.value.trim()) {
        Swal.fire("Error", "Product name cannot be empty.", "error");
        return;
    }
    if (!categoryInput.value.trim()) {
        Swal.fire("Error", "Category cannot be empty.", "error");
        return;
    }
    if (!subCategoryInput.value.trim()) {
        Swal.fire("Error", "Subcategory cannot be empty.", "error");
        return;
    }
    if (!brandInput.value.trim()) {
        Swal.fire("Error", "Brand cannot be empty.", "error");
        return;
    }
    if (!Array.from(sizesCheckboxes).some(checkbox => checkbox.checked)) {
        Swal.fire("Error", "At least one size must be selected.", "error");
        return;
    }
    if (!Array.from(colorsCheckboxes).some(checkbox => checkbox.checked)) {
        Swal.fire("Error", "At least one color must be selected.", "error");
        return;
    }
    if (!priceInput.value.trim() || isNaN(priceInput.value)) {
        Swal.fire("Error", "Price must be a valid number.", "error");
        return;
    }
    if (fileInput.files.length === 0) {
        Swal.fire("Error", "At least one image must be uploaded.", "error");
        return;
    }

    let discountDate = productDateInput.value.replace(/\-/g, '/');
    let finalDiscountExpireDatetime = discountDate + " " + productTimeInput.value;
    
    const formData = new FormData();
    formData.append("Name", productNameInput.value);
    formData.append("CategoryId", parseInt(categoryInput.value));
    formData.append("SubCategoryId", parseInt(subCategoryInput.value));
    formData.append("BrandId", parseInt(brandInput.value));
    formData.append("Description", descriptionInput.innerHTML);
    formData.append("Price", parseFloat(priceInput.value));
    formData.append("Discount", parseFloat(discountInput.value));
    formData.append("DiscountExpireDate", finalDiscountExpireDatetime);

    const selectedSizes = Array.from(sizesCheckboxes)
        .filter(checkbox => checkbox.checked)
        .map(checkbox => parseInt(checkbox.value));

    const selectedTags = Array.from(tagsCheckboxes)
        .filter(checkbox => checkbox.checked)
        .map(checkbox => parseInt(checkbox.value));

    const selectedColors = Array.from(colorsCheckboxes)
        .filter(checkbox => checkbox.checked)
        .map(checkbox => parseInt(checkbox.value));

    selectedSizes.forEach(sizeId => formData.append("SizeIds", sizeId));
    selectedTags.forEach(tagId => formData.append("TagIds", tagId));
    selectedColors.forEach(colorId => formData.append("ColorIds", colorId));

    for (const file of fileInput.files) {
        formData.append("Images", file);
    }

    try {
        const response = await fetch("https://localhost:7058/api/admin/Product/Create", {
            method: "POST",
            body: formData,
        });

        if (response.ok) {
            const result = await response.json();
            if (result.success) {
                Swal.fire({
                    title: "Product Successfully Created!",
                    icon: "success",
                    draggable: true
                }).then(() => {
                    window.location.href = "/admin/product";
                });
            } else {
                Swal.fire({
                    icon: "error",
                    title: "Operation Failed",
                    text: result.message
                });
            }
        } else {
            console.error("Error occurred:", response.statusText);
            Swal.fire("Error", "An error occurred while creating the product.", "error");
        }
    } catch (error) {
        console.error("Unexpected error:", error);
        Swal.fire("Error", "An unexpected error occurred.", "error");
    }
});

