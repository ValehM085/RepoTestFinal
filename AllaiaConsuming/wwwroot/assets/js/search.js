var searchInput = document.querySelector("#product-search-input");
var searchBtn = document.querySelector("#product-search-button");
searchBtn.addEventListener('click', async function () {
	window.location.href = `/shop/search?searchText=${searchInput.value}`;
})