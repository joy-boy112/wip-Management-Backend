using System.ComponentModel.DataAnnotations;

namespace wipmanagement.api.Models
{
    public class Prediction
    {
        [Key]
        public int PredictionId { get; set; }

        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;

        public DateTime PredictedDate { get; set; }

        public int PredictedDemand { get; set; }
    }
}