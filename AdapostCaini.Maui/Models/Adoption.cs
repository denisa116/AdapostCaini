namespace AdapostCaini.Maui.Models;

public class Adoption
{
    public int ID { get; set; }
    public DateTime AdoptionDate { get; set; }

    public int? DogID { get; set; }
    public int? AdopterID { get; set; }

    public string? Notes { get; set; }
}

