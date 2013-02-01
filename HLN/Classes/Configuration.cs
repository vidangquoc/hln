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
        public int WordPlayingType = 1; // 0: flat, 1: 3D
        public int WordPlayingShadowColor = -8323073;
        public int WordPlayingEffectColor = -16744193;
        public int WordPlayingMaxNumberOfWords = 50;        
        public int SaveWordDefaultCategory = -1;        
        public int WordMaxLength = 100;        
        //word wall        
        public double WallPositionX = -1000;
        public double WallPositionY = -1000;
        public double WallWidth = 0.5;
        public double WallHeight = 0.5;
        public double WallPauseTime = 0;
        public int WallFontSize = 72;
        public int WallForeColor = -65281;        
        public int WallDisplayType = 1; // 0: flat, 1: 3D   
        public int WallShadowColor = -8323073;        
        public int WallMaxNumberOfWords = 10;                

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
