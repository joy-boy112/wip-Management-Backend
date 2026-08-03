namespace wipmanagement.api.DTOs
{
    public class PredictionCreateDto
    {
        public int ProductId { get; set; }
        public System.DateTime PredictedDate { get; set; }
        public int PredictedDemand { get; set; }
    }

    public class PredictionResponseDto
    {
        public int PredictionId { get; set; }
        public int ProductId { get; set; }
        public System.DateTime PredictedDate { get; set; }
        public int PredictedDemand { get; set; }
    }
}
