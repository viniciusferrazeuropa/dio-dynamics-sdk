# Criando Soluções Robustas no Dynamics 365 com a Extensão SDK

Projeto educacional DIO — Gestão de Cursos. Implementação de referência em C# para Dataverse, sem dados corporativos.

## Componentes
- Plugin ValidarInstrutor: valida e-mail na criação de um instrutor (PreValidation, síncrono).
- Action ProcessarCurso: recebe CursoId (String com GUID), consulta o curso e retorna Resumo (String).
- Workflow Assembly CalcularCargaHoraria: recebe quantidade de aulas e horas por aula (inteiros), retorna total.

## Pré-requisitos e compilação
Visual Studio com desenvolvimento desktop .NET, targeting pack .NET Framework 4.6.2, NuGet e Plugin Registration Tool (ou ferramenta equivalente no XrmToolBox). Abra DynamicsSdk.csproj, restaure pacotes e configure assinatura strong-name em propriedades do projeto, ou com uma chave local via MSBuild. Não publique a chave. Compile em Release. As versões NuGet 9.0.* devem ser fixadas após restaurar e validar no ambiente.

## Configuração no Dataverse
Use exclusivamente ambiente de desenvolvimento autorizado. Os nomes lógicos de exemplo devem ser substituídos pelos nomes reais do ambiente: dio_instrutor, dio_email, dio_curso, dio_nome, dio_cargahoraria. Crie essas tabelas/colunas em uma solução de teste caso não existam. O campo carga horária deve ser inteiro.

1. Registre o DLL assinado no Plugin Registration Tool, sandbox e armazenamento Database.
2. Registre step do plugin ValidarInstrutor: Create, tabela instrutor, PreValidation, Synchronous.
3. Crie processo clássico do tipo Action, global, nome exclusivo dio_ProcessarCurso, parâmetro de entrada CursoId (String) e saída Resumo (String); ative. Registre step de ProcessarCurso na mensagem criada, PostOperation, Synchronous. Execute como usuário autorizado.
4. A atividade CalcularCargaHoraria fica disponível no designer de processos após registro do assembly. Não crie step para ela. Adicione-a a um workflow de teste, forneça os argumentos e utilize a saída.

## Plano de testes (pendente de execução)
| Cenário | Resultado esperado |
|---|---|
| Criar instrutor com e-mail vazio | Operação rejeitada |
| Criar instrutor com e-mail valido | Plugin permite continuidade |
| Action com GUID de curso existente e acessível | Resumo com nome e horas |
| Action com GUID inválido | Erro de validação |
| Workflow com 5 aulas de 2 horas | Total 10 |
| Workflow com valor negativo | Erro de validação |

## Status e limitações
Código-fonte de referência criado com base no enunciado. O material do instrutor não estava acessível (HTTP 403). Compilação, assinatura, registro, implantação e testes no Dataverse não foram realizados. Este repositório não contém DLL nem solução exportada; não representa uma implantação concluída.

## Autor
Vinicius Jesus Ferraz
