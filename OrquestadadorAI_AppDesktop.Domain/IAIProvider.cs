namespace OrquestadadorAI_AppDesktop.Domain
{
    public interface IAIProvider
    {
        Task<string> sessionMessagesAssync(List<ChatMessage> messages);

    }
}
