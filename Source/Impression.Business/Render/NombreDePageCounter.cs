using System.Text;

namespace Impression.Business.Render;

public class NombreDePageCounter
{
    public int Capture { get; set; }
    public StringBuilder Content { get; }

    public int FirstPage { get; set; }
    public int LastPage { get; set; }
    public int BannerStart { get; set; }
    public int BannerEnd { get; set; }

    public NombreDePageCounter()
    {
        Capture = 0;
        Content = new StringBuilder();
    }
}
