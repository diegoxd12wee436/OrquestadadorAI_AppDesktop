using System;
using System.Collections.Generic;
using System.Text;

namespace OrquestadadorAI_AppDesktop.Domain
{
    public record ModelResponse(string? Content, List<ToolCall> ToolCalls, string FinishReason, string Reasoning,string UsageTokens); //estado runnin o queque 
}
