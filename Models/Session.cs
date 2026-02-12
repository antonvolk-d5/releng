using System.ComponentModel.DataAnnotations;

namespace releng.Models
{
    public class Session
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        [DataType(DataType.Date)]
        public DateTime ConnectionDate { get; set; }
    }
}
