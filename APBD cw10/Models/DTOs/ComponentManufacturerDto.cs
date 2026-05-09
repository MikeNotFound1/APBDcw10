namespace APBD_cw10.Models.DTOs;

public class ComponentManufacturerDto
{
    public int Id { get; set; }
    public string Abbreviation { get; set; }
    public string FullName { get; set; }
    public DateOnly FoundationDate { get; set; }
}