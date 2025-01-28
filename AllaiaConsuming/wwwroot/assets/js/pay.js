var payButton = document.querySelector("#pay-btn");
payButton.addEventListener('click', async function () {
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

    const paySpinner = document.querySelector("#pay-spinner");
    const authToken = getCookieValue("authToken");

    paySpinner.classList.remove("d-none");
    payButton.classList.add("d-none");

    try {
        const decodedTokenResponse = await fetch(`https://localhost:7058/api/ui/Token/DecodeToken/decode?token=${authToken}`, {
            method: "GET"
        });
        var TokenJson = await decodedTokenResponse.json();

        var completeCartResponse = await fetch(`https://localhost:7058/api/admin/Account/CompleteCart/${TokenJson.id}`, {
            method: "GET"
        });

        if (completeCartResponse.ok) {
            const confirmPage = document.querySelector("#confirm-pay");
            const mainPage = document.querySelector("#main-page");

            mainPage.classList.add("d-none");
            confirmPage.classList.remove("d-none");

            setTimeout(() => {
                if (window.location.href === "https://localhost:7283/Checkout") {
                    window.location.href = "https://localhost:7283/shop";
                }
            }, 2000);
        } else {
            console.error("Cart completion failed.");
        }
    } catch (error) {
        console.error("An error occurred:", error);
    } finally {
        paySpinner.classList.add("d-none");
        payButton.classList.remove("d-none");
    }
});
