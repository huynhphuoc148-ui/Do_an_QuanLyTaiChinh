//using ClosedXML.Excel;
using System;

namespace GUI.Forms
{
    internal class XLWorkbook : IDisposable
    {
        public object Worksheets { get; internal set; }

        public void Dispose()
        {
            throw new NotImplementedException();
        }

        internal void SaveAs(string fileName)
        {
            throw new NotImplementedException();
        }
    }
}