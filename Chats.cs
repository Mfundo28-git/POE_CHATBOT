using System;
using System.Collections;

namespace POE_CHATBOT
{
    public class Chats
    {

 
            // global arraylists
            ArrayList answer = new ArrayList();
            ArrayList ignoring = new ArrayList();

            public void ai_chat(string name)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("=================================================");
                Console.ResetColor();

                // responses
               ;
                answer.Add("purpose: My purpose is to help you with cybersecurity questions.");
                answer.Add("ask: You can ask me about passwords, phishing, and safe browsing .");

                // Cybersecurity responses
                answer.Add("password: Use at least 8 characters, mix letters, numbers, and symbols.");
                answer.Add("phishing: Phishing is a scam where attackers trick you into giving personal info.");
                answer.Add("safe: Avoid suspicious links and always check website security (HTTPS).");

                // default fallback
                answer.Add("default: I didn't quite understand that. Could you rephrase?");

                // words to ignore
                ignoring.Add("what");
                ignoring.Add("is");
                ignoring.Add("about");
                ignoring.Add("the");

                string asking = string.Empty;

                do
                {
                    Console.ForegroundColor = ConsoleColor.DarkMagenta;
                    Console.Write(name + " : ");
                    
                Console.ForegroundColor = ConsoleColor.Red;
                asking = Console.ReadLine();
                Console.ResetColor();

            } while (end_chat(asking));
            }

            private Boolean end_chat(string question)
            {
             
                if (string.IsNullOrWhiteSpace(question))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("CHATBOT: Please type something.");
                    Console.ResetColor();
                    return true;
                }

                if (question.ToLower() == "exit")
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("AIBOT: Bye... ");
                    Console.ResetColor();
                    return false;
                }

                string[] find_words = question.ToLower().Split(' ');

                bool found = false;

                foreach (string word in find_words)
                {
                    if (ignoring.Contains(word)) continue;

                    foreach (string entry in answer)
                    {
                        string[] parts = entry.Split(':');
                        string keyword = parts[0];
                        string response = parts[1];

                        if (word.Contains(keyword))
                        {
                            Console.ForegroundColor = ConsoleColor.Blue;
                            Console.Write("CHATBOT: " );
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine(response);
                            Console.ResetColor();

                            found = true;
                            break;
                        }//end if
                    }//end foreeach

                    if (found) break;
                }//end foreach

                //Response
                if (!found)
                {
                    foreach (string entry in answer)
                    {
                        if (entry.ToString().StartsWith("default"))
                        {
                            Console.ForegroundColor = ConsoleColor.Blue;
                            Console.Write("CHATBOT: " );
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine(entry.ToString().Split(':')[1]);
                            Console.ResetColor();
                            break;
                        }
                    }
                }

                return true;
            }//end
        }//end classchart
    }//end namespace

