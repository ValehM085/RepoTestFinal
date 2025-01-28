var products = document.querySelectorAll(".product-item");
var paginationContainer = document.querySelector(".pagination");
var itemsPerPage = 6;

var activeNumber = 1;

function updateProductVisibility(page, filteredProducts) {
    var start = (page - 1) * itemsPerPage;
    var end = start + itemsPerPage;

    products.forEach(product => product.classList.add("d-none"));

    for (let i = start; i < end && i < filteredProducts.length; i++) {
        filteredProducts[i].classList.remove("d-none");
    }
}

function updatePagination(filteredProducts) {
    var totalPages = Math.ceil(filteredProducts.length / itemsPerPage);

    paginationContainer.innerHTML = `
        <li><a href="#0" class="prev" title="previous page">&#10094;</a></li>
    `;

    for (let i = 1; i <= totalPages; i++) {
        paginationContainer.innerHTML += `
            <li>
                <a href="#${i}" class="${i === activeNumber ? "active" : ""} pagination-number">${i}</a>
            </li>
        `;
    }

    paginationContainer.innerHTML += `
        <li><a href="#0" class="next" title="next page">&#10095;</a></li>
    `;

    addPaginationEvents(filteredProducts);
}

function addPaginationEvents(filteredProducts) {
    var paginationNumbers = document.querySelectorAll(".pagination-number");

    paginationNumbers.forEach(number => {
        number.addEventListener('click', function () {
            if (!number.classList.contains("active")) {
                document.querySelector(".pagination-number.active")?.classList.remove("active");

                number.classList.add("active");
                activeNumber = parseInt(number.innerText);

                updateProductVisibility(activeNumber, filteredProducts);
            }
        });
    });
}

function applyFilter() {
    var filteredProducts = Array.from(products).filter(product => {
        return true;
    });

    activeNumber = 1;
    updatePagination(filteredProducts);
    updateProductVisibility(activeNumber, filteredProducts);
}

applyFilter();
