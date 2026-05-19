namespace APBD7.DTO;

public class PCComponentInnerDto
{
    public int Amount { get; set; }
    public ComponentDetailsDto Component { get; set; } = null!;
}