namespace DAV.Client.Models.LMS.Examination
{
    public class Choice
    {
        public int ChoiceId { get; set; }
        public int QuestionId { get; set; }
        public required string Text { get; set; }
        public bool IsCorrect { get; set; }

        //public int QuestionId { get; set; }
    }
}
