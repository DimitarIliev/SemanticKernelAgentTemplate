// Read YAML resource
using Microsoft.Extensions.DependencyInjection;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Agents;

IKernelBuilder builder = Kernel.CreateBuilder();

#pragma warning disable SKEXP0010
builder.Services.AddAzureOpenAIChatClient(
   deploymentName: "gpt-4o-mini-itt",
   endpoint: Environment.GetEnvironmentVariable("AZURE_OPENAI_ENDPOINT")!,
   apiKey: Environment.GetEnvironmentVariable("OPENAI_API_KEY")!);
#pragma warning restore SKEXP0010


Kernel kernel = builder.Build();

string financeAgent = File.ReadAllText("./Agents/FinanceReporter.yaml");
// Convert to a prompt template config
PromptTemplateConfig templateConfig = KernelFunctionYaml.ToPromptTemplateConfig(financeAgent);

ChatCompletionAgent agent =
    new(templateConfig, new KernelPromptTemplateFactory())
    {
        Kernel = kernel,
        // Provide default values for template parameters
        Arguments = new KernelArguments()
        {
            { "company", "Microsoft" },
            { "quarter", "Q1 2024" },
        }
    };

await foreach (ChatMessageContent response in agent.InvokeAsync([]))
{
    Console.WriteLine(response.Content);
}

KernelArguments overrideArguments =
    new()
    {
           { "company", "Google" },
           { "quarter", "Q1 2023" },
    };

await foreach (ChatMessageContent response in agent.InvokeAsync([], options: new() { KernelArguments = overrideArguments }))
{
    Console.WriteLine(response.Content);
}