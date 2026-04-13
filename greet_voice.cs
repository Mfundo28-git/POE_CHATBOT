using System;
using System.IO;
using System.Media;

namespace POE_CHATBOT
{
    public  class greet_voice
    {

        //auto path

        string path = AppDomain.CurrentDomain.BaseDirectory;
        public greet_voice()
        {//start method

            //calling the method voice
            voice();

        }//end method

        private void voice()
        {// start method

            //get full path replace of deburg\bin\

            string fullpath = path.Replace(@"bin\Debug\", "");

            //play the sound
            string joined_path = fullpath + "greetings.wav";

            //create an instance of the soundPlayer class
            SoundPlayer voice_play = new SoundPlayer(joined_path);
            //load the audio
            voice_play.Load();
            //play till end
            voice_play.PlaySync();
        }//end method




    }//end class
}//end namespace