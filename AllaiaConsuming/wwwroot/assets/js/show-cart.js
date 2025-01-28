async function ShowCart() {
    function getCookieValue(cookieName) {
        const cookies = document.cookie;
        const name = `${cookieName}=`;
        const decodedCookies = decodeURIComponent(cookies);
        const cookieArray = decodedCookies.split(';');
        for (let cookie of cookieArray) {
            cookie = cookie.trim();
            if (cookie.startsWith(name)) {
                return cookie.substring(name.length);
            }
        }
        return null;
    }

    function isTokenExpired(token) {
        if (!token) return true;

        try {
            const payload = token.split('.')[1];
            const decodedPayload = JSON.parse(atob(payload));
            const exp = decodedPayload.exp;

            if (!exp) return true;

            const expirationDate = new Date(exp * 1000);
            return expirationDate <= new Date();
        } catch (error) {
            console.error("Invalid token format:", error);
            return true;
        }
    }

    const authToken = getCookieValue("authToken");
    const isExpired = isTokenExpired(authToken);

    if (!isExpired) {
        const decodedTokenResponse = await fetch(`https://localhost:7058/api/ui/Token/DecodeToken/decode?token=${authToken}`, {
            method: "GET"
        });
        var TokenJson = await decodedTokenResponse.json();
        var userId = TokenJson.id;

        var userProducts = await fetch(`https://localhost:7058/api/admin/Account/GetProductsByUserId/${userId}`, {
            method: "GET"
        });
        var userProductsResponse = await userProducts.json();

        const cartUl = document.querySelector("#cart-ul");

        let productCount = 0;

        var productCountHtml = document.querySelector("#cart-product-count");
        if (userProductsResponse.length >= 6) {
            productCountHtml.innerHTML = 6;
        } else {
            productCountHtml.innerHTML = userProductsResponse.length;
        }

        for (const product of userProductsResponse) {
            if (productCount >= 6) {
                cartUl.innerHTML += `
                <li class="add-more-item-li">
                    <a href="product-detail-1.html">
                        <strong><span>Add More Items</span>+</strong>
                    </a>
                </li>`;
                break;
            }

            var productCountResponse = await fetch(`https://localhost:7058/api/admin/Account/GetProductCountByUserId/${userId}/${product.id}`);
            var productCountResult = await productCountResponse.json();

            cartUl.innerHTML += `
            <li data-id="${product.id}">
                <a href="/product/Index/${product.id}">
                    <figure><img src="https://localhost:7058/images/${product.images[0]}" alt="" width="50" height="50" class="lazy loaded" data-was-processed="true"></figure>
                    <strong><span><span class="product-cart-count">${productCountResult}</span>x ${product.name}</span>$${product.price - (product.price * product.discount / 100)}</strong>
                </a>
                <a href="" class="action cart-delete-btn"><i class="ti-trash"></i></a>
            </li>`;
            productCount++;
        }
        const totalCartPrice = document.querySelector("#total-cart-price");
        const TotalCartPriceByUserIdResponse = await fetch(`https://localhost:7058/api/admin/Account/GetUserCartTotal/${userId}`, {
            method: "GET"
        });
        var totalCartPriceByUserId = await TotalCartPriceByUserIdResponse.json();

        totalCartPrice.innerHTML = `$${totalCartPriceByUserId}`;

        var deletebtns = document.querySelectorAll(".cart-delete-btn");
        deletebtns.forEach(btn => {
            btn.addEventListener('click', async function () {
                const productId = parseInt(btn.parentElement.getAttribute("data-id"));

                try {
                    const response = await fetch(`https://localhost:7058/api/admin/Account/DeleteCart/${userId}/${productId}`, {
                        method: 'DELETE',
                    });

                    if (response.ok) {
                        Swal.fire({
                            title: 'Success!',
                            text: 'Successfully deleted',
                            icon: 'success',
                            confirmButtonText: 'OK'
                        });
                    } else {
                        Swal.fire({
                            title: 'Error',
                            text: 'Failed to delete',
                            icon: 'error',
                            confirmButtonText: 'OK'
                        });
                    }
                } catch (error) {
                    console.error('Error:', error);
                    Swal.fire({
                        title: 'Error',
                        text: 'An error occurred while processing your request.',
                        icon: 'error',
                        confirmButtonText: 'OK'
                    });
                }
            });
        });
    }
}

ShowCart();
