namespace DAV.Client.Models.LMS.Examination
{
    public class ExamDetail
    {
        public int ExamDetailId { get; set; }
        public int QuestionId { get; set; }
        public int ? UserAnswer { get; set; }// we can use this for the question which are Jumped and to revise the question using this proporty
        public int ExamId { get; set; }

        // Additional time useTimer Puase and start
        public required int CorrectAnswer { get; set; }
    }
}