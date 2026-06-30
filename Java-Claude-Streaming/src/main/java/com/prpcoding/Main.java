package com.prpcoding;

import java.util.Scanner;

//TIP To <b>Run</b> code, press <shortcut actionId="Run"/> or
// click the <icon src="AllIcons.Actions.Execute"/> icon in the gutter.
public class Main{
    public static void main(String[] args) {

        System.out.println("Claude Streamer - Java Edition");
        System.out.println("-".repeat(40));
        System.out.println("Type your question (or 'quit' to exit):\n");
        Scanner scanner = null;
        try {
            ClaudeStreamer streamer = new ClaudeStreamer();
            scanner = new Scanner(System.in);
            while (true) {
                System.out.print("> ");
                String userInput = scanner.nextLine().trim();

                if (userInput.equalsIgnoreCase("quit")) {
                    System.out.println("Goodbye!");
                    break;
                }
                if (userInput.isEmpty()) {
                    System.out.println("Please enter a valid question.\n");
                    continue;
                }
                streamer.streamClaudeResponse(userInput);
            }

        } catch (Exception e) {
            System.err.println("Fatal error: " + e.getMessage());
            e.printStackTrace();
        }
        finally {
            if(scanner!=null)
               scanner.close();
        }




    }
}


