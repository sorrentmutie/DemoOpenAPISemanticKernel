using DemoOpenAPI;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
var builder = Kernel.CreateBuilder();

builder.AddAzureOpenAIChatCompletion(
    deploymentName: "gpt-4o",
    endpoint: "https://salvatoreaisport.openai.azure.com/",
    apiKey: "xxxxxxxxxxxxxxxx"
);


var kernel = builder.Build();
kernel.ImportPluginFromType<SugarPlugin>();

// Required — il modello DEVE chiamare almeno una function
var settings = new PromptExecutionSettings
{
    FunctionChoiceBehavior = FunctionChoiceBehavior.Required()
};

var argomenti = new KernelArguments(settings)
{
};


// System message iniziale
var history = new ChatHistory(
    "Sei un assistente per la gestione di richieste di un turista che potrebbe avere il diabete.");

var chat = kernel.GetRequiredService<IChatCompletionService>();

while (true)
{
    Console.Write("\nTu ---> ");
    var input = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(input) || input == "exit")
        break;

    // Aggiungi la domanda dell'utente
    history.AddUserMessage(input);

    var response = await chat.GetChatMessageContentAsync(
      history, settings, kernel);

    // Aggiungi la risposta alla storia
    history.AddAssistantMessage(response.Content!);

    Console.WriteLine($"Agent ---> {response.Content}");
}







