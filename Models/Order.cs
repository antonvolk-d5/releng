using System.ComponentModel.DataAnnotations;

namespace releng.Models
{
    public class Order
    {
        public int Id { get; set; }
        public int UserId { get; set; }//Покупатель
        [DataType(DataType.Date)]
        public DateTime DateOfIssue { get; set; }//Дата оформления
        public decimal Amount { get; set; }//Сумма заказа
        public List<Product>products { get; set; }//Товары в заказе
        public int OrderStatusId { get; set; }//Статус заказа
    }
}
