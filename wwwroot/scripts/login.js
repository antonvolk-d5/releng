// Получаем элементы
const modal = document.getElementById('loginModal');
const openBtn = document.getElementById('openModal');
const closeBtn = document.querySelector('.close-button');

// Открыть модальное окно
openBtn.onclick = function() {
    modal.classList.add('show'); // Добавляем класс 'show' для отображения
}

// Закрыть по кнопке 'X'
closeBtn.onclick = function() {
    modal.classList.remove('show'); // Удаляем 'show'
}

// Закрыть по клику вне окна
window.onclick = function(event) {
    if (event.target == modal) {
        modal.classList.remove('show');
    }
    else if (event.target == mainCart) {
        mainCart.classList.remove('show');
        sidebar.classList.remove('active');
    }
}
// Закрыть по нажатию Esc
document.addEventListener('keydown', function(){
    modal.classList.remove('show');
});
