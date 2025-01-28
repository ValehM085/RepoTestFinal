async function CheckOut() {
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


    const authToken = getCookieValue("authToken");


    const decodedTokenResponse = await fetch(`https://localhost:7058/api/ui/Token/DecodeToken/decode?token=${authToken}`, {
        method: "GET"
    });
    var TokenJson = await decodedTokenResponse.json();
    var userId = TokenJson.id;

    var userProducts = await fetch(`https://localhost:7058/api/admin/Account/GetProductsByUserId/${userId}`, {
        method: "GET"
    });
    var userProductsResponse = await userProducts.json();

    var productUl = document.querySelector(".product-ul");
    for (const product of userProductsResponse) {
        var productCountResponse = await fetch(`https://localhost:7058/api/admin/Account/GetProductCountByUserId/${userId}/${product.id}`);
        var productCountResult = await productCountResponse.json();
        var productPrice = product.price - (product.price * product.discount / 100);
        productUl.innerHTML +=
            `
        <li class="clearfix"><em>${productCountResult}x ${product.name}</em><span>$${productPrice * productCountResult}</span></li>
        `
    }

    var subTotal = document.querySelector("#subtotal-price");
    var total = document.querySelector("#total-price");

    const TotalCartPriceByUserIdResponse = await fetch(`https://localhost:7058/api/admin/Account/GetUserCartTotal/${userId}`, {
        method: "GET"
    });
    var totalCartPriceByUserId = await TotalCartPriceByUserIdResponse.json();

    subTotal.innerHTML = `$${totalCartPriceByUserId}`;
    total.innerHTML = `$${totalCartPriceByUserId}`;
   
}
CheckOut();
