using ObjCRuntime;
using UIKit;

namespace Sample;

public class Program
{
    // This is the main entry point of the application.
    // To use a different Application Delegate, pass its type here.
    static void Main(string[] args)
    {
        UIApplication.Main(
            args,
            null,
            typeof(AppDelegate));
    }
}
