using System;
using System.Collections.Generic;

namespace CET2007_Week8_Workshop
{
	/// <summary>
	/// Patient Triage System - Exercise 2: linear search, bubble sort and adding a patient.
	/// </summary>
	public class Program
	{
		/// <summary>
		/// Entry point. Searches by name, sorts by Id, then adds a new patient.
		/// </summary>
		/// <param name="args">Command-line arguments (not used).</param>
		public static void Main(string[] args)
		{
			Console.WriteLine("=== Patient Triage System - Exercise 2 ===");

			List<Patient> patients = new List<Patient>();
			patients.Add(new Patient(101, "Alice", 4));
			patients.Add(new Patient(205, "Lona", 2));
			patients.Add(new Patient(302, "Sara", 5));

			Console.WriteLine("Initial Patient List:");
			Console.WriteLine();
			PrintPatients(patients);

			// 1. Linear search by Name
			Console.WriteLine();
			Console.Write("Enter a patient name to search: ");
			string name = Console.ReadLine()?.Trim();
			Patient found = LinearSearchByName(patients, name);
			Console.WriteLine(found != null ? "Patient found: " + found : "Patient not found.");

			// 2. Bubble sort by Id
			Console.WriteLine();
			Console.WriteLine("Sorting patients by ID (Bubble Sort)...");
			BubbleSortById(patients);
			PrintPatients(patients);

			// 3. Add a new patient
			Console.WriteLine();
			AddPatient(patients);

			Console.WriteLine();
			Console.WriteLine("Updated patient list:");
			Console.WriteLine();
			PrintPatients(patients);

			Console.ReadKey();
		}

		/// <summary>
		/// Linear search: checks every patient one by one until the name matches.
		/// Time complexity: O(n) - in the worst case every patient is checked.
		/// </summary>
		/// <param name="patients">The list to search.</param>
		/// <param name="name">The name to look for (case-insensitive).</param>
		/// <returns>The matching patient, or null if none is found.</returns>
		public static Patient LinearSearchByName(List<Patient> patients, string name)
		{
			// Linear search is O(n): in the worst case every patient is checked.
			foreach (Patient p in patients)
			{
				if (string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase))
				{
					return p;
				}
			}
			return null;
		}

		/// <summary>
		/// Bubble sort by Id (ascending). Repeatedly swaps neighbouring patients
		/// that are in the wrong order.
		/// Time complexity: O(n²) - nested loops over the list.
		/// </summary>
		/// <param name="patients">The list to sort in place.</param>
		public static void BubbleSortById(List<Patient> patients)
		{
			
			int n = patients.Count;
			for (int i = 0; i < n - 1; i++)
			{
				bool swapped = false;
				for (int j = 0; j < n - i - 1; j++)
				{
					if (patients[j].Id > patients[j + 1].Id)
					{
						Patient temp = patients[j];
						patients[j] = patients[j + 1];
						patients[j + 1] = temp;
						swapped = true;
					}
				}
				if (!swapped) break; // already sorted, stop early
			}
		}

		/// <summary>
		/// Asks the user for a new patient's details and adds the patient to the list.
		/// Rejects duplicate Ids, empty names and severities outside 1-5.
		/// </summary>
		/// <param name="patients">The list to add the patient to.</param>
		public static void AddPatient(List<Patient> patients)
		{
			Console.WriteLine("Add a new patient");

			int id;
			while (true)
			{
				id = ReadInt("Enter Id: ", 1, int.MaxValue);
				bool exists = false;
				foreach (Patient p in patients)
				{
					if (p.Id == id) { exists = true; break; }
				}
				if (!exists) break;
				Console.WriteLine("That Id is already used. Try another.");
			}

			string name;
			do
			{
				Console.Write("Enter Name: ");
				name = Console.ReadLine()?.Trim();
				if (string.IsNullOrEmpty(name))
					Console.WriteLine("Name cannot be empty.");
			} while (string.IsNullOrEmpty(name));

			int severity = ReadInt("Enter Severity (1-5): ", 1, 5);

			patients.Add(new Patient(id, name, severity));
			Console.WriteLine("Patient added.");
		}

		/// <summary>
		/// Keeps asking until the user types a whole number within the given range.
		/// </summary>
		/// <param name="prompt">The text shown to the user.</param>
		/// <param name="min">The smallest accepted value.</param>
		/// <param name="max">The largest accepted value.</param>
		/// <returns>The valid number entered.</returns>
		public static int ReadInt(string prompt, int min, int max)
		{
			while (true)
			{
				Console.Write(prompt);
				if (int.TryParse(Console.ReadLine(), out int value) && value >= min && value <= max)
					return value;
				Console.WriteLine("Invalid input. Please enter a whole number" +
					(min == int.MinValue ? "." : $" between {min} and {max}."));
			}
		}

		/// <summary>Prints every patient in the list, one per line.</summary>
		/// <param name="patients">The list to print.</param>
		public static void PrintPatients(List<Patient> patients)
		{
			if (patients.Count == 0)
			{
				Console.WriteLine("(no patients)");
				return;
			}
			foreach (Patient p in patients)
			{
				Console.WriteLine(p);
			}
		}
	}
}
