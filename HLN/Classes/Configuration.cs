using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HLN.Classes
{
    public class Configuration
    {
        public double WordPlayingPauseTime = 0;
        public int WordPlayingFontSize = 72;
        public int WordPlayingForeColor = -65281;
        public int WordPlayingBackColor = -16760832;
        public bool WordPlayingEffect = true;
        public int WordPlayingShadowColor = -8323073;
        public int WordPlayingEffectColor = -16744193;
        public int WordPlayingMaxNumberOfWords = 50;
        public int SaveWordDefaultCategory = -1;        
        public int WordMaxLength = 100;
        public int WordPlayingType = 1; // 0: flat, 1: 3D   
        //word wall
        /*public int WallPositionX = -10000;
        public int WallPositionY = -10000;
        public int WallWidth = 500;
        public int WallHeight = 180;
         * */

        public double WallPositionX = -1000;
        public double WallPositionY = -1000;
        public double WallWidth = 0.5;
        public double WallHeight = 0.5;

        public void Save()
        {
            Common.DataConnector.SaveConfiguration(this);
        }
        public Configuration Load()
        {
            return Common.DataConnector.LoadConfiguration();
        }  
    }       
}
