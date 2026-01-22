namespace StudentMarket.Models
{
    public class Faculty
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public ICollection<ApplicationUser>? Students { get; set; }
    }
}
