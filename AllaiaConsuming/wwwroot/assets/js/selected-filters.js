const params = new URLSearchParams(window.location.search);

const filters = {
    colors: [],
    categories: [],
    brands: [],
    sizes: [],
    minPrice: null,
    maxPrice: null,
    minDiscount: null,
    maxDiscount: null,
};

if (params.has("color")) {
    filters.colors = params.get("color").split(',').map(c => c.trim().toLowerCase());
}
if (params.has("category")) {
    filters.categories = params.get("category").split(',').map(c => c.trim().toLowerCase());
}
if (params.has("brand")) {
    filters.brands = params.get("brand").split(',').map(b => b.trim().toLowerCase());
}
if (params.has("size")) {
    filters.sizes = params.get("size").split(',').map(s => s.trim().toLowerCase());
}
if (params.has("minprice")) {
    filters.minPrice = parseFloat(params.get("minprice"));
}
if (params.has("maxprice")) {
    filters.maxPrice = parseFloat(params.get("maxprice"));
}
if (params.has("mindiscount")) {
    filters.minDiscount = parseFloat(params.get("mindiscount"));
}
if (params.has("maxdiscount")) {
    filters.maxDiscount = parseFloat(params.get("maxdiscount"));
}

function applyFilters() {
    document.querySelectorAll("#category-filter ul li").forEach(category => {
        if (filters.categories.includes(category.getAttribute("data-name").toLowerCase())) {
            const checkbox = category.querySelector("input");
            if (checkbox) checkbox.checked = true;
        }
    });

    document.querySelectorAll("#color-filter ul li").forEach(color => {
        if (filters.colors.includes(color.getAttribute("data-name").toLowerCase())) {
            const checkbox = color.querySelector("input");
            if (checkbox) checkbox.checked = true;
        }
    });

    document.querySelectorAll("#brand-filter ul li").forEach(brand => {
        if (filters.brands.includes(brand.getAttribute("data-name").toLowerCase())) {
            const checkbox = brand.querySelector("input");
            if (checkbox) checkbox.checked = true;
        }
    });

    document.querySelectorAll("#size-filter ul li").forEach(size => {
        if (filters.sizes.includes(size.getAttribute("data-name").toLowerCase())) {
            const checkbox = size.querySelector("input");
            if (checkbox) checkbox.checked = true;
        }
    });

    const minPriceInput = document.querySelector("#minPrice input");
    const maxPriceInput = document.querySelector("#maxPrice input");

    if (minPriceInput && filters.minPrice !== null) {
        minPriceInput.value = filters.minPrice;
    }
    if (maxPriceInput && filters.maxPrice !== null) {
        maxPriceInput.value = filters.maxPrice;
    }

    const minDiscountInput = document.querySelector("#minDiscount input");
    const maxDiscountInput = document.querySelector("#maxDiscount input");

    if (minDiscountInput && filters.minDiscount !== null) {
        minDiscountInput.value = filters.minDiscount;
    }
    if (maxDiscountInput && filters.maxDiscount !== null) {
        maxDiscountInput.value = filters.maxDiscount;
    }
}

const observer = new MutationObserver(applyFilters);
observer.observe(document.querySelector("#category-filter ul"), { childList: true, subtree: true });
observer.observe(document.querySelector("#color-filter ul"), { childList: true, subtree: true });
observer.observe(document.querySelector("#brand-filter ul"), { childList: true, subtree: true });
observer.observe(document.querySelector("#size-filter ul"), { childList: true, subtree: true });

applyFilters();
