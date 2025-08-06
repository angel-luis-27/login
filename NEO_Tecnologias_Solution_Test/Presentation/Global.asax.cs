using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using System.Web;
using Autofac;
using MediatR;
using System.Linq;
using Autofac.Integration.Mvc;
using Service.LoginService.DTOs;
using Service.LoginService.Queries;
using System;
using DataAccess.Contracts;
using DataAccess.Repositories;
using Service.StateIncidentTechnicalServices.DTOs;
using Service.StateIncidentTechnicalServices.Queries;
using DataAcces.Persistence.Contracts;
using DataAcces.Persistence.Context;
using AutoMapper;
using System.Reflection;
using Service.PriorityServices.Queries;
using Service.PriorityServices.DTOs;
using Service.TechnicalServices.Queries;
using Service.TechnicalServices.DTOs;
using Service.UserServices.DTOs;
using Service.UserServices.Queries;
using Service.Incident.Commands;
using Service.Incident.DTOs;
using Service.Incident.Queries;

namespace NEO_Tecnologias_Monolith
{
    public class MvcApplication : HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            MappConfiguration.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);

            var builder = new ContainerBuilder();

            // Registrar controladores
            builder.RegisterControllers(typeof(MvcApplication).Assembly);

            // Registrar MediatR
            builder.RegisterType<Mediator>().As<IMediator>().InstancePerRequest();

            // Registrar manejadores de MediatR
            builder.RegisterAssemblyTypes(typeof(MvcApplication).Assembly)
                .Where(t => t.GetInterfaces()
                    .Any(i => i.IsGenericType &&
                        (i.GetGenericTypeDefinition() == typeof(IRequestHandler<,>))))
                .AsImplementedInterfaces();

            // Registrar especificamente tu query handler
            builder.RegisterType<VerifiedUserQuery>()
                .As<IRequestHandler<GetUserByCedulaRequestDTO, GetUserByCedulaResponseDTO>>()
                .InstancePerRequest();

            builder.RegisterType<NEOTecnologiasDbContext>().As<INEOTecnologiasDbContext>()
                .InstancePerRequest();

            builder.Register(c => new MapperConfiguration(cfg =>
            {
                cfg.AddProfiles(Assembly.GetExecutingAssembly());
            })).AsSelf().SingleInstance();

            builder.Register(c => c.Resolve<MapperConfiguration>().CreateMapper()).As<IMapper>()
                .InstancePerRequest();

            // Registrar el repositorio ✅
            builder.RegisterType<PriorityRepository>()
                .As<IPriorityRepository>()
                .InstancePerRequest();

            // Registrar especificamente tu query handler
            builder.RegisterType<GetAllPrioritiesQuery>()
                .As<IRequestHandler<GetAllPrioritysRequestDTO,
                    GetAllPrioritysResponseDTO>>()
                .InstancePerRequest();

            // Registrar el repositorio ✅
            builder.RegisterType<StateIncidentTechnicalRepository>()
                .As<IStateIncidentTechnicalRepository>()
                .InstancePerRequest();

            // Registrar especificamente tu query handler
            builder.RegisterType<GetAllStatesIncidentsTechnicalsQuery>()
                .As<IRequestHandler<GetAllStatesIncidentsTechnicalsRequestDTO, 
                    GetAllStatesIncidentsTechnicalsResponseDTO>>()
                .InstancePerRequest();

            // Registrar el repositorio ✅
            builder.RegisterType<TechnicalRepository>()
                .As<ITechnicalRepository>()
                .InstancePerRequest();

            // Registrar especificamente tu query handler
            builder.RegisterType<GetAllTechnicalsQuery>()
                .As<IRequestHandler<GetAllTechnicalsRequestDTO,
                    GetAllTechnicalsResponseDTO>>()
                .InstancePerRequest();

            // Registrar el repositorio ✅
            builder.RegisterType<UserRepository>()
                .As<IUserRepository>()
                .InstancePerRequest();

            // Registrar especificamente tu query handler
            builder.RegisterType<GetAllUsersQuery>()
                .As<IRequestHandler<GetAllUsersRequestDTO,
                    GetAllUsersResponseDTO>>()
                .InstancePerRequest();

            // Registrar el repositorio ✅
            builder.RegisterType<IncidentTechnicalRepository>()
                .As<IIncidentTechnicalRepository>()
                .InstancePerRequest();

            // Registrar especificamente tu query handler
            builder.RegisterType<CreateIncidentCommand>()
                .As<IRequestHandler<CreateIncidentRequestDto,
                    CreateIncidentResponseDTO>>()
                .InstancePerRequest();

            // Registrar el repositorio ✅
            builder.RegisterType<IncidentTechnicalRepository>()
                .As<IIncidentTechnicalRepository>()
                .InstancePerRequest();

            // Registrar especificamente tu query handler
            builder.RegisterType<GetAllIncidentsTechnicalsQuery>()
                .As<IRequestHandler<GetAllIncidentsRequestDTO,
                    GetAllIncidentsResponseDTO>>()
                .InstancePerRequest();

            // Corrección en el registro del ServiceFactory
            builder.Register<ServiceFactory>(context =>
            {
                var c = context.Resolve<IComponentContext>();
                return type =>
                {
                    try
                    {
                        return c.Resolve(type);
                    }
                    catch (Exception ex)
                    {
                        return null;
                    }
                };
            });

            // Crear el contenedor
            var container = builder.Build();

            // Establecer el solucionador de dependencias
            DependencyResolver.SetResolver(new AutofacDependencyResolver(container));
        }
    }
}