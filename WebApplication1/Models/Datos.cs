using static System.Net.Mime.MediaTypeNames;

namespace WebApplication1.Models
{
    public class Datos
    {
    }

    public class WebHookResponseModel
    {
        public Entry[] entry { get; set; }
    }
    public class Entry
    {
        public Change[] changes { get; set; }
    }
    public class Change
    {
        public Value value { get; set; }
    }
    public class Value
    {
        public int ad_id { get; set; }
        public long form_id { get; set; }
        public long leadgen_id { get; set; }
        public int created_time { get; set; }
        public long page_id { get; set; }
        public int adgroup_id { get; set; }
        public Messages[] messages { get; set; }
    }
    public class Messages
    {
        public Text? text { get; set; }   // opcional
        public Button? button { get; set; } // nuevo campo
        public string from { get; set; }
        public string id { get; set; }
        public string type { get; set; }
    }

    public class Button
    {
        public string payload { get; set; }
        public string text { get; set; }
    }

    public class Text
    {
        public string body { get; set; }
    }
}
