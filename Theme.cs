using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

static class Theme {
    public static Color Bg=Color.FromArgb(25,25,25), Card=Color.FromArgb(36,36,36),
        Ink=Color.FromArgb(242,242,240), Sub=Color.FromArgb(183,183,179),
        Mint=Color.FromArgb(228,227,222), Line=Color.FromArgb(57,57,56);
    public static Label Label(Control parent,string text,int x,int y,int w,int h,float size,bool bold=false){
        var l=new Label{Text=text,Font=new Font("Segoe UI",size,bold?FontStyle.Bold:FontStyle.Regular),
            AutoEllipsis=true,UseMnemonic=false,ForeColor=bold?Ink:Sub,TextAlign=ContentAlignment.MiddleLeft};
        l.SetBounds(x,y,w,h);parent.Controls.Add(l);return l;
    }
    public static Tile Button(Control parent,string text,int x,int y,int w,int h,EventHandler action){
        var b=new Tile{Text=text};b.SetBounds(x,y,w,h);b.Click+=action;parent.Controls.Add(b);return b;
    }
    public static void Init(Form f,string title,int w,int h){
        f.Text=title; f.BackColor=Bg;f.ForeColor=Ink;f.Font=new Font("Segoe UI",10);
        f.StartPosition=FormStartPosition.CenterScreen;f.FormBorderStyle=FormBorderStyle.FixedSingle;
        f.MaximizeBox=false; f.ClientSize=new Size(w,h);
        f.Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
    }
}
class Tile:Button {
    public string Digit=null;
    Icon appIcon;
    string iconPath;
    public void SetApp(string path){
        if(iconPath==path)return;
        if(appIcon!=null)appIcon.Dispose();
        appIcon=null;iconPath=path;
        if(!String.IsNullOrEmpty(path)){
            try{appIcon=Icon.ExtractAssociatedIcon(path);}catch(Exception){}
        }
        Invalidate();
    }
    protected override void Dispose(bool disposing){
        if(disposing && appIcon!=null){appIcon.Dispose();appIcon=null;}
        base.Dispose(disposing);
    }
    public bool Active;
    bool hover;
    public Tile(){FlatStyle=FlatStyle.Flat;Cursor=Cursors.Hand;DoubleBuffered=true;UseMnemonic=false;}
    protected override void OnMouseEnter(EventArgs e){base.OnMouseEnter(e);hover=true;Invalidate();}
    protected override void OnMouseLeave(EventArgs e){base.OnMouseLeave(e);hover=false;Invalidate();}
    protected override void OnPaint(PaintEventArgs e){
        var g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;g.Clear(Parent.BackColor);
        int w=Width-3,h=Height-3,r=16;
        using(var shape=new GraphicsPath()){
            shape.AddArc(1,1,r,r,180,90);shape.AddArc(w-r,1,r,r,270,90);
            shape.AddArc(w-r,h-r,r,r,0,90);shape.AddArc(1,h-r,r,r,90,90);shape.CloseFigure();
            using(var b=new SolidBrush(Active?Theme.Mint:hover?Color.FromArgb(67,67,65):Parent is Form?Theme.Card:Theme.Line))g.FillPath(b,shape);
            using(var p=new Pen(Focused && ShowFocusCues?Color.White:hover?Theme.Mint:Active?Theme.Mint:Theme.Line,Focused && ShowFocusCues?2:1))g.DrawPath(p,shape);
        }
        var flags=TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.SingleLine|TextFormatFlags.EndEllipsis|TextFormatFlags.NoPrefix;
        if(Digit!=null)using(var f=new Font("Segoe UI",18,FontStyle.Bold))
            TextRenderer.DrawText(g,Digit,f,new Rectangle(0,4,Width,Height*55/100),Active?Theme.Bg:Theme.Ink,flags);
        int y=Digit==null?0:Height/2-2;
        if(appIcon!=null && Digit!=null){
            using(var font=new Font("Segoe UI",9)){
                int width=Math.Min(Width-38,TextRenderer.MeasureText(g,Text,font).Width);
                int left=(Width-width-24)/2;
                g.DrawIcon(appIcon,new Rectangle(left,y+(Height-y-19)/2,19,19));
                TextRenderer.DrawText(g,Text,font,new Rectangle(left+24,y,width,Height-y),Active?Theme.Bg:Theme.Ink,flags);
            }
            return;
        }
        using(var f=new Font("Segoe UI",Digit==null?10:9,Digit==null?FontStyle.Bold:FontStyle.Regular))
            TextRenderer.DrawText(g,Text,f,new Rectangle(5,y,Width-10,Height-y),Active?Theme.Bg:Digit==null?Theme.Ink:Theme.Sub,flags);
    }
}




