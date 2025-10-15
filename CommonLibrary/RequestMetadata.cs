using System.Diagnostics;

namespace CommonLibrary;

public class RequestMetadata
{
    private string userId;
    
    public string UserId
    {
        get => userId;
        set
        {
            userId = value;
            Activity.Current?.SetTag(nameof(UserId), value);
        }
    }
}