namespace WinFormsApp1
{
    [Serializable]
    public class Person
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string Email { get; set; }

        public override string ToString()
        {
            return $"{Name} ({Age}) - {Email}";
        }
    }
}