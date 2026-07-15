using Sonny.RevitExtensions.RevitWrapper ;

namespace Sonny.Application.Infrastructure.Features.AdjustStructureBeam.Models ;

public sealed class BeamEndpointSupportInfo(
    FamilyInstanceWrapperBase beam,
    BeamEndpoint endpoint,
    XYZ beamPoint,
    XYZ beamDirection,
    ElementWrapperBase support,
    SupportElementType supportType,
    double rangeMin,
    double rangeMax,
    XYZ edgePoint,
    Transform transformViewInverse)
{
    public FamilyInstanceWrapperBase Beam { get ; } = beam ;
    public BeamEndpoint Endpoint { get ; } = endpoint ;
    public XYZ BeamPoint { get ; } = beamPoint ;
    public XYZ BeamDirection { get ; } = beamDirection ;
    public ElementWrapperBase Support { get ; } = support ;
    public SupportElementType SupportType { get ; } = supportType ;
    public double RangeMin { get ; } = rangeMin ;
    public double RangeMax { get ; } = rangeMax ;
    public XYZ EdgePoint { get ; set ; } = edgePoint ;
    public Transform TransformViewInverse { get ; } = transformViewInverse ;

    public XYZ Direction => Endpoint == BeamEndpoint.Start ? BeamDirection : BeamDirection.Negate() ;
}
