namespace Whiteboard.Server.Models;

public class UserConnection
{
    //  default!; It means:
    // default: "Start this off as null."
    // !: "Ignore the warning that I'm assigning null to a non-nullable string."
    public string ConnectionId {get ; set;} = default!;
    public string UserName {get; set;} = default!;

    public string Color {get; set;} = default!;
}