using System;
using System.Linq;
using Autofac;

namespace Orchard.Caching {
    public class CacheModule : Module {
        protected override void Load(ContainerBuilder builder) {
            builder.RegisterType<DefaultCacheManager>()
                .As<ICacheManager>()
                .InstancePerDependency();

            builder.ComponentRegistryBuilder.Registered += (sender, e) => {
                var registration = e.ComponentRegistration;
                var needsCacheManager = registration.Activator.LimitType
                    .GetConstructors()
                    .Any(x => x.GetParameters()
                        .Any(xx => xx.ParameterType == typeof(ICacheManager)));

                if (needsCacheManager) {
                    registration.Preparing += (s, pe) => {
                        var parameter = new TypedParameter(
                            typeof(ICacheManager),
                            pe.Context.Resolve<ICacheManager>(new TypedParameter(typeof(Type), registration.Activator.LimitType)));
                        pe.Parameters = pe.Parameters.Concat(new[] { parameter });
                    };
                }
            };
        }
    }
}
