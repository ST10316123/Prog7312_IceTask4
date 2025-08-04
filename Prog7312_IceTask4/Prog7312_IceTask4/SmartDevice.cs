namespace Prog7312_IceTask4
{
    public class SmartDevice
    {
        public string Name { get; set; }
        public string Status { get; set; }

        public override string ToString()
        {
            return $"{Name} - {Status}";
        }
    }
}
