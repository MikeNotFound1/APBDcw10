namespace APBD_cw10.Models.DTOs;

public class ComponentDto
{
    public string Code { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public ComponentManufacturerDto ComponentManufacturer { get; set; }
    public ComponentTypeDto ComponentType { get; set; }
}