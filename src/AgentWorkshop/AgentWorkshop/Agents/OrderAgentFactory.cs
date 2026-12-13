


namespace AgentDemo.Agents;

public static class OrderAgentFactory
{
    public static AIAgent Create(
        AISettings settings,
        OrderTools orderTools,
        DocumentTools documentTools)
    {
        var clientOptions = new OpenAIClientOptions
        {
            Endpoint = new Uri(settings.Endpoint)
        };

        var client = new OpenAIClient(
           new System.ClientModel.ApiKeyCredential(settings.ApiKey),
            clientOptions
        );

        var chatClient = client.GetChatClient(
            settings.ChatModel
        );

        return chatClient.AsAIAgent(
            instructions: settings.Instructions,
            name: "CustomerOrderAgent",
            tools:
            [

                AIFunctionFactory.Create(
                    orderTools.SearchProducts
                ),

                AIFunctionFactory.Create(
                    orderTools.GetOrderStatus
                ),

                AIFunctionFactory.Create(
                    orderTools.CreateDemoOrder
                ),
                 AIFunctionFactory.Create(
                     orderTools.GetAllProducts
                 ),
                  AIFunctionFactory.Create(
                     orderTools.GetAllOrders
                 ),

                 AIFunctionFactory.Create(
                     documentTools.SearchKnowledgeBase
                 )
                 
            ]
        );
    }
}