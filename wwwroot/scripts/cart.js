let cart = [];
const cartList = document.getElementById('cart-items');
const cartTotal = document.getElementById('cart-total');
const mainCart = document.getElementById('mainCard');
const sidebar = document.getElementById('cart-sidebar');
const openBtnCart = document.getElementById('open-card');
const badge = document.querySelector('.notification-badge');
const message = document.querySelector('.product-added-message');

// Открыть модальное окно
openBtnCart.onclick = function() {
    sidebar.classList.add('active');
    mainCart.classList.add('show'); // Добавляем класс 'show' для отображения         
}
// Добавление товара
document.querySelectorAll('.add-to-cart').forEach(button => {
    button.addEventListener('click', () => {
        const item = {
            img:{
                src: button.dataset.imageSrc,
            },
            name: button.dataset.name,
            price: parseInt(button.dataset.price)
        };
        cart.push(item);
        updateCart();
        // Логика добавления
        badge.classList.remove('hidden');
        badge.textContent = parseInt(badge.textContent || 0) + 1;
        // Показать сообщение
        message.classList.add('show');
        // Скрыть сообщение через 2 секунды
        setTimeout(() => {
            message.classList.remove('show');
        }, 2000);
    });
});
// Обновление интерфейса❌
function updateCart() {
    cartList.innerHTML = cart.map((item, index) => `
        <li class="cart-item">
            <div style="height='70'"><img src="${item.img.src}" width='70'></div> ${item.name} - ${item.price} руб.
        <span class="close-button-cart" onclick="removeItem(${index})">&times;</span>
        </li>
    `).join('');
    const total = cart.reduce((sum, item) => sum + item.price, 0);
    cartTotal.innerText = total;
}
function removeItem(index) {
    badge.textContent = parseInt(badge.textContent || 0) - 1;
    if(badge.textContent == 0)
        badge.classList.add('hidden');
    cart.splice(index, 1);
    updateCart();
}
//Закрытие корзины по кнопке 'X'
document.querySelector('.close-button-cart').onclick = () => {
    mainCart.classList.remove('show');
    sidebar.classList.remove('active');
};
// Закрыть по клику вне окна
// window.onclick = function(event) {
//     if (event.target == mainCart) {
//         mainCart.classList.remove('show');
//         sidebar.classList.remove('active');
//     }
// }
// Закрыть по нажатию Esc
document.addEventListener('keydown', function(){
    mainCart.classList.remove('show');
    sidebar.classList.remove('active');
});


document.querySelector('.checkout-button').addEventListener('click', function(event) {
  // event.preventDefault(); // Отменяет стандартную отправку формы

  // Пример валидации
  const emailInput = document.getElementById('email');
  if (emailInput.value === '') {
    alert('Пожалуйста, введите ваш email!');
    event.preventDefault(); // Прекращаем отправку, если email пуст
    return;
  }

  // Пример отправки через AJAX (если нужно)
  // fetch('/api/checkout', {
  //   method: 'POST',
  // data: { email: emailInput.value },
  // headers: { 'Content-Type': 'application/json' }
  // })
  // .then(response => response.json())
  // .then(data => console.log(data))
  // .catch(error => console.error('Error:', error));

  console.log('Кнопка нажата, форма отправлена (или подготовлена к отправке)');
});