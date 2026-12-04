using System;
using System.Threading;
using STEMApp.Core.Interfaces;

namespace STEMApp.Infrastructure.Tenancy
{
    /// <summary>
    /// AsyncLocal-backed <see cref="ICurrentTenant"/>. Resolved per-request from
    /// the authenticated principal by request-scoped setup code (Phase 2 wires
    /// this into middleware/DI); defaults to no organization / no platform scope.
    /// </summary>
    public class CurrentTenant : ICurrentTenant
    {
        private static readonly AsyncLocal<bool> PlatformScopeFlag = new();

        public Guid? OrganizationId { get; set; }

        public bool IsPlatformScopeActive => PlatformScopeFlag.Value;

        public IDisposable EnterPlatformScope()
        {
            var previous = PlatformScopeFlag.Value;
            PlatformScopeFlag.Value = true;
            return new PlatformScopeToken(() => PlatformScopeFlag.Value = previous);
        }

        private sealed class PlatformScopeToken : IDisposable
        {
            private readonly Action _onDispose;
            private bool _disposed;

            public PlatformScopeToken(Action onDispose) => _onDispose = onDispose;

            public void Dispose()
            {
                if (_disposed) return;
                _disposed = true;
                _onDispose();
            }
        }
    }
}
