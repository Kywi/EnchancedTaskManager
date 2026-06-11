namespace EnchancedTaskManager
{
    public struct ProcessData
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string User { get; set; }

        public ProcessData(int id, string name, string user)
        {
            Id = id;
            Name = name;
            User = user;
        }
    }
}