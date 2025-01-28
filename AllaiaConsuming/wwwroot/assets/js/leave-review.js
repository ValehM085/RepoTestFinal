var submitBtn = document.querySelector("#review-submit-btn");
var text = document.querySelector("#review-text");
const url = window.location.href;

const productId = url.substring(url.lastIndexOf("/") + 1);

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

submitBtn.addEventListener('click', async function () {
    const selectedRating = document.querySelector('input[name="rating-input"]:checked');
    const decodedTokenResponse = await fetch(`https://localhost:7058/api/ui/Token/DecodeToken/decode?token=${authToken}`, {
        method: "GET"
    });
    var TokenJson = await decodedTokenResponse.json();
    var userId = TokenJson.id;

    if (selectedRating && text.value.trim() !== "") {
        const formData = new FormData();
        formData.append("ProductId", parseInt(productId));
        formData.append("AppUserId", userId);
        formData.append("Star", parseInt(selectedRating.value));
        formData.append("Text", text.value.trim());

        const response = await fetch("https://localhost:7058/api/admin/ProductReview/Create", {
            method: "POST",
            body: formData,
        });

        if (response.ok) {
            Swal.fire({
                icon: 'success',
                title: 'Review submitted successfully!',
                showConfirmButton: false,
                timer: 1500
            }).then(() => {
                window.location.href = `https://localhost:7283/Product/Index/${productId}`;
            });
        } else {
            Swal.fire({
                icon: 'error',
                title: 'Failed to submit the review!',
                text: 'Please try again later.',
                showConfirmButton: true
            });
        }
    } else {
        Swal.fire({
            icon: 'warning',
            title: 'Incomplete Input',
            text: 'Please select a rating and enter a review.',
            showConfirmButton: true
        });
    }
});
