namespace WebAppHospital.Models;

public class Ward
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;
    
    public ICollection<Room> Rooms { get; set; } = new List<Room>();
    public ICollection<Admission> Admissions { get; set; } = new List<Admission>();
}