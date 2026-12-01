using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using SpendAudit.Application.Features.Auth.Services;
using SpendAudit.Application.Features.Gastos.Services;
using SpendAudit.Application.Features.Politicas.Services;
using SpendAudit.Application.Features.Usuarios.Services;

namespace SpendAudit.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        ValidatorOptions.Global.DefaultRuleLevelCascadeMode = CascadeMode.Stop;

        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IGastosService, GastosService>();
        services.AddScoped<IPoliticasService, PoliticasService>();
        services.AddScoped<IUsuariosService, UsuariosService>();
        services.AddSingleton<MotorAuditoria>();

        return services;
    }
}
