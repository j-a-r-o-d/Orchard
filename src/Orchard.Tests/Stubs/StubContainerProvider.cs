using Autofac;

namespace Orchard.Tests.Stubs {
    public interface IContainerProvider {
        void EndRequestLifetime();
        ILifetimeScope ApplicationContainer { get; }
        ILifetimeScope RequestLifetime { get; }
    }

    public class StubContainerProvider : IContainerProvider {
        public StubContainerProvider(IContainer applicationContainer, ILifetimeScope requestContainer) {
            ApplicationContainer = applicationContainer;
            RequestLifetime = requestContainer;
        }

        public void EndRequestLifetime() {
            RequestLifetime.Dispose();
        }

        public ILifetimeScope ApplicationContainer { get; set; }

        public ILifetimeScope RequestLifetime { get; set; }
    }
}