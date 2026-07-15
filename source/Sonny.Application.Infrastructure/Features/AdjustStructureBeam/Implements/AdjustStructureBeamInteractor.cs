using Autodesk.Revit.UI.Selection ;
using Sonny.Application.Domain.Entities.AdjustStructureBeam.Models ;
using Sonny.Application.Domain.Services ;
using Sonny.Application.Infrastructure.Features.AdjustStructureBeam.Services ;
using Sonny.Application.Infrastructure.Revit.Services ;
using Sonny.Application.UseCases.AdjustStructureBeam.Services ;
using Sonny.RevitExtensions.Extensions ;
using Sonny.RevitExtensions.Extensions.Elements ;

namespace Sonny.Application.Infrastructure.Features.AdjustStructureBeam.Implements ;

public class AdjustStructureBeamInteractor(
    IUIDocumentProvider uiDocumentProvider,
    ITransactionManagerFactory transactionManagerFactory,
    IBeamSupportAnalyzer beamSupportAnalyzer,
    ISupportAdjustStrategyFactory supportAdjustStrategyFactory,
    IResourceHelper resourceHelper) : IAdjustStructureBeamInteractor
{
    public void Execute(AdjustStructureBeamRequest request)
    {
        var uiDocument = uiDocumentProvider.GetUIDocument() ;
        var document = uiDocument.Document ;
        IList<Reference> references ;
        try {
            references = uiDocument.Selection.PickObjects(ObjectType.Element,
                resourceHelper.GetString("PickPromptSelectColumnsAndBeams")) ;
        }
        catch {
            return ;
        }

        var elements = references.Select(x => document.GetElement(x))
            .ToList() ;
        var elementIds = elements.Select(x => x.Id)
            .ToHashSet() ;
        var beams = elements.OfType<FamilyInstance>()
            .Where(x => x.IsBuiltInCategory(BuiltInCategory.OST_StructuralFraming)) ;

        var beamAnalyses = beamSupportAnalyzer.Collect(beams,
            elementIds) ;

        var allBeamEndpointSupportInfos = beamAnalyses.Select(x => x.StartSupport)
            .Concat(beamAnalyses.Select(x => x.EndSupport))
            .NonNull() ;
        var supportsByElement = allBeamEndpointSupportInfos.GroupBy(x => x.Support.Element.UniqueId) ;

        var transactionName = resourceHelper.GetString("TransactionAdjustBeam") ;
        using var transactionGroupManager = transactionManagerFactory.CreateGroup(transactionName) ;
        transactionGroupManager.Start() ;

        foreach (var group in supportsByElement) {
            try {
                var beamEndpointSupportInfos = group.ToList() ;
                var supportType = beamEndpointSupportInfos[0].SupportType ;
                supportAdjustStrategyFactory.GetStrategy(supportType)
                    .Adjust(beamEndpointSupportInfos,
                        request) ;
            }
            catch (Exception e) {
                // ignored
            }
        }

        transactionGroupManager.Assimilate() ;
    }
}
