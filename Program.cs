using System;
using System.Collections.Generic;

namespace CET2007_Week8_Workshop
{
	/// <summary>
	/// Patient Triage System - Exercise 1: a Patient class and a list of patients.
	/// </summary>
	public class Program
	{
		/// <summary>
		/// Entry point. Creates a list of patients and prints them.
		/// </summary>
		/// <param name="args">Command-line arguments (not used).</param>
		public static void Main(string[] args)
		{
			Console.WriteLine("=== Patient Triage System - Exercise 1 ===");

			List<Patient> patients = new List<Patient>();
			patients.Add(new Patient(101, "Alice", 4));
			patients.Add(new Patient(205, "Lona", 2));
			patients.Add(new Patient(302, "Sara", 5));

			Console.WriteLine("Initial Patient List:");
			Console.WriteLine();
			foreach (Patient p in patients)
			{
				Console.WriteLine(p );
			}

			Console.ReadKey();
		}
	}
}
