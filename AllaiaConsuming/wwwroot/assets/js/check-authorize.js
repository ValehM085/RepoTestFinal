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

const signInButton = document.querySelector("#l-sign-in-button");
const logoutButton = document.querySelector("#l-logout-button");
const trackOrderButton = document.querySelector("#l-track-order-button");
const myOrdersButton = document.querySelector("#l-my-orders-button");
const myProfileButton = document.querySelector("#l-my-profile-button");

if (!isExpired) {
    signInButton.classList.add("d-none");
    logoutButton.classList.remove("d-none");
    trackOrderButton.classList.remove("d-none");
    myOrdersButton.classList.remove("d-none");
    myProfileButton.classList.remove("d-none");
} else {
    signInButton.classList.remove("d-none");
    logoutButton.classList.add("d-none");
    trackOrderButton.classList.add("d-none");
    myOrdersButton.classList.add("d-none");
    myProfileButton.classList.add("d-none");
}
