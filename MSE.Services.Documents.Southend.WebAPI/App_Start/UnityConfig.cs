using System;
using System.Collections.Generic;
using System.Configuration;
using Microsoft.Practices.Unity;
using Microsoft.Practices.Unity.InterceptionExtension;
using MSB.ACP.Portal.Infrastructure.Logging;
using MSB.Common.Services.Logging.Interfaces;
using MSB.Common.Services.Logging.Models;
using MSE.Services.Documents.Southend.Common.Model;
using MSE.Services.Documents.Southend.Converters;
using MSE.Services.Documents.Southend.EForms.K2.Repository;
using MSE.Services.Documents.Southend.IOC;
using MSE.Services.Documents.Southend.K2.APIClient;
using MSE.Services.Documents.Southend.Security;
using MSE.Services.Documents.Southend.Services;
using MSE.Services.Documents.Southend.Services.Document;
using MSE.Services.Documents.Southend.Services.Document.Providers;
using MSE.Services.Documents.Southend.Services.Logging;
using MSE.Services.Documents.Southend.Services.PAS;
using MSE.Services.Documents.Southend.Services.ReportIT;

namespace MSE.Services.Documents.Southend.WebAPI
{
    /// <summary>
    /// Specifies the Unity configuration for the main container.
    /// </summary>
    public class UnityConfig
    {
        #region Unity Container
        private static Lazy<IUnityContainer> container = new Lazy<IUnityContainer>(() =>
        {
            var container = new UnityContainer();
            RegisterTypes(container);
            return container;
        });

        /// <summary>
        /// Gets the configured Unity container.
        /// </summary>
        public static IUnityContainer GetConfiguredContainer()
        {
            return container.Value;
        }
        #endregion

        /// <summary>Registers the type mappings with the Unity container.</summary>
        /// <param name="container">The unity container to configure.</param>
        /// <remarks>There is no need to register concrete types such as controllers or API controllers (unless you want to 
        /// change the defaults), as Unity allows resolving a concrete type even if it was not previously registered.</remarks>
        public static void RegisterTypes(IUnityContainer container)
        {
            // NOTE: To load from web.config uncomment the line below. Make sure to add a Microsoft.Practices.Unity.Configuration to the using statements.
            // container.LoadConfiguration();


            /* Website Infrastructure */
            container.RegisterType<ICurrentUserResolver, HttpCurrentUserResolver>(new ContainerControlledLifetimeManager());

            container.RegisterType<ISystemResolver, SystemResolver>(new ContainerControlledLifetimeManager());
            container.RegisterType<IOCResolver, UnityContainerResolver>(new ContainerControlledLifetimeManager());


            container.RegisterType<ILogging<ILog>, GenericLogger>(new ContainerControlledLifetimeManager(), new InjectionConstructor(
                new ResolvedParameter<ILoggingService>(),
                new List<string>() { "FATAL", "ERROR" }
                ));


            container.RegisterType<IPortalServiceProvidersService, PortalServiceProvidersService>();
            container.RegisterType<ISystemRecordTypeService, SystemRecordTypeService>(new ContainerControlledLifetimeManager());
            container.RegisterType<ISpecialityTypeService, SpecialityTypeService>(new ContainerControlledLifetimeManager());
            container.RegisterType<IEFormsRepository<Document>, K2EFormRepository>(new PerThreadLifetimeManager());

            container.RegisterType<ILoggingService, LoggingService>(new ContainerControlledLifetimeManager());

            container.RegisterType<IDocumentReportingService, CEDDocumentReportingService>(new PerRequestLifetimeManager(),
                new Interceptor<InterfaceInterceptor>(),
                new InterceptionBehavior<Caching.GetReportedDocumentsForPatientCaching>()
                );

            container.RegisterType<IDocumentConverterAPI, DocumentConverterAPI2>(new ContainerControlledLifetimeManager(), new InjectionConstructor(
                  new ResolvedParameter<ILogging<ILog>>(),
                  ConfigurationManager.AppSettings["DocumentConverterAPIBaseAddress"],
                  ConfigurationManager.AppSettings["DocumentConverterAPIBaseRoute"]
              ));

            container.RegisterType<IK2API, K2WebAPI>(
                new ContainerControlledLifetimeManager(),
                new InjectionConstructor(
                ConfigurationManager.AppSettings["K2APIBaseAddress"],
                ConfigurationManager.AppSettings["K2APIBaseRoute"]
            )
            );

            /* Document Providers */
            container.RegisterType<IDocumentProvider<Document>, CEDDocumentProvider>("CED", new PerThreadLifetimeManager());
            container.RegisterType<IDocumentProvider<Document>, CEDMDocumentProvider>("CEDM", new PerThreadLifetimeManager());
            container.RegisterType<IDocumentProvider<Document>, K2DocumentProvider>("K2", new PerThreadLifetimeManager());


            /* CED */

            container.RegisterType<IPatientService, SOHPatientService>(new ContainerControlledLifetimeManager());

            container.RegisterType<IPASAPI, CEDPASWebAPI>(
               new ContainerControlledLifetimeManager(),
               new InjectionConstructor(
                   new ResolvedParameter<ILogging<ILog>>(),
                   ConfigurationManager.AppSettings["APIBaseAddress"],
                   ConfigurationManager.AppSettings["APIBaseRoute"],
                   ConfigurationManager.AppSettings["PASServiceDomain"],
                   ConfigurationManager.AppSettings["PASServiceAccount"],
                   ConfigurationManager.AppSettings["PASServicePassword"]
                   ),
                    new Interceptor<InterfaceInterceptor>(),
                    new InterceptionBehavior<Caching.PatientCachingInterceptionBehavior>()
              );

            container.RegisterType<IDocumentService, SOHDocumentService>(new ContainerControlledLifetimeManager());


            container.RegisterTypes(
               AllClasses.FromAssemblies(),
               WithMappings.FromMatchingInterface,
               WithName.Default,
               WithLifetime.ContainerControlled
            );
        }
    }
}
