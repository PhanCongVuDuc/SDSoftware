namespace Sonny.Application.Infrastructure.Features.PickedLinesStairGenerator.Models ;

public sealed class StairPickSnapshot
{
    public required IReadOnlyList<Curve> WalkingPathCurves { get ; init ; }

    public required IReadOnlyList<Curve> RiserCurves { get ; init ; }

    public required IReadOnlyList<Curve> InnerBoundaryCurves { get ; init ; }

    public required IReadOnlyList<Curve> OuterBoundaryCurves { get ; init ; }

    public Level? LevelBottom { get ; init ; }

    public Level? LevelTop { get ; init ; }
}
