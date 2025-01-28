

var addToCartButtons = document.querySelectorAll(".addToCartBtn");
addToCartButtons.forEach(addBtn => {
    addBtn.addEventListener('click', async function () {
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
            var productId = parseInt(addBtn.getAttribute("data-id"));

            var jsonData = {
                "appUserId": userId,
                "productId": productId,
                "count" : 1
            };

            const addCartRequest = await fetch(`https://localhost:7058/api/ui/Account/AddProductToBasket/`, {
                method: "POST",
                headers: {
                    "Content-Type": "application/json"
                },
                body: JSON.stringify(jsonData)
            });
            var addCartResponse = await addCartRequest.json();

            const productResponse = await fetch(`https://localhost:7058/api/admin/Product/GetById/${productId}`, {
                method: "GET",
                headers: {
                    "Content-Type": "application/json"
                }
            });

            var productData = await productResponse.json();

            
            const CartProductCount = document.querySelector("#cart-product-count");

            const totalCartPrice = document.querySelector("#total-cart-price");
            const TotalCartPriceByUserIdResponse = await fetch(`https://localhost:7058/api/admin/Account/GetUserCartTotal/${userId}`, {
                method: "GET"
            });
            var totalCartPriceByUserId = await TotalCartPriceByUserIdResponse.json();

            const CartUl = document.querySelector("#cart-ul");
            const CartLiElements = CartUl.querySelectorAll("li");
            if (CartLiElements.length >= 6) {
                if (CartUl.querySelector(".add-more-item-li") == null) {
                    CartUl.innerHTML +=
                        `
                        <li class="add-more-item-li">
                        <a href="product-detail-1.html">
                            <strong><span>Add More Items</span>+</strong>
                        </a>
                        </li>
                    `
                }
            } else {
                var findProduct = CartUl.querySelector(`[data-id="${productData.id}"]`);
                if (findProduct != null) {
                    var productCartCount = parseInt(findProduct.querySelector(".product-cart-count").innerHTML);

                    findProduct.innerHTML =
                        `
                        <a href="/product/Index/${productData.id}">
                            <figure><img src="https://localhost:7058/images/${productData.images[0]}" alt="" width="50" height="50" class="lazy loaded" data-was-processed="true"></figure>
                            <strong><span><span class="product-cart-count">${productCartCount + 1}</span>x ${productData.name}</span>$${productData.price - (productData.price * productData.discount / 100)}</strong>
                        </a>
                        <a href="" class="action"><i class="ti-trash"></i></a>
                        `
                } else {
                    CartUl.innerHTML +=
                        `
                    <li data-id="${productData.id}">
                        <a href="/product/Index/${productData.id}">
                            <figure><img src="https://localhost:7058/images/${productData.images[0]}" alt="" width="50" height="50" class="lazy loaded" data-was-processed="true"></figure>
                            <strong><span><span class="product-cart-count">1</span>x ${productData.name}</span>$${productData.price - (productData.price * productData.discount / 100)}</strong>
                        </a>
                        <a href="" class="action"><i class="ti-trash"></i></a>
                    </li>
                    `
                    var CartCount = parseInt(CartProductCount.innerHTML);
                    CartProductCount.innerHTML = CartCount + 1;
                }
                
            }
            totalCartPrice.innerHTML = `$${totalCartPriceByUserId}`;

            if (addCartResponse.success) {
                Swal.fire({
                    title: addCartResponse.message,
                    icon: "success",
                    draggable: true
                });
            }
        } else {
            window.location.href = "/account";
        }
    });
});

