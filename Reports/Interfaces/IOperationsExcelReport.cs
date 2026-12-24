using System;

namespace PolyclinicLab.Reports.Interfaces
{
    public interface IOperationsExcelReport
    {
        void Generate(DateTime from, DateTime to, string filePath);
    }
}
