async function GetUserCart() {
    const cardTbody = document.querySelector("#cart-tbody");
    const authToken = getCookieValue("authToken");

    const decodedTokenResponse = await fetch(`https://localhost:7058/api/ui/Token/DecodeToken/decode?token=${authToken}`, {
        method: "GET"
    });
    var TokenJson = await decodedTokenResponse.json();
    var userId = TokenJson.id;

    var allProductResponse = await fetch(`https://localhost:7058/api/admin/Account/GetProductsByUserId/${userId}`);
    var allProduct = await allProductResponse.json();

    var SubTotal = 0;

    for (const product of allProduct) {
        var productCountResponse = await fetch(`https://localhost:7058/api/admin/Account/GetProductCountByUserId/${userId}/${product.id}`);
        var productCount = await productCountResponse.json();
        var productPrice = product.price - (product.price * product.discount / 100);
        cardTbody.innerHTML += `
            <tr>
                <td>
                    <div class="thumb_cart">
                        <img src="https://localhost:7058/images/${product.images[0]}" class="lazy" alt="Image">
                    </div>
                    <span class="item_cart">${product.name}</span>
                </td>
                <td>
                    <strong>$${productPrice}</strong>
                </td>
                <td>
                    <div class="numbers-row"> 
                        <input type="text" data-id="${product.id}" value="${productCount}" id="quantity_1" class="qty2 product-quantity-input" name="quantity_1">
                        <div class="inc button_inc count-inc-btn">+</div>
                        <div class="dec button_inc count-dec-btn">-</div> 
                    </div>
                </td>
                <td>
                    <strong>$${productPrice * productCount}</strong>
                </td>
                <td class="options">
                    <a href="#" class="cart-delete-btn" data-id="${product.id}"><i class="ti-trash"></i></a>
                </td>
            </tr>
        `;
        SubTotal += productPrice * productCount;
    }

    const CartTotalHtml = document.querySelector("#cart-total");
    CartTotalHtml.innerHTML = `
        <span>Total</span> $${SubTotal}
    `;

    const countIncBtns = document.querySelectorAll(".count-inc-btn");
    const countDecBtns = document.querySelectorAll(".count-dec-btn");

    countIncBtns.forEach((btn) => {
        btn.addEventListener('click', function () {
            const input = btn.previousElementSibling;
            let incValue = parseInt(input.value);
            input.value = incValue + 1;
        });
    });

    countDecBtns.forEach((btn) => {
        btn.addEventListener('click', function () {
            const input = btn.previousElementSibling.previousElementSibling;
            let decValue = parseInt(input.value);
            if (decValue > 0) {
                input.value = decValue - 1;
            }
        });
    });

    var productCountInputs = document.querySelectorAll(".product-quantity-input");
    var updateCartBtn = document.querySelector(".update-cart-btn");
    updateCartBtn.addEventListener('click', async function () {
        productCountInputs.forEach(input => {
            var id = parseInt(input.getAttribute("data-id"));
            fetch(`https://localhost:7058/api/admin/Account/UpdateCart/${userId}/${id}/${input.value}`, {
                method: "GET"
            });
        });

        Swal.fire({
            title: "Cart Updated",
            icon: "success",
            draggable: true
        }).then(() => {
            location.reload();
        });
    });

    // Handle delete button click
    const deletebtns = document.querySelectorAll(".cart-delete-btn");
    deletebtns.forEach(btn => {
        btn.addEventListener('click', async function () {
            const productId = parseInt(btn.getAttribute("data-id"));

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
                    }).then(() => {
                        location.reload(); // Reload to update the cart view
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

GetUserCart();
