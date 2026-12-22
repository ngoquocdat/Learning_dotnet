namespace Kanban.Web.Infrastructure;

public static class WebApplicationExtensions
{
    public static void MapEndpoints(this WebApplication app)
    {
        var group = typeof(EndpointGroupBase);
        foreach (var type in group.Assembly.ExportedTypes.Where(t => !t.IsAbstract && t.IsSubclassOf(group)))
        {
            var endpoint = (EndpointGroupBase)Activator.CreateInstance(type)!;
            endpoint.Map(app);
        }
    }
}
