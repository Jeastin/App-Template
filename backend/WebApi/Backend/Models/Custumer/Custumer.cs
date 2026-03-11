using System.ComponentModel.DataAnnotations;

namespace Backend.Models.Custumer
{
    public class Custumer
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Phone { get; set; }

        public int AccountId { get; set; }

        public bool? Active { get; set; }

        public DateTime? CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

    }
}
