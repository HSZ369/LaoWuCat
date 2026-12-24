using System;
using System.Globalization;

namespace LaoWuCat
{
    // The same rules apply at both ends of a message. Display as text only.
    internal static class ChatText
    {
        internal const int Limit=300;
        internal static string FromInput(string input)
        {
            return (input??"").Replace("\r\n","\n").Replace('\r','\n').Replace('\t',' ').Trim();
        }
        internal static bool Valid(string text)
        {
            if(String.IsNullOrWhiteSpace(text)||text.Length>Limit)return false;
            bool visible=false;
            for(int i=0;i<text.Length;i++){
                char c=text[i];
                if(c=='\n')continue;
                if(char.IsSurrogate(c)&&!char.IsSurrogatePair(text,i))return false;
                var category=CharUnicodeInfo.GetUnicodeCategory(text,i);
                if(char.IsHighSurrogate(c)){
                    // Framework 4.8's character table predates recent emoji.
                    // Keep well-formed pictographs such as U+1F923 intact.
                    int scalar=char.ConvertToUtf32(text,i);
                    if(category==UnicodeCategory.OtherNotAssigned&&scalar>=0x1f000&&scalar<=0x1faff)
                        category=UnicodeCategory.OtherSymbol;
                    i++;
                }
                if(category==UnicodeCategory.Control||category==UnicodeCategory.LineSeparator||
                    category==UnicodeCategory.ParagraphSeparator||category==UnicodeCategory.Surrogate||
                    category==UnicodeCategory.OtherNotAssigned)return false;
                if(category==UnicodeCategory.Format){
                    if(c!='\u200c'&&c!='\u200d')return false;
                    continue;
                }
                if(category!=UnicodeCategory.SpaceSeparator&&category!=UnicodeCategory.NonSpacingMark&&
                    category!=UnicodeCategory.EnclosingMark)visible=true;
            }
            return visible;
        }
        internal static string Preview(string text)
        {
            return (text??"").Replace('\r',' ').Replace('\n',' ').Trim();
        }
    }
}
