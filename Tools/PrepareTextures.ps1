param([string]$ProjectRoot = (Split-Path -Parent $PSScriptRoot))
$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.Drawing
Add-Type -ReferencedAssemblies System.Drawing.Common,System.Drawing.Primitives,System.Collections,System.Runtime,System.Private.Windows.GdiPlus,System.Private.Windows.Core -TypeDefinition @'
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
public static class CrynxsoftArtPreparation
{
    public static Rectangle Bounds(Bitmap bitmap, Rectangle area)
    {
        int left=area.Right, top=area.Bottom, right=area.Left-1, bottom=area.Top-1;
        for(int y=area.Top;y<area.Bottom;y++)
            for(int x=area.Left;x<area.Right;x++)
                if(bitmap.GetPixel(x,y).A>48)
                {left=Math.Min(left,x);top=Math.Min(top,y);right=Math.Max(right,x);bottom=Math.Max(bottom,y);}
        if(right<left) throw new InvalidOperationException("Empty texture region");
        return Rectangle.FromLTRB(left,top,right+1,bottom+1);
    }
    public static Rectangle[] Figures(Bitmap bitmap, int row)
    {
        int top=row*bitmap.Height/2, bottom=(row+1)*bitmap.Height/2;
        var groups=new List<Rectangle>();
        int start=-1, last=-1;
        for(int x=0;x<bitmap.Width;x++)
        {
            int count=0;
            for(int y=top;y<bottom;y++)if(bitmap.GetPixel(x,y).A>48)count++;
            if(count>4)
            {
                if(start<0) start=x;
                last=x;
            }
            else if(start>=0 && x-last>4)
            {
                if(last-start>20)groups.Add(Bounds(bitmap,new Rectangle(start,top,last-start+1,bottom-top)));
                start=-1;
            }
        }
        if(start>=0)groups.Add(Bounds(bitmap,new Rectangle(start,top,last-start+1,bottom-top)));
        if(groups.Count!=8)throw new InvalidOperationException("Expected8 figures in row"+row+", observed"+groups.Count);
        return groups.ToArray();
    }
    public static Bitmap Canvas(int width,int height) => new Bitmap(width,height,PixelFormat.Format32bppArgb);
    public static void Modules(string input,string output)
    {
        using(var image=new Bitmap(input))
        using(var prepared=Canvas(1024,512))
        {
            var groups=new List<Rectangle>();
            int start=-1,last=-1;
            for(int y=0;y<image.Height;y++)
            {
                int count=0;
                for(int x=0;x<image.Width;x++)if(image.GetPixel(x,y).A>48)count++;
                if(count>4){if(start<0)start=y;last=y;}
                else if(start>=0 && y-last>4)
                {
                    if(last-start>20)groups.Add(Bounds(image,new Rectangle(0,start,image.Width,last-start+1)));
                    start=-1;
                }
            }
            if(start>=0)groups.Add(Bounds(image,new Rectangle(0,start,image.Width,last-start+1)));
            if(groups.Count!=4)throw new InvalidOperationException("Expected4 separated platform modules, observed"+groups.Count);
            for(int i=0;i<4;i++)Draw(prepared,image,groups[i],new Rectangle(0,i*128,1024,128));
            prepared.Save(output,ImageFormat.Png);
        }
    }
    public static void Draw(Bitmap destination, Bitmap source, Rectangle from, Rectangle to)
    {
        using(var graphics=Graphics.FromImage(destination))
        {
            graphics.CompositingMode=CompositingMode.SourceCopy;
            graphics.InterpolationMode=InterpolationMode.HighQualityBicubic;
            graphics.PixelOffsetMode=PixelOffsetMode.HighQuality;
            graphics.DrawImage(source,to,from,GraphicsUnit.Pixel);
        }
    }
    public static void Player(string input,string output,string metadata)
    {
        using(var image=new Bitmap(input))
        using(var prepared=Canvas(2048,512))
        {
            Rectangle[] running=Figures(image,0), poses=Figures(image,1);
            float scale=192f/poses[0].Height;
            var lines=new List<string>{"Frame,SourceX,SourceY,SourceWidth,SourceHeight,AnchorX,AnchorY,Scale"};
            for(int frame=0;frame<16;frame++)
            {
                Rectangle source=frame<8?running[frame]:poses[frame-8];
                int width=(int)Math.Round(source.Width*scale),height=(int)Math.Round(source.Height*scale);
                if(width>248 || height>238)throw new InvalidOperationException("Figure does not fit standard frame"+frame);
                Rectangle target=new Rectangle(frame%8*256+128-width/2,frame/8*256+244-height,width,height);
                Draw(prepared,image,source,target);
                lines.Add($"{frame},{source.X},{source.Y},{source.Width},{source.Height},128,244,{scale}");
            }
            prepared.Save(output,ImageFormat.Png);
            System.IO.File.WriteAllLines(metadata,lines);
        }
    }
    public static void Sheet(string input,string output,int columns,int rows,int cellWidth,int cellHeight)
    {
        using(var image=new Bitmap(input))
        using(var prepared=Canvas(columns*cellWidth,rows*cellHeight))
        {
            for(int row=0;row<rows;row++)for(int col=0;col<columns;col++)
            {
                Rectangle area=Rectangle.FromLTRB(col*image.Width/columns,row*image.Height/rows,
                    (col+1)*image.Width/columns,(row+1)*image.Height/rows);
                Rectangle source=Bounds(image,area);
                Draw(prepared,image,source,new Rectangle(col*cellWidth,row*cellHeight,cellWidth,cellHeight));
            }
            prepared.Save(output,ImageFormat.Png);
        }
    }
}
'@
$phaseProduction="$ProjectRoot\Assets_generated\Production"
$phaseTextures="$ProjectRoot\Content\Textures"
New-Item -ItemType Directory -Force -Path $phaseTextures | Out-Null
[CrynxsoftArtPreparation]::Player("$phaseProduction\speedster\v03\original.png","$phaseTextures\player.png","$ProjectRoot\docs\phase-09\verification\player-frame-preparation.csv")
[CrynxsoftArtPreparation]::Modules("$phaseProduction\platforms\v03\original.png","$phaseTextures\platforms.png")
[CrynxsoftArtPreparation]::Sheet("$phaseProduction\drone\v01\original.png","$phaseTextures\drone.png",1,1,384,320)
[CrynxsoftArtPreparation]::Sheet("$phaseProduction\relay\v01\original.png","$phaseTextures\relay.png",2,1,192,320)
$phaseNames=@('departure','rooftops','collapsed','security','approach','station')
for($phaseIndex=0;$phaseIndex -lt $phaseNames.Count;$phaseIndex++){
    $phaseVersion=if($phaseNames[$phaseIndex] -eq 'rooftops'){'v03'}else{'v01'}
    Copy-Item -LiteralPath "$phaseProduction\$($phaseNames[$phaseIndex])\$phaseVersion\original.png" -Destination "$phaseTextures\section$($phaseIndex+1).png"
}
[CrynxsoftArtPreparation]::Sheet("$phaseProduction\layers\v01\original.png","$phaseTextures\layers.png",3,2,512,512)
[CrynxsoftArtPreparation]::Sheet("$phaseProduction\effects\v01\original.png","$phaseTextures\effects.png",4,1,256,256)
Write-Output 'Prepared texture derivatives. Original generated files retained unchanged.'

