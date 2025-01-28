"use strict"



const filterSubmitBtn = document.querySelector(".product-filter-submit");
filterSubmitBtn.addEventListener('click', async function () {
    var selectedCategories = [];
    var selectedSubCategories = [];
    var selectedBrands = [];
    var selectedSizes = [];
    var selectedColors =[];
    var selectMinPrice = 0;
    var selectMaxPrice = 0;
    var selectMinDiscount = 0;
    var selectMaxDiscount = 0;
    var selectedTags = [];

    const categories = document.querySelectorAll(".ms-selection .ms-optgroup .ms-optgroup-label");
    const subCategories = document.querySelectorAll(".ms-selection .ms-optgroup .ms-elem-selection");
    const brands = document.querySelectorAll(".product-brand-checkbox");
    const sizes = document.querySelectorAll(".product-size-checkbox");
    const colors = document.querySelectorAll(".product-color-checkbox");
    const minPrice = document.querySelector(".product-min-price");
    const maxPrice = document.querySelector(".product-max-price");
    const minDiscount = document.querySelector(".product-min-discount");
    const maxDiscount = document.querySelector(".product-max-discount");
    const tagInputs = document.querySelectorAll(".tag-filter .selectize-input div");
    const productSku = document.querySelectorAll(".products-table tbody tr .product-sku");
    const productProperties = document.querySelectorAll(".product-property");


    
    categories.forEach(category => {
        if (category.style.display != "none") {
            selectedCategories.push(category.innerText);
        }
    });

    subCategories.forEach(subCategory => {
        if (subCategory.style.display != "none") {
            selectedSubCategories.push(subCategory.innerText);
        }
    });

    brands.forEach(brand => {
        if (brand.checked) {
            selectedBrands.push(brand.nextElementSibling.innerText);
        }
    });

    sizes.forEach(size => {
        if (size.checked) {
            selectedSizes.push(size.nextElementSibling.innerText);
        }
    });
    colors.forEach(color => {
        if (color.checked) {
            selectedColors.push(color.getAttribute("data-name"));
        }
    });

    selectMinPrice = minPrice.value ? parseFloat(minPrice.value) : 0;
    selectMaxPrice = maxPrice.value ? parseFloat(maxPrice.value) : 0;

    selectMinDiscount = minDiscount.value ? parseFloat(minDiscount.value) : 0;
    selectMaxDiscount = maxDiscount.value ? parseFloat(maxDiscount.value) : 0;

    tagInputs.forEach(tag => {
        var tagName = tag.getAttribute("data-value");
        selectedTags.push(tagName);
    });

    const filterData = {
        Categories: selectedCategories,
        SubCategories: selectedSubCategories,
        Brands: selectedBrands,
        Sizes: selectedSizes,
        Colors: selectedColors,
        minPrice: parseFloat(selectMinPrice),
        maxPrice: parseFloat(selectMaxPrice),
        minDiscount: parseFloat(selectMinDiscount),
        maxDiscount: parseFloat(selectMaxDiscount),
        Tags: selectedTags
    };
    try {
        const response = await fetch(`https://localhost:7058/api/admin/Product/FilterProducts`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify(filterData)
        });

        if (response.ok) {
            const responseData = await response.json();
            var responseSku = [];

            responseData.forEach(data => {
                responseSku.push(data.sku);
            })

            productProperties.forEach(x => {
                x.classList.add("placeholder");
            })

            productSku.forEach(product => {
                let found = false;
                responseSku.forEach(sku => {
                    if (product.textContent.includes(sku)) {
                        found = true;
                    }
                });

                if (found) {
                    if (product.parentElement.classList.contains("d-none")) {
                        product.parentElement.classList.remove("d-none");
                    }
                }

                if (!found) {
                    product.parentElement.classList.add("d-none");
                }

                setTimeout(() => {
                    productProperties.forEach(x => {
                        x.classList.remove("placeholder");
                    })
                }, 1400);
            });
            
        } else {
            console.error("Error while filtering products:", response.statusText);
        }
    } catch (error) {
        console.error("Request failed:", error);
    }
});


