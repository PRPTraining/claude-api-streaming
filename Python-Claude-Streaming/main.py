from claude_streamer import stream_claude_response, anthropic

def main():
    print("Claude Streamer - Python Edition")
    print("-" * 40)
    print("Type your question (or 'quit' to exit):\n")
    
    while True:

        user_input = input("> ").strip()
        
        if user_input.lower() == "quit":
            print("Goodbye!")
            break
        
        if not user_input:
            print("Please enter a valid question.\n")
            continue
        
        print("\nClaude: ", end="", flush=True)
        
        try:

            for chunk in stream_claude_response(user_input):
                print(chunk, end="", flush=True)

            print("\n")

        except anthropic.APIError as e:
            print(f"API Error: {e}")

if __name__ == "__main__":
    main()