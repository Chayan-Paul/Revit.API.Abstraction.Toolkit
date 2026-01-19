using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Revit_Library;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_Testing
{
    [Transaction(TransactionMode.Manual)]
    [Regeneration(RegenerationOption.Manual)]
    internal class CommandTesting : IExternalCommand
    {       
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIApplication uiApp = commandData.Application;
            IAxiomApplication axiomApp = new AxiomApplication(uiApp);
            IAxiomDocument axiomDocument = axiomApp.GetActiveDocument();
            if(axiomDocument == null)
            {
                message = "No active document found.";
                return Result.Failed;
            }
            else
            {
                TaskDialog.Show("Axiom Test", $"Active Document Title: {axiomDocument.DocumentName}\nApplication Version: {axiomApp.ApplicationVersion}");
            }

                return Result.Succeeded;
        }
    }
}
