using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HLN.Classes
{
    class SoundSource
    {
        public static byte[][] GetExpression(string expression)
        {            
            string url = Common.SystemConfiguration.ExpressionSoundUrl.Replace("{{{word}}}", expression);            
            List<byte> content = Utils.GetUrlContent(url, Encoding.ASCII, Common.GetSoundTimeout);
            if (content.Count > 0)
            {
                byte[][] bytes = new byte[1][];
                bytes[0] = content.ToArray();
                return bytes;
            }
            else
            {
                return new byte[0][];
            }
        }

        public static byte[][] GetWord(string word)
        {
            if (Common.SystemConfiguration.WordSoundUrl != "")
            {
                string url = Common.SystemConfiguration.WordSoundUrl.Replace("{{{word}}}", word);
                List<byte> content = Utils.GetUrlContent(Common.SystemConfiguration.WordSoundUrl.Replace("{{{word}}}", word), Encoding.ASCII, Common.GetSoundTimeout);
                if (content.Count > 0)
                {
                    byte[][] bytes = new byte[1][];
                    bytes[0] = content.ToArray();
                    return bytes;
                }
                else
                {
                    if (Common.SystemConfiguration.WordSoundUrl1 != "" && Common.SystemConfiguration.WordSoundUrl2 != "")
                    {
                        List<byte> content1 = Utils.GetUrlContent(Common.SystemConfiguration.WordSoundUrl1.Replace("{{{word}}}", word), Encoding.ASCII, Common.GetSoundTimeout);
                        List<byte> content2 = Utils.GetUrlContent(Common.SystemConfiguration.WordSoundUrl2.Replace("{{{word}}}", word), Encoding.ASCII, Common.GetSoundTimeout);
                        if (content1.Count > 0 && content2.Count > 0)
                        {
                            byte[][] bytes = new byte[2][];
                            bytes[0] = content1.ToArray();
                            bytes[1] = content2.ToArray();
                            return bytes;
                        }
                    }
                }
            }
            return new byte[0][];
        }
    }
}
