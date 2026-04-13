using System;

namespace POE_CHATBOT
{
    public class greet_and_name
    {
        //global variable
        private string username = string.Empty;

        //void method to welcome the user

        public void welcome()
        {


            // display the welcome message with text color

            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine("*****************************");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(" [welcome to chat bot]");
            Console.ForegroundColor = ConsoleColor.DarkMagenta ;
            Console.WriteLine("*****************************");
            //reset the color to default
            Console.ResetColor();




        }//end method

        //prompt the user for the username

        public  string ask_name()
        {//start


            //ai chat message and name
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.Write(" CHATBOT: ");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(" hi please enter your name: ");

            //RESET COLOR
            Console.ResetColor();

            //do while to re promt the user
            do
            {//start of do while
                Console.ForegroundColor = ConsoleColor.DarkMagenta;
                Console.Write("USER :");
                //NOW SET COLOR FOR WHEN THEY ENTERING NAME
                Console.ForegroundColor = ConsoleColor.DarkRed;
                username = Console.ReadLine();
                //resert color
                Console.ResetColor();



            } while (!isEmpty());//end of loop
            return username;

        }//end methoaskname

        //THE BOOLEAN METHOD TO CHECK IF THE USER ENTERED NAME
        private Boolean isEmpty()
        {

            //if statement to check if username iS empty or
            if (username != "")
            {
                //return message if not empty
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.Write("CHATBOT :");
                Console.ForegroundColor = ConsoleColor.Yellow;
                 Console.WriteLine(" HEY " + username + " ,how are you doing today??");
                Console.ForegroundColor = ConsoleColor.DarkMagenta;
                Console.Write( username +":");
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.ReadLine();
                Console.ForegroundColor = ConsoleColor.Blue ;
                Console.Write("CHATBOT :");
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Good to know!! \n         i can help  you with passwords, phishing, and safe browsing.  \n           How can i assist you with ?");
                Console.ResetColor();
                //return true as they said
                return true;
                

            }//end if 
            else
            {
                //error message
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.Write("CHATBOT");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("please enter your name to continue");
                return false;


            }//end else

        }//end of the method


    }//end class
}//end namespace