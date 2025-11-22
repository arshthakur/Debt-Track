namespace MakeAppointment_DAL.Models
{
    public class User
    {
        public int DepartmentId { get; set; }
       
        public Guid userId { get; set; }
      

        public string? userName { get; set; }
      

        public string? password { get; set; }

        public int role { get; set; }
    }
}
