

using Microsoft.Extensions.AI;
using OllamaSharp;
Console.OutputEncoding = System.Text.Encoding.UTF8;

// cria um cliente de chat que se conecta a um servidor ollama rodando o modelo qwen2.5:1.5b
IChatClient chatClient = new OllamaApiClient(new Uri("http://localhost:11434"), "qwen2.5:1.5b");


// a lista de mensagens possibilita a LLM lembrar do contexto 
List<ChatMessage> chatMessages = new();

Console.WriteLine("Chat Qwen 2.5 - Digite 'sair' para encerar");
Console.WriteLine();

var options = new ChatOptions
{
    MaxOutputTokens = 150 // limite de tokens na resposta
};

while (true)
{
    Console.Write("Voce: ");

    var userInput = Console.ReadLine();

    if (userInput?.ToLower() == "sair")
        break;

    if (string.IsNullOrWhiteSpace(userInput))
        continue;

    chatMessages.Add(new ChatMessage(ChatRole.User, userInput));

    Console.Write("Assistente: ");

    var botMessage = "";

    // recebe a mensagem em chuncks
    await foreach(var update in chatClient.GetStreamingResponseAsync(chatMessages, options))
    {
        Console.Write(update.Text);

        botMessage += update.Text;

    }

    chatMessages.Add(new ChatMessage(ChatRole.Assistant, botMessage)); // salva a mensagem do bot 

    Console.WriteLine();
    Console.WriteLine();

}