namespace bombaDB.models
{
    internal class Courses
    {
        public int ID { get; set; }
        public string Title { get; set; }
        public List<Students> Students { get; set; }
    }
}
