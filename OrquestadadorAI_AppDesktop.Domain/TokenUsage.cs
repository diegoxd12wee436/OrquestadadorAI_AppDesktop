using System;
using System.Collections.Generic;
using System.Text;

namespace OrquestadadorAI_AppDesktop.Domain
{
    public record TokenUsage(int CompletionTokens, int PromptTokens, int TotalTokens, double ResponseTime);
}
