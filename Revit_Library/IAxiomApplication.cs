namespace Revit_Library
{
    /// <summary>
    /// Defines a contract for application-level operations,
    /// version information, and document management.
    /// </summary>
    public interface IAxiomApplication
    {
        /// <summary>
        /// Gets the full name of the application version.
        /// </summary>
        string VersionName { get; }

        /// <summary>
        /// Gets the major version number of the application.
        /// </summary>
        string VersionNumber { get; }

        /// <summary>
        /// Retrieves the currently active document.
        /// </summary>
        /// <returns>The active IAxiomDocument instance.</returns>
        IAxiomDocument GetActiveDocument();

        /// <summary>
        /// Opens and activates a document from the specified file path.
        /// </summary>
        /// <param name="documentPath">The path of the document to open.</param>
        /// <returns>The opened IAxiomDocument instance.</returns>
        IAxiomDocument OpenDocument(string documentPath);
    }
}
