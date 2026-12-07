namespace MyIslands
{
    public class IslandModel
    {
        public string Name { get; set; } = "";
        public string Image { get; set; } = "";
        public string Description { get; set; } = "";
        public string Region { get; set; } = "";
        public string Capital { get; set; } = "";

        public string[] Attractions { get; set; } = Array.Empty<string>();
    }
}