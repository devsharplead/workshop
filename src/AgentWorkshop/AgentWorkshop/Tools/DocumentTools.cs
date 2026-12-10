using AgentWorkshop.Services;

namespace OrderAgent.Api.Tools;

public sealed class DocumentTools
{
    private const int TopK = 5;

    private readonly IKnowledgeBaseRetriever _retriever;

    public DocumentTools(IKnowledgeBaseRetriever retriever)
    {
        _retriever = retriever;
    }

    [Description(
        "Search the uploaded customer-support knowledge base (Persian PDF documents). " +
        "Use this tool FIRST whenever the customer asks a question that could be " +
        "answered by support documents, policies, product guides, or FAQs. " +
        "Returns the most relevant document excerpts with their source file names.")]
    public async Task<string> SearchKnowledgeBase(
        [Description("The customer's question or search terms, preferably in Persian.")]
        string query)
    {
        var matches = await _retriever.RetrieveAsync(query, TopK);

        if (matches.Count == 0)
        {
            return "NO_RESULTS: The knowledge base does not contain enough " +
                   "information to answer this question.";
        }

        return string.Join(
            "\n\n---\n\n",
            matches.Select(m =>
                $"[Source: {m.FileName} | similarity: {m.Score:F3}]\n{m.Text}"
            )
        );
    }
}
