namespace APBD_cw10.Models.DTOs;

public class PcWithComponentsDto : PcDto
{
    public List<PcComponentDto> Components { get; set; } = new List<PcComponentDto>();
}