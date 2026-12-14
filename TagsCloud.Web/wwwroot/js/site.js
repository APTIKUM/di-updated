const form = document.getElementById("cloud-settings-form");
const image = document.getElementById("cloud-image");
const statusMessage = document.getElementById("cloud-status");
const generateButton = form.querySelector('button[type="submit"]');

form.addEventListener("submit", async (event) => {
    event.preventDefault();
    if (generateButton.disabled) return;
    generateButton.disabled = true;
    statusMessage.textContent = "Генерируем облако…";
    try {
        const response = await fetch(form.action, { method: "POST", body: new FormData(form) });
        if (!response.ok) {
            statusMessage.textContent = response.status === 400
                ? (await response.text()) || "Проверьте файл и настройки."
                : "Не удалось сгенерировать облако.";
            return;
        }
        const previousUrl = image.src;
        image.src = URL.createObjectURL(await response.blob());
        image.hidden = false;
        if (previousUrl) URL.revokeObjectURL(previousUrl);
        statusMessage.textContent = "";
    } catch {
        statusMessage.textContent = "Не удалось получить изображение. Попробуйте ещё раз.";
    } finally {
        generateButton.disabled = false;
    }
});
