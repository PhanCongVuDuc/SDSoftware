// Licensed to the.NET Foundation under one or more agreements.
// The.NET Foundation licenses this file to you under the MIT license.


using Autodesk.Revit.Attributes ;
using Autodesk.Revit.UI ;
using Sonny.Application.Bases ;
using Sonny.Application.Presentation.AdjustStructureBeam.Views ;

namespace Sonny.Application.Commands ;

[Transaction(TransactionMode.Manual)]
public class AdjustStructureBeamCommand : BaseExternalCommand
{
    protected override Result ExecuteInternal(ExternalCommandData commandData,
        ref string message,
        ElementSet elements)
    {
        var view = Host.GetService<AdjustStructureBeamView>() ;
        view.Show() ;

        return Result.Succeeded ;
    }
}
