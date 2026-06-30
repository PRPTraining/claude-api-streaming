package com.prpcoding;

import com.anthropic.client.AnthropicClient;
import com.anthropic.client.okhttp.AnthropicOkHttpClient;
import com.anthropic.core.http.StreamResponse;
import com.anthropic.models.messages.MessageCreateParams;
import com.anthropic.models.messages.RawMessageStreamEvent;

public class ClaudeStreamer {

    private static final String MODEL = "claude-sonnet-4-6";
    private static final int MAX_TOKENS = 1024;

    private final AnthropicClient client;
    public ClaudeStreamer() {
        String apiKey = System.getenv("ANTHROPIC_API_KEY");
        if (apiKey == null) {
            throw new IllegalArgumentException(
                    "ANTHROPIC_API_KEY environment variable not set");
        }
        this.client = AnthropicOkHttpClient.fromEnv();
    }

    public void streamClaudeResponse(String userInput) {

        MessageCreateParams params = MessageCreateParams.builder()
                .model(MODEL)
                .maxTokens(MAX_TOKENS)
                .addUserMessage(userInput)
                .build();

        try (StreamResponse<RawMessageStreamEvent> streamResponse =
                     client.messages().createStreaming(params)) {

            streamResponse.stream()
                    .filter(RawMessageStreamEvent::isContentBlockDelta)
                    .map(RawMessageStreamEvent::asContentBlockDelta)
                    .flatMap(deltaEvent -> deltaEvent.delta().text().stream())
                    .forEach(textDelta -> System.out.print(textDelta.text()));

            System.out.println();
        }
    }

}

