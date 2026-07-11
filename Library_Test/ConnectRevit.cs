using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Revit_Library;

namespace Library_Test
{
    [Transaction(TransactionMode.Manual)]
    [Regeneration(RegenerationOption.Manual)]
    public class ConnectRevit : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIApplication uIApplication = commandData.Application;
            IAxiomApplication axiomApplication = new AxiomApplication(uIApplication);
            IAxiomDocument axiomDocument = axiomApplication.GetActiveDocument();

            string docName = axiomDocument.DocumentName;
            TaskDialog.Show("Revit Document", $"The active document name is: {docName}");
            return Result.Succeeded;
        }
    }
}
