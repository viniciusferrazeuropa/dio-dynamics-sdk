using System;
using System.Net.Mail;
using Microsoft.Xrm.Sdk;

namespace DynamicsSdk.Plugins
{
    public sealed class ValidarInstrutor : IPlugin
    {
        public void Execute(IServiceProvider serviceProvider)
        {
            var context = (IPluginExecutionContext)serviceProvider.GetService(typeof(IPluginExecutionContext));
            if (context.MessageName != "Create" || !context.InputParameters.Contains("Target")) return;
            var target = context.InputParameters["Target"] as Entity;
            if (target == null || target.LogicalName != "dio_instrutor") return;
            var email = target.GetAttributeValue<string>("dio_email");
            try
            {
                if (string.IsNullOrWhiteSpace(email) || new MailAddress(email).Address != email)
                    throw new FormatException();
            }
            catch (FormatException)
            {
                throw new InvalidPluginExecutionException("Informe um e-mail valido para o instrutor.");
            }
        }
    }
}
