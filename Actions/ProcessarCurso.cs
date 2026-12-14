using System;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;

namespace DynamicsSdk.Actions
{
    public sealed class ProcessarCurso : IPlugin
    {
        public void Execute(IServiceProvider serviceProvider)
        {
            var context = (IPluginExecutionContext)serviceProvider.GetService(typeof(IPluginExecutionContext));
            if (context.MessageName != "dio_ProcessarCurso") return;
            Guid id;
            if (!context.InputParameters.Contains("CursoId") || !Guid.TryParse(context.InputParameters["CursoId"] as string, out id) || id == Guid.Empty)
                throw new InvalidPluginExecutionException("CursoId invalido.");
            var factory = (IOrganizationServiceFactory)serviceProvider.GetService(typeof(IOrganizationServiceFactory));
            var service = factory.CreateOrganizationService(context.UserId);
            var curso = service.Retrieve("dio_curso", id, new ColumnSet("dio_nome", "dio_cargahoraria"));
            context.OutputParameters["Resumo"] = string.Format("{0} - {1} horas", curso.GetAttributeValue<string>("dio_nome"), curso.GetAttributeValue<int>("dio_cargahoraria"));
        }
    }
}
