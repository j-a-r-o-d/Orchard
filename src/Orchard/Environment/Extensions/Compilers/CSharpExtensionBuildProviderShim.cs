namespace Orchard.Environment.Extensions.Compilers {
    public class CSharpExtensionBuildProviderShim : IShim {
        public CSharpExtensionBuildProviderShim() {
            OrchardHostContainerRegistry.RegisterShim(this);
        }

        public IOrchardHostContainer HostContainer { get; set; }
    }
}
