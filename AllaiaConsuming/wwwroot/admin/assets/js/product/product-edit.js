"use strict"



const prodDeleteBtns = document.querySelectorAll(".image-delete-btn");

prodDeleteBtns.forEach(deleteButton => {
    deleteButton.addEventListener('click', function () {
        var imageUrl = deleteButton.previousElementSibling.getAttribute("src");
        var imageName = imageUrl.split('/images/')[1];
        Swal.fire({
            title: 'Are you sure?',
            text: 'Do you want to delete this image?',
            imageUrl: imageUrl,
            imageAlt: 'Image to delete',
            showCancelButton: true,
            confirmButtonText: 'Delete',
            cancelButtonText: 'Cancel',
            reverseButtons: true,
            icon: 'warning'
        }).then((result) => {
            if (result.isConfirmed) {
                fetch(`https://localhost:7058/api/admin/Product/DeleteImageByName/${imageName}`, {
                    method: 'DELETE',
                    headers: {
                        'Content-Type': 'application/json',
                    }
                })
                    .then(response => response.json())
                    .then(data => {
                        if (data.success) {
                            Swal.fire('Deleted!', data.message || 'The image has been deleted.', 'success').then(() => {
                                location.reload();
                            });
                        } else {
                            Swal.fire('Error!', data.message || 'Failed to delete the image.', 'error');
                        }
                    })
                    .catch(error => {
                        console.error('Error deleting image:', error);
                        Swal.fire('Error!', 'An error occurred while deleting the image.', 'error');
                    });
            }
        });
    });
});

const productId = parseInt(document.querySelector("#productName").getAttribute("data-id"));
const subCategorySelect = document.querySelector("#subCategory");
const categoryOptions = document.querySelectorAll("#category option");
fetch(`https://localhost:7058/api/admin/Product/GetById/${[productId]}`, {
    method: 'GET'
})
    .then(response => {
        return response.json();
    })
    .then(data => {
        var index = 0;
        categoryOptions.forEach(option => {
            if (index == 0) {
                option.selected == false;
            }
            var optionValue = parseInt(option.getAttribute("value"));
            if (optionValue == data.categoryId) {
                option.selected = true;
            }
            index++;
        })
        fetch(`https://localhost:7058/api/admin/SubCategory/GetAllByCategoryId/${data.categoryId}`, {
            method: 'GET'
        })
            .then(response => {
                if (!response.ok) {
                    throw new Error('Internal Server Error');
                }
                return response.json();
            })
            .then(subCategories => {
                subCategories.forEach(subCategory => {
                    const option = document.createElement("option");
                    option.value = subCategory.id;
                    option.textContent = subCategory.name;

                    subCategorySelect.appendChild(option);
                });

                var subCategoryOptions = document.querySelectorAll("#subCategory option");
                subCategoryOptions.forEach(option => {
                    var optionValue = parseInt(option.getAttribute("value"));
                    if (isNaN(optionValue)) {
                        option.selected = false;
                    } else {
                        if (optionValue == data.subCategoryId) {
                            option.selected = true;
                        }
                    }

                })
            })

        const brandOptions = document.querySelectorAll("#brand option");
        brandOptions.forEach(option => {
            var optionValue = parseInt(option.getAttribute("value"));
            if (isNaN(optionValue)) {
                option.selected = false;
            } else {
                if (optionValue == data.brandId) {
                    option.selected = true;
                }
            }
        })

        const sizeDivs = document.querySelectorAll(".size-list .form-check-input");

        sizeDivs.forEach(sizeDiv => {
            var checkboxValue = sizeDiv.getAttribute("value");

            if (data.sizes && data.sizes.some(size => size.id == checkboxValue)) {
                sizeDiv.checked = true;
            }
        });

        const colorDivs = document.querySelectorAll(".color-list .form-check-input");

        colorDivs.forEach(colorDiv => {
            var checkboxValue = colorDiv.getAttribute("value");
            if (data.colors && data.colors.some(color => color.id == checkboxValue)) {
                colorDiv.checked = true;
            }
        });
    });


const productEditButton = document.querySelector(".product-edit-button");

productEditButton.addEventListener('click', async function () {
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
    
    const productId = document.querySelector("#productName").getAttribute("data-id");

    try {
        const response = await fetch(`https://localhost:7058/api/admin/Product/Update/${productId}`, {
            method: "PUT",
            body: formData
        });

        if (response.ok) {
            const result = await response.json();
            if (result.success) {
                Swal.fire({
                    title: "Product Successfully Updated!",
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
            Swal.fire("Error", "An error occurred while updating the product.", "error");
        }
    } catch (error) {
        console.error("Unexpected error:", error);
        Swal.fire("Error", "An unexpected error occurred.", "error");
    }
});








