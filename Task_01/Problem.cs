namespace Task_01
{
    public enum ProblemTypes
    {
        Home,
        Work
    }
    public class Problem
    {
        public string ProblemName{ get; set; }
        public string Description { get; set; }
        public int Priority { get; set; }
        public ProblemTypes ProblemType { get; set; }   
        
        public override string ToString()
        {
            return Description;
        }
    }
}
