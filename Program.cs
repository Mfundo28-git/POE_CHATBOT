using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace POE_CHATBOT
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // creating an instace for the great_voice class

             new greet_voice() { };

            //an instace for logo class
            new logo();

            //creating an istance for a class greet_and_name
            //with an object name greeting_and_name
            greet_and_name greeting_and_name = new greet_and_name();

            //calling the welcome method
            greeting_and_name.welcome();

            //calling the ask method
            string name =  greeting_and_name.ask_name();

            //an instace for class chats
            
            Chats chat = new Chats();
            chat.ai_chat(name);


        }//end man method
    }//end mainclass
}//end namespace
