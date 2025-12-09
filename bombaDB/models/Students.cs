namespace bombaDB.models
{
    internal class Students
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<Courses> Courses { get; set; }

    }
}
