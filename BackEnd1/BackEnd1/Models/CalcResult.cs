namespace Backend1.Models;

public class CalcResult
{
    public int First { get; set; }
    public int Second { get; set; }

    public int Add => First + Second;
    public int Sub => First - Second;
    public int Mult => First * Second;

    
    public int? Div =>
        Second == 0 ? (int?)null : First / Second;
}
