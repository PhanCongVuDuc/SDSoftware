// Licensed to the.NET Foundation under one or more agreements.
// The.NET Foundation licenses this file to you under the MIT license.

using Autodesk.Revit.Attributes ;
using Autodesk.Revit.UI ;
using Sonny.Application.Bases ;
using Sonny.Application.Presentation.PickedLinesStairGenerator.Views ;

namespace Sonny.Application.Commands ;

[Transaction(TransactionMode.Manual)]
public class PickedLinesStairGeneratorCommand : BaseExternalCommand
{
    protected override Result ExecuteInternal(ExternalCommandData commandData,
        ref string message,
        ElementSet elements)
    {
        var view = Host.GetService<PickedLinesStairGeneratorView>() ;
        view.Show() ;

        return Result.Succeeded ;
    }
}
