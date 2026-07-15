using Sonny.Application.Domain.Services ;
using Sonny.Application.Infrastructure.Features.AdjustStructureBeam.Models ;
using Sonny.Application.Infrastructure.Features.AdjustStructureBeam.Services ;

namespace Sonny.Application.Infrastructure.Features.AdjustStructureBeam.Implements ;

public sealed class BeamEndpointAdjuster(
    ITransactionManagerFactory transactionManagerFactory,
    IResourceHelper resourceHelper) : IBeamEndpointAdjuster
{
    public void Adjust(BeamEndpointSupportInfo info,
        double clearance)
    {
        if (info.Beam.FamilyInstance.Location is not LocationCurve locationCurve) {
            return ;
        }

        var otherEndIndex = info.Endpoint == BeamEndpoint.Start ? 1 : 0 ;
        var endPoint = locationCurve.Curve.GetEndPoint(otherEndIndex) ;
        var modifyPoint = info.EdgePoint + info.Direction * clearance ;

        using var transaction = transactionManagerFactory.Create(resourceHelper.GetString("TransactionAdjustBeam"),
            [FailurePreprocessorType.SuppressWarnings]) ;
        transaction.Start() ;
        locationCurve.Curve = info.Endpoint == BeamEndpoint.Start
            ? Line.CreateBound(modifyPoint,
                endPoint)
            : Line.CreateBound(endPoint,
                modifyPoint) ;
        transaction.Commit() ;
    }
}
