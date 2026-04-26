namespace ExaminationSystem.Models.MainModels
{
    public class PreRequsitCourse : BaseModel
    {
        [ForeignKey("MainCrs")]
        public int MainCrsId { get; set; }

        [ForeignKey("PreReqCrs")]
        public int PreReqCrsId { get; set; }

        public bool IsMandatory { get; set; }

        public Course MainCrs { get; set; }
        public Course PreReqCrs { get; set; }
    }
}
