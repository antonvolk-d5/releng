namespace releng.Models
{
    public class Product
    {
        public int Id { get; set; }
        public int Article { get; set; }//Артикул
        public string Nominal { get; set; }//Номинал
        public int Year { get; set; }//год выпуска
        public string? Grade { get; set; }//оценка состояния
        public string? Ruler { get; set; }//правитель
        public string? Description { get; set; }//Описание
        public int CategoryId { get; set; }//категория
        public string? ImgMain {  get; set; }//Главная картинка
        public List<string>? ListImg { get; set; }
        public decimal Price { get; set; } = decimal.Zero;//Цена
        public decimal? PriceDiscount { get; set;} = decimal.Zero;

    }
}
