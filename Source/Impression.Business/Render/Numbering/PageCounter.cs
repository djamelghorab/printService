// (c) Copyright 2025 Swiss Post Ltd.

using System.Text;

namespace Impression.Business.Render.Numbering;

public class PageCounter
{
    public int Capture { get; set; }
    public StringBuilder Content { get; }

    public int FirstPage { get; set; }
    public int LastPage { get; set; }
    public int BannerStart { get; set; }
    public int BannerEnd { get; set; }

    public PageCounter()
    {
        Capture = 0;
        Content = new StringBuilder();
    }
}
