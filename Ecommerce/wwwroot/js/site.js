document.addEventListener("DOMContentLoaded", () => {
    const cartButtons = document.querySelectorAll(".add-to-cart-btn");
    const cartBadge = document.querySelector(".cart-badge, .navbar .badge");

    cartButtons.forEach((button) => {
        button.addEventListener("click", () => {
            if (cartBadge) {
                let currentCount = parseInt(cartBadge.textContent) || 0;
                cartBadge.textContent = currentCount + 1;
            }

            const originalText = button.textContent;
            button.textContent = "Added ✓";
            button.style.backgroundColor = "#1c2024";
            button.style.color = "#ffffff";

            setTimeout(() => {
                button.textContent = originalText;
                button.style.backgroundColor = "";
                button.style.color = "";
            }, 1000);
        });
    });
});