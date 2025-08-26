// Commsole commands game

using System;
using System.IO;
using System.Linq;

class Program
{
		static void Main()
		{
			Console.WriteLine("*** Welcome to the game... test your k-knowledge about Linux Console Commandes ***");
			Console.WriteLine("You will be asked how to give a command line in Linux, respond entring the command\n\n");
			String[] lines = File.ReadAllLines("data.cvs");
			int length = lines.Length;

			Random rnd = new Random();

			int[] questionNumbers = Enumerable.Range(0,length -1)
							  .OrderBy(x => rnd.Next())
							  .ToArray();
				
			
			Console.WriteLine("Ready??");
			Console.ReadLine();

			bool finished = false;
				
				
			while(!finished)
			{
				bool correct = false;
				int n = questionNumbers.Length;
				
				while(n > 0)
				{
					string[] qNa = lines[questionNumbers[n-1]].Split(',');
					correct = false;

					Console.WriteLine(qNa[0]);
					while(!correct)
					{	string answer = Console.ReadLine();
						
						if (answer == qNa[1]) correct = true;
						else Console.WriteLine("Incorrect\n ");
					}
					Console.WriteLine("Correct!!\n Next Question:");
				
					n--;		
				}
				Console.WriteLine("You've passed all the questions :)\nCongratz you are going to be a Linux Profi in no time");
				Console.WriteLine("Again? [y/n]");
				string input = Console.ReadLine().ToLower();
				if (input != "y") finished = true;  	
				}
			
			Console.WriteLine("B-byeee :)");
		}
}			
