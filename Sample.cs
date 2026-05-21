using System;

namespace Lab11.Models
{
    public class Sample
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = "Other"; // DNA/RNA/Protein/Other
        public DateTime DateTaken { get; set; } = DateTime.Now;
        public string Description { get; set; } = string.Empty;

        public override string ToString()
        {
            return $"{Id} | {Name}";
        }
    }
}