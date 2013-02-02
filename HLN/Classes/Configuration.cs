using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HLN.Classes
{
    public class Configuration
    {
        // review configuration
        public double ReviewPauseTime = 0;
        public int ReviewFontSize = 72;
        public int ReviewForeColor = -65281;
        public int ReviewBackColor = -16760832;
        public bool ReviewBackgroundEffect = true;
        public int ReviewDisplayType = 1; // 0: flat, 1: 3D
        public int ReviewShadowColor = -8323073;
        public int ReviewBackgroundEffectColor = -16744193;
        public int ReviewMaxNumberOfWords = 50;        
        //word wall configuration
        public double WallPositionX = 0.5;
        public double WallPositionY = 0;
        public double WallWidth = 0.5;
        public double WallHeight = 0.5;
        //
        public double WallPauseTime = 0;
        public int WallFontSize = 72;
        public int WallForeColor = -65281;
        public int WallDisplayType = 1; // 0: flat, 1: 3D
        public int WallShadowColor = -8323073;        
        public int WallMaxNumberOfWords = 10;
        public bool WallAutoRead = true;
        // other configuration
        public int SaveWordDefaultCategory = -1;
        public int WordMaxLength = 100;

        public void Save()
        {
            Common.DataConnector.SaveConfiguration(this);
        }
        public Configuration Load()
        {
            return Common.DataConnector.LoadConfiguration();
        }
        
        public void RestoreWallDefaults()
        {
            Configuration defaultConfig = new Configuration();
            this.WallPauseTime = defaultConfig.WallPauseTime;
            this.WallFontSize = defaultConfig.WallFontSize;
            this.WallForeColor = defaultConfig.WallForeColor;
            this.WallDisplayType = defaultConfig.WallDisplayType;
            this.WallShadowColor = defaultConfig.WallShadowColor;
            this.WallMaxNumberOfWords = defaultConfig.WallMaxNumberOfWords;
            this.WallAutoRead = defaultConfig.WallAutoRead;
        }

        public void RestoreReviewDefaults()
        {
            Configuration defaultConfig = new Configuration();
            this.ReviewPauseTime = defaultConfig.ReviewPauseTime;
            this.ReviewFontSize = defaultConfig.ReviewFontSize;
            this.ReviewForeColor = defaultConfig.ReviewForeColor;
            this.ReviewBackColor = defaultConfig.ReviewBackColor;
            this.ReviewBackgroundEffect = defaultConfig.ReviewBackgroundEffect;
            this.ReviewDisplayType = defaultConfig.ReviewDisplayType; // 0: flat, 1: 3D
            this.ReviewShadowColor = defaultConfig.ReviewShadowColor;
            this.ReviewBackgroundEffectColor = defaultConfig.ReviewBackgroundEffectColor;
            this.ReviewMaxNumberOfWords = defaultConfig.ReviewMaxNumberOfWords;     
        }
    }
}
