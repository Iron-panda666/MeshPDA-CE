using System;
using System.Text;
using MeshPDACE.Core;
class CheckChatComposer
{
    static int count;
    static void Check(bool ok,string description){count++;if(!ok)throw new Exception(description);}
    static int Measure(string token){string key;int length;return EmojiCatalog.Match(token,0,out key,out length)?16:token=="W"?10:5;}
    static void Main()
    {
        string smile="\uD83D\uDE42",skin="\uD83D\uDC4D\uD83C\uDFFD",heart="\u2764\uFE0F";int caret;
        foreach(int baseline in new int[]{10,14,18,26}){ComposerMetrics metrics=new ComposerMetrics(baseline+3,baseline,16);Check(metrics.IconTop+16==metrics.TextLeading+baseline,"Emoji bottom shares the font ink baseline");Check(metrics.IconTop>=0 && metrics.LineHeight>=metrics.TextLeading+baseline+3,"Small and large fonts retain unclipped icon/text space");}
        Check(ChatComposer.Delete("A"+smile+"B",3,0,true,out caret)=="AB" && caret==1,"Backspace removes one whole supplementary emoji");
        Check(ChatComposer.Delete("A"+skin+"B",1,0,false,out caret)=="AB" && caret==1,"Delete removes emoji and its skin modifier");
        Check(ChatComposer.Delete("A"+heart,3,0,true,out caret)=="A","Backspace removes the emoji variation selector");
        Check(ChatComposer.Delete("A"+smile+"B",2,0,true,out caret)=="AB","A native caret inside a surrogate pair cannot leave an orphan");
        Check(ChatComposer.Replace("A"+skin+"B",2,1,"X",out caret)=="AXB" && caret==2,"Partial native selection replaces the complete emoji cluster");
        Check(ChatComposer.Replace("ABC",1,1,smile,out caret)=="A"+smile+"C" && caret==3,"Picker inserts into a selected middle range");
        Check(ChatComposer.Replace("A"+smile,2,0,"X",out caret)=="AX"+smile,"Insertion at an invalid native boundary snaps safely");
        Check(ChatComposer.Delete("",0,0,true,out caret)=="" && caret==0,"Empty backspace is safe");
        Check(ChatComposer.Delete("A",0,0,true,out caret)=="A","Backspace at the start retains the draft");
        Check(ChatComposer.Delete("A",1,0,false,out caret)=="A","Delete at the end retains the draft");
        Check(ChatComposer.Delete("A\r\nB",3,0,true,out caret)=="AB","CRLF is one editing boundary");
        Check(ChatComposer.Replace("abc",1,int.MaxValue,smile,out caret)=="a"+smile,"Oversized native selection is bounded");
        Check(ChatComposer.Move("A"+smile+"B",1,1)==3 && ChatComposer.Move("A"+smile+"B",3,-1)==1,"HW arrows cross a whole emoji");
        Check(ChatComposer.Move(skin,0,1)==4 && ChatComposer.Move(heart,2,-1)==0,"Arrows retain modifiers and variation selectors");
        ComposerLayout layout=new ComposerLayout("A"+smile+"B",40,20,Measure);
        int x,y;layout.Caret(1,out x,out y);Check(x==5 && y==0,"Caret before pictogram follows measured text");
        layout.Caret(3,out x,out y);Check(x==21 && y==0,"Caret after pictogram uses its drawn width");
        Check(layout.Hit(8,1)==1 && layout.Hit(18,1)==3,"Stylus hit chooses before/after emoji without splitting it");
        Check(layout.Hit(999,1)==4,"Tap after text reaches the end");
        layout=new ComposerLayout("W"+smile+"Z",20,20,Measure);
        layout.Caret(1,out x,out y);Check(x==0 && y==20,"Wrapped caret and emoji share the same row");
        layout.Caret(3,out x,out y);Check(x==0 && y==40,"Following text wraps after a wide emoji");
        Check(layout.Hit(15,21)==3,"Hit on a wrapped emoji uses the same UTF-16 boundary");
        layout=new ComposerLayout("a\r\n"+smile+"\n",30,20,Measure);
        layout.Caret(3,out x,out y);Check(x==0 && y==20,"Explicit newline retains original CRLF offsets");
        layout.Caret(6,out x,out y);Check(x==0 && y==40 && layout.Height==60,"Trailing newline retains a reachable empty line");
        Check(layout.Hit(999,1)==1 && layout.Hit(0,99)==6,"Line-end and below-text taps map correctly");
        foreach(EmojiChoice choice in EmojiCatalog.Items){
            string draft=ChatComposer.Replace("before after",7,0,choice.Unicode,out caret);
            Check(Encoding.UTF8.GetString(Encoding.UTF8.GetBytes(draft))=="before "+choice.Unicode+"after","Rendered editor keeps exact wire Unicode");
            Check(ChatComposer.Delete(draft,caret,0,true,out caret)=="before after","Every picker emoji deletes atomically");
        }
        Console.WriteLine("Production inline composer edit/layout/wire checks passed: "+count);
    }
}
