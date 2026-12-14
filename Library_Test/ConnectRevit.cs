using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Revit_Library;
using Revit_Library.AxiomElement;
using Revit_Library.AxiomView;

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
            IAxiomPlanView axiomPlanView = axiomDocument.ActiveView;
            IAxiomElement axiomElement = axiomPlanView.GetElementInView(530082);
            List<IAxiomElement> connectedElements = axiomPlanView.GetListOfConnectedElement(axiomElement);






            //  string docName = axiomDocument.DocumentName;
            //TaskDialog.Show("Revit Document", $"The active document name is: {docName}");
            return Result.Succeeded;
        }
    }
}
