document.addEventListener('DOMContentLoaded', function() {
    const scrollBtnTop = document.getElementById('scroll-to-top');
    const scrollBtnBottom = document.getElementById('scroll-to-bottom');
    const footerButtons = document.querySelector('.footer-buttons');

    // Функция для показа/скрытия кнопок при прокрутке
    window.addEventListener('scroll', function() {
        // Если прокручено больше 100px, показываем кнопки
        if (window.scrollY > 100) {
            footerButtons.classList.add('show-btn');
        } else {
            footerButtons.classList.remove('show-btn');
        }
    });

    // Обработчик для кнопки "Наверх" (плавная прокрутка)
    scrollBtnTop.addEventListener('click', function(e) {
        e.preventDefault(); // Предотвращаем стандартное действие ссылки
        window.scrollTo({
            top: 0,
            behavior: 'smooth' // Плавная прокрутка
        });
    });

    // Обработчик для кнопки "Вниз" (прокрутка в самый низ)
    scrollBtnBottom.addEventListener('click', function(e) {
        e.preventDefault();
        const htmlHeight = document.documentElement.scrollHeight;
        window.scrollTo({
            top: htmlHeight,
            behavior: 'smooth'
        });
    });
});