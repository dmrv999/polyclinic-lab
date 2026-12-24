namespace PolyclinicLab.Reports.Interfaces
{
    public interface IDirectoriesWordReport
    {
        void Generate(DirectorySelection selection, string filePath);
    }
}
