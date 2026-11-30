const form = document.getElementById("registerForm");
const statusText = document.getElementById("status");

form.addEventListener("submit", async (event) => {
    event.preventDefault(); // Останавливаем стандартную перезагрузку страницы браузером!

    const emailValue = document.getElementById("email").value;
    const passwordValue = document.getElementById("password").value;

    const payload = {
        email: emailValue,
        password_hash: passwordValue
    };

    try {
        const response = await fetch("https://localhost:7024/api/testitems", {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(payload)
        });

        if (response.ok) {
            const result = await response.json(); // Читаем вернувшийся объект с новым id
            statusText.textContent = `Готово! Пользователь создан с ID: ${result.id}`;
            form.reset(); // Очищаем поля формы
        } else {
            statusText.textContent = `Ошибка сервера: ${response.status}`;
        }
    } catch (error) {
        statusText.textContent = "Не удалось достучаться до API. Проверь, запущен ли проект в Visual Studio и включён ли CORS!";
        console.error(error);
    }
});