


const categoryFilter = document.querySelector("#category-filter ul");
const colorFilter = document.querySelector("#color-filter ul");
const brandFilter = document.querySelector("#brand-filter ul");
const sizeFilter = document.querySelector("#size-filter ul");

async function GetCategories() {
    await fetch(`https://localhost:7058/api/admin/Category/GetAll`, {
        method: "GET"
    })
        .then(response => response.json())
        .then(data => {
            data.forEach(category => {
                //<li>
                //    <label class="container_check">
                //        Men< small > 12</small >
                //        <input type="checkbox">
                //        <span class="checkmark"></span>
                //    </label>
                //</li>
                const li = document.createElement("li");
                li.setAttribute("data-name",category.name);
                li.innerHTML =
                `
                <label class="container_check">
                    ${category.name}<small> 12</small>
                    <input type="checkbox">
                    <span class="checkmark"></span>
                </label>
                `
                categoryFilter.appendChild(li);
            })
        })
}

async function GetColors() {
    await fetch(`https://localhost:7058/api/admin/Color/GetAll`, {
        method: "GET"
    })
        .then(response => response.json())
        .then(data => {
            data.forEach(color => {
                //<li>
                //    <label class="container_check">
                //        Men< small > 12</small >
                //        <input type="checkbox">
                //        <span class="checkmark"></span>
                //    </label>
                //</li>
                const li = document.createElement("li");
                li.setAttribute("data-name", color.name);
                li.innerHTML =
                    `
                    <label class="container_check">
                        ${color.name}<small> 12</small>
                        <input type="checkbox">
                        <span class="checkmark"></span>
                    </label>
                `
                colorFilter.appendChild(li);
            })
        })
}

async function GetBrands() {
    await fetch(`https://localhost:7058/api/admin/Brand/GetAll`, {
        method: "GET"
    })
        .then(response => response.json())
        .then(data => {
            data.forEach(brand => {
                //<li>
                //    <label class="container_check">
                //        Men< small > 12</small >
                //        <input type="checkbox">
                //        <span class="checkmark"></span>
                //    </label>
                //</li>
                const li = document.createElement("li");
                li.setAttribute("data-name", brand.name);
                li.innerHTML =
                    `
                    <label class="container_check">
                        ${brand.name}<small> 12</small>
                        <input type="checkbox">
                        <span class="checkmark"></span>
                    </label>
                    `
                brandFilter.appendChild(li);
            })
        })
}

async function GetSizes() {
    await fetch(`https://localhost:7058/api/admin/Size/GetAll`, {
        method: "GET"
    })
        .then(response => response.json())
        .then(data => {
            data.forEach(size => {
                //<li>
                //    <label class="container_check">
                //        Men< small > 12</small >
                //        <input type="checkbox">
                //        <span class="checkmark"></span>
                //    </label>
                //</li>
                const li = document.createElement("li");
                li.setAttribute("data-name", size.value);
                li.innerHTML =
                    `
                    <label class="container_check">
                        ${size.value}<small> 12</small>
                        <input type="checkbox">
                        <span class="checkmark"></span>
                    </label>
                `
                sizeFilter.appendChild(li);
            })
        })
}
GetCategories();
GetColors();
GetSizes();
GetBrands();


document.querySelector("#filterBtn").addEventListener("click", () => {
    var selectedCategories = [];
    var selectedBrands = [];
    var selectedSizes = [];
    var selectedColors = [];
    var selectMinPrice = 0;
    var selectMaxPrice = 0;

    const categoryCheckboxes = document.querySelectorAll("#category-filter ul li label input");
    categoryCheckboxes.forEach(category => {
        if (category.checked) {
            selectedCategories.push(category.parentNode.parentNode.getAttribute("data-name"));
        }
    });

    const brandCheckboxes = document.querySelectorAll("#brand-filter ul li label input");
    brandCheckboxes.forEach(brand => {
        if (brand.checked) {
            selectedBrands.push(brand.parentNode.parentNode.getAttribute("data-name"));
        }
    });

    const sizeCheckboxes = document.querySelectorAll("#size-filter ul li label input");
    sizeCheckboxes.forEach(size => {
        if (size.checked) {
            selectedSizes.push(size.parentNode.parentNode.getAttribute("data-name"));
        }
    });

    const colorCheckboxes = document.querySelectorAll("#color-filter ul li label input");
    colorCheckboxes.forEach(color => {
        if (color.checked) {
            selectedColors.push(color.parentNode.parentNode.getAttribute("data-name"));
        }
    });

    const minPriceInput = document.querySelector("#minPrice input");
    const maxPriceInput = document.querySelector("#maxPrice input");
    selectMinPrice = minPriceInput ? parseFloat(minPriceInput.value) || 0 : 0;
    selectMaxPrice = maxPriceInput ? parseFloat(maxPriceInput.value) || 0 : 0;

    let url = new URL("https://localhost:7283/shop/filter");
    let params = new URLSearchParams();

    if (selectedCategories.length > 0) params.append("category", selectedCategories.join(','));

    if (selectedBrands.length > 0) params.append("brand", selectedBrands.join(','));

    if (selectedSizes.length > 0) params.append("size", selectedSizes.join(','));

    if (selectedColors.length > 0) params.append("color", selectedColors.join(','));

    if (selectMinPrice > 0) params.append("minprice", selectMinPrice);
    if (selectMaxPrice > 0) params.append("maxprice", selectMaxPrice);

    url.search = params.toString();

    window.location.href = url.toString();
});

document.querySelector("#filterResetBtn").addEventListener("click", () => {
    const allCheckboxes = document.querySelectorAll("#category-filter input[type='checkbox'], #brand-filter input[type='checkbox'], #color-filter input[type='checkbox'], #size-filter input[type='checkbox']");
    allCheckboxes.forEach(checkbox => {
        checkbox.checked = false;
    });

    const minPriceInput = document.querySelector("#minPrice input");
    const maxPriceInput = document.querySelector("#maxPrice input");
    if (minPriceInput) minPriceInput.value = "";
    if (maxPriceInput) maxPriceInput.value = "";

    window.location.href = "https://localhost:7283/shop/filter";
});



