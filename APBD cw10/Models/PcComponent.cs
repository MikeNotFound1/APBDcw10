namespace APBD_cw10.Models;

public class PcComponent
{
    public int PCId { get; set; }
    public string ComponentCode { get; set; }
    public int Amount { get; set; }

    public Pc Pc { get; set; }
    public Component Component { get; set; }
}