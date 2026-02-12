document.addEventListener('DOMContentLoaded', function () {
    const mainImage = document.getElementById('mainImage');
    const thumbnails = document.querySelectorAll('.prodDet-imgList img');

    thumbnails.forEach(thumb => {
        thumb.addEventListener('click', function () {
            // Меняем путь основного изображения
            mainImage.src = this.getAttribute('data-full');
            // Опционально: можно добавить класс для выделения активной миниатюры
            thumbnails.forEach(t => t.classList.remove('active'));
            this.classList.add('active');
        });
    });
});