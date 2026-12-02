using System.IO;

namespace Equivalence.Sut;

public sealed class SessionStore
{
    public void OpenSession() => File.Open("/var/lib/app/session.db", FileMode.Open);
}
