// See https://aka.ms/new-console-template for more information
using System;
using System.Threading;

namespace Loading_Program
{
    class Program
    {
	    // 1. Define o total de passos e a localidade atual
	    static int passedTime = 0;
	    static int totalTime = 41250;
	    static int lastPercent = -1;
	    static int lastBlocks = -1;

	    static void Main()
	    {
		    Console.CursorVisible = false;
		    Console.Clear();

		    ColorfulWriting("Soco em árvores é o primeiro passo para conseguir gravetos e tábuas.", ConsoleColor.Yellow);
		    ColorfulWriting("Você pode usar carvão ou carvão vegetal para fazer tochas.", ConsoleColor.Blue);
		    ColorfulWriting("Cuidado com os monstros que aparecem quando a noite cai.", ConsoleColor.Green);
		    ColorfulWriting("Os minérios mais valiosos, como o diamante, são encontrados nas camadas mais profundas do mundo.", ConsoleColor.Cyan);
		    ColorfulWriting("Explore as vilas para trocar itens com os aldeões.", ConsoleColor.Red);
		    ColorfulWriting("Construa uma cama para definir seu ponto de renascimento e pular a noite.", ConsoleColor.Magenta);
		    ColorfulWriting("Leve um balde com água com você; ele pode salvar sua vida em quedas ou para apagar fogo.", ConsoleColor.DarkYellow);
		    ColorfulWriting("Porcos atingidos por raios se transformam em piglins zumbificados.", ConsoleColor.DarkBlue);
		    ColorfulWriting("O Nether é extremamente quente e perigoso; tome cuidado com penhascos de lava e Ghasts.", ConsoleColor.DarkRed);

		    FinalWarns("Construindo terreno...");
		    FinalWarns("Finalizando mundo...");
		    FinalWarns("Sobreviver");
		    
		    finishBar();

		    Console.CursorVisible = true;
	    }

	    static void ColorfulWriting(string message, ConsoleColor color, int WaitTime = 3750)
	    {
		    writeHeader(message, color);
		    animateBar(WaitTime);
	    }

	    static void FinalWarns(string warn, int TimeWait = 2500)
	    {
		    writeHeader(warn, ConsoleColor.White);
		    animateBar(TimeWait);
	    }

	    static void writeHeader(string text, ConsoleColor color)
	    {
		    Console.SetCursorPosition(0, 0);
		    int weight = Console.WindowWidth > 0 ? Console.WindowWidth: 80;
		    Console.Write(new string(' ', weight * 4));

		    Console.SetCursorPosition(0, 1);
		    Console.ForegroundColor = color;
		    Console.WriteLine(text);
		    Console.ResetColor();
	    }

        static void animateBar(int duringStep)
	    {
	        int lineBar = 4;
	        int Pause = 25;
	        int timeAtThisStep = 0;
	        
	        while (timeAtThisStep < duringStep)
	        {
	            int totalBlocks = totalTime / 1875;
	            int actualBlocks = passedTime / 1875;
	            int percent = (int)((double)passedTime / totalTime * 100);
	            
	            if (percent > 100) percent = 100;
	            
	            // Desenha na tela APENAS se o número ou bloco realmente mudou
	            if (percent != lastPercent || actualBlocks != lastBlocks)
	            {
	                lastPercent = percent;
	                lastBlocks = actualBlocks;
	                drawBar(lineBar, actualBlocks, totalBlocks, percent);
	            }
	            
	            Thread.Sleep(Pause);
	            timeAtThisStep += Pause;
	            passedTime += Pause;
	        }
	    }
	    
	    static void drawBar(int lineBar, int actualBlocks, int totalBlocks, int percent)
	    {
	        if (actualBlocks > totalBlocks) actualBlocks = totalBlocks;
	        int restSpaces = Math.Max(0, totalBlocks - actualBlocks);
	        
	        Console.SetCursorPosition(0, 3);
	        Console.Write("[");
	        
	        Console.ForegroundColor = ConsoleColor.Green;
	        Console.Write(new string('\u2588', actualBlocks));
	        Console.ResetColor();
	        
	        Console.Write(new string('-', totalBlocks - actualBlocks));
	        Console.Write($"] {percent}%   ");
	    }
	    
	    static void finishBar()
	    {
	        int totalBlocks = totalTime / 1875;
	        drawBar(4, totalBlocks, totalBlocks, 100);
	    }
    }
}
