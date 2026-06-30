import anthropic
import os
from typing import Generator

client = anthropic.Anthropic(api_key=os.environ.get("ANTHROPIC_API_KEY"))

def stream_claude_response(user_input: str) -> Generator[str, None, None]:
    with client.messages.stream(
        model="claude-sonnet-4-6",
        max_tokens=1024,
        messages=[
            {
                "role": "user",
                "content": user_input
            }
        ]
    ) as stream:
        
        for text in stream.text_stream:
            yield text





