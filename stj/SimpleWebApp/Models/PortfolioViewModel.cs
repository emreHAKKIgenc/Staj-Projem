using System.Collections.Generic;

namespace SimpleWebApp.Models
{
    public class Project
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public string ProjectUrl { get; set; }
        public List<string> Technologies { get; set; }
    }

    public class Skill
    {
        public string Name { get; set; }
        public int Percentage { get; set; }
        public string Category { get; set; }
    }

    public class About
    {
        public string Name { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public string Email { get; set; }
        public string LinkedIn { get; set; }
        public string GitHub { get; set; }
    }

    public class PortfolioViewModel
    {
        public About AboutMe { get; set; }
        public List<Project> Projects { get; set; }
        public List<Skill> Skills { get; set; }
    }
}