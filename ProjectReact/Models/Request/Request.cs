namespace ProjectReact.Models.Request
{
    public class Request
    {
        public int first_value { get; set; }
        public int second_value { get; set; }
        public calType calType { get; set; }

    }
    public enum calType 
    {
        Addition,
        Subtraction,
        Multiplication,
        Division
    }
    


}
