namespace Sonny.Application.Infrastructure.Features.PickedLinesStairGenerator.Models ;

public enum EndConnectionBuildStatus
{
    Success,
    NeedsFallback
}

public sealed class EndConnectionBuildResult
{
    public EndConnectionBuildStatus Status { get ; init ; }

    public Solid? Solid { get ; init ; }

    public static EndConnectionBuildResult Success(Solid solid) =>
        new() { Status = EndConnectionBuildStatus.Success, Solid = solid } ;

    public static EndConnectionBuildResult NeedsFallback() =>
        new() { Status = EndConnectionBuildStatus.NeedsFallback } ;
}
