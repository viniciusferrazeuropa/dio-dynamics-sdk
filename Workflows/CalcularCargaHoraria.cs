using System.Activities;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Workflow;

namespace DynamicsSdk.Workflows
{
    public sealed class CalcularCargaHoraria : CodeActivity
    {
        [Input("Quantidade de aulas")]
        [RequiredArgument]
        public InArgument<int> Quantidade { get; set; }
        [Input("Horas por aula")]
        [RequiredArgument]
        public InArgument<int> Horas { get; set; }
        [Output("Carga horaria total")]
        public OutArgument<int> Total { get; set; }
        protected override void Execute(CodeActivityContext context)
        {
            int quantidade = Quantidade.Get(context), horas = Horas.Get(context);
            if (quantidade < 0 || horas < 0 || (long)quantidade * horas > int.MaxValue)
                throw new InvalidPluginExecutionException("Carga horaria invalida.");
            Total.Set(context, quantidade * horas);
        }
    }
}
