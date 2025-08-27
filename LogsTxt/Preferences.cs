using static LogsTxt.Form1;

namespace LogsTxt
{
    public class Preferences
    {
        public string UserId { get; set; }
        public string[] Folders { get; set; }
        public Filter[] Filters { get; set; }

        public class Filter
        {
            public string Name { get; set; }
            public string SearchTerm { get; set; }
            public EGroupInterval DisplayInterval { get; set; }
        }
    }
}
