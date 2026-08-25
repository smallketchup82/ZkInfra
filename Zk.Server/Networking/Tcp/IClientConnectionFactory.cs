using System.Net.Sockets;

namespace Zk.Server.Networking.Tcp;

/// <summary>
/// Creates configured connection owners for sockets accepted by the TCP listener.
/// </summary>
/// <remarks>
/// This is currently a narrow construction seam. Retain it only while it provides meaningful
/// lifetime or dependency ownership; DDD does not require an interface for every concrete type.
/// </remarks>
internal interface IClientConnectionFactory
{
    /// <summary>
    /// Creates the sole owner of an accepted socket's processing lifecycle.
    /// </summary>
    /// <param name="connectionId">The process-local identifier used to correlate the connection.</param>
    /// <param name="socket">The accepted socket. Ownership transfers to the returned connection.</param>
    /// <returns>A configured connection that has not yet started processing.</returns>
    ClientConnection Create(long connectionId, Socket socket);
}
