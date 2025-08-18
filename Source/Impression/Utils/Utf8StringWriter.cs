// (c) Copyright 2025 Swiss Post Ltd.

using System.IO;
using System.Text;

namespace Impression.Utils
{
    public class Utf8StringWriter : StringWriter
    {
        public override Encoding Encoding => Encoding.UTF8;
    }
}
