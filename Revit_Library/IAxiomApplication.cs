namespace Revit_Library
{
    public interface IAxiomApplication
    {
        string VersionName { get; }
        string ApplicationVersion { get; }       
        IAxiomDocument GetActiveDocument();

        IAxiomDocument OpenDocument(string documentPath);
    }
}
