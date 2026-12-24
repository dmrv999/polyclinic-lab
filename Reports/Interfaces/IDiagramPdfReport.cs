using System;

namespace PolyclinicLab.Reports.Interfaces
{
    public interface IDiagramPdfReport
    {
        void Generate(DateTime date, string filePath);
    }
}
