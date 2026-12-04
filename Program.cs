using System;
using System.Collections.Generic;

namespace CET2007_Week8_Workshop
{
	/// <summary>
	/// Patient Triage System: demonstrates linear search, binary search,
	/// bubble sort, insertion sort and the built-in Sort() with IComparable.
	/// </summary>
	public class Program
	{
		/// <summary>
		/// Entry point. Shows the console menu (Exercise 4) until the user chooses 0 to exit.
		/// </summary>
		/// <param name="args">Command-line arguments (not used).</param>
		public static void Main(string[] args)
		{
			List<Patient> patients = new List<Patient>
			{
				new Patient(101, "Alice Johnson", 4),
				new Patient(205, "Mark Adams", 2),
				new Patient(302, "Sara Lee", 5),
				new Patient(150, "John Carter", 3)
			};

			bool running = true;
			while (running)
			{
				Console.WriteLine("=== Patient Triage System - Exercise 4 ===");
				Console.WriteLine("1) Show all patients");
				Console.WriteLine("2) Search patient by Name (Linear Search)");
				Console.WriteLine("3) Sort by ID (Bubble Sort)");
				Console.WriteLine("4) Search patient by ID (Binary Search)");
				Console.WriteLine("5) Sort by Severity (Insertion Sort, high to low)");
				Console.WriteLine("6) Sort by Name (Built-in Sort using IComparable)");
				Console.WriteLine("7) Add a new patient");
				Console.WriteLine("0) Exit");
				Console.Write("Choose: ");
				string choice = Console.ReadLine()?.Trim();

				switch (choice)
				{
					case "1":
						PrintPatients(patients);
						break;

					case "2":
						SearchByNameMenu(patients);
						break;

					case "3":
						Console.WriteLine("Sorting by ID (Bubble Sort)...");
						BubbleSortById(patients);
						PrintPatients(patients);
						break;

					case "4":
						// Binary search needs sorted data, so sort by Id first.
						BubbleSortById(patients);
						SearchByIdMenu(patients);
						break;

					case "5":
						Console.WriteLine("Sorting by Severity (Insertion Sort, high to low)...");
						InsertionSortBySeverityDescending(patients);
						PrintPatients(patients);
						break;

					case "6":
						Console.WriteLine("Sorting by Name (Built-in Sort using IComparable)...");
						patients.Sort(); // uses Patient.CompareTo (IComparable) -> sorts by Name; O(n log n) on average
						PrintPatients(patients);
						break;

					case "7":
						AddPatient(patients);
						break;

					case "0":
						Console.WriteLine("Goodbye!");
						running = false;
						continue; // skip the blank line below

					default:
						Console.WriteLine("Invalid option. Please choose 0-7.");
						break;
				}
				Console.WriteLine();
			}
		}

		// ------------------------------------------------------------------
		// Searching
		// ------------------------------------------------------------------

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
		/// Binary search: repeatedly halves the search range of a list that is
		/// already sorted by Id (ascending).
		/// Time complexity: O(log n) - each step discards half of the remaining patients.
		/// </summary>
		/// <param name="patients">A list sorted by Id in ascending order.</param>
		/// <param name="id">The Id to look for.</param>
		/// <returns>The matching patient, or null if none is found.</returns>
		public static Patient BinarySearchById(List<Patient> patients, int id)
		{
			// Binary search is O(log n): every comparison throws away half of the
			// remaining patients, so 1,000,000 patients need only about 20 steps.
			int low = 0;
			int high = patients.Count - 1;

			while (low <= high)
			{
				int mid = low + (high - low) / 2;

				if (patients[mid].Id == id)
					return patients[mid];

				if (patients[mid].Id < id)
					low = mid + 1;   // target is in the right half
				else
					high = mid - 1;  // target is in the left half
			}
			return null;
		}

		// ------------------------------------------------------------------
		// Sorting
		// ------------------------------------------------------------------

		/// <summary>
		/// Bubble sort by Id (ascending). Repeatedly swaps neighbouring patients
		/// that are in the wrong order.
		/// Time complexity: O(n²) - nested loops over the list.
		/// </summary>
		/// <param name="patients">The list to sort in place.</param>
		public static void BubbleSortById(List<Patient> patients)
		{
			// Bubble sort is O(n²): two nested loops, so doubling the list size
			// makes the work roughly four times larger.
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
		/// Insertion sort by Severity (descending, highest first). Builds the sorted
		/// part of the list one patient at a time.
		/// Time complexity: O(n²) in the worst case.
		/// </summary>
		/// <param name="patients">The list to sort in place.</param>
		public static void InsertionSortBySeverityDescending(List<Patient> patients)
		{
			// Insertion sort is O(n²) in the worst case (nested loops).
			for (int i = 1; i < patients.Count; i++)
			{
				Patient key = patients[i];
				int j = i - 1;

				// Shift patients with LOWER severity one place to the right.
				while (j >= 0 && patients[j].Severity < key.Severity)
				{
					patients[j + 1] = patients[j];
					j--;
				}
				patients[j + 1] = key;
			}
		}

		// ------------------------------------------------------------------
		// Helpers (input / output)
		// ------------------------------------------------------------------

		/// <summary>Asks for a name and shows the result of the linear search.</summary>
		/// <param name="patients">The list to search.</param>
		public static void SearchByNameMenu(List<Patient> patients)
		{
			Console.Write("Enter a patient name to search: ");
			string name = Console.ReadLine()?.Trim();
			Patient found = LinearSearchByName(patients, name);
			Console.WriteLine(found != null
				? "Patient found: " + found
				: "Patient not found.");
		}

		/// <summary>Asks for an Id and shows the result of the binary search.</summary>
		/// <param name="patients">A list that is already sorted by Id.</param>
		public static void SearchByIdMenu(List<Patient> patients)
		{
			int id = ReadInt("Enter an ID to search (Binary Search): ", int.MinValue, int.MaxValue);
			Patient found = BinarySearchById(patients, id);
			Console.WriteLine(found != null
				? "Found: " + found
				: "Patient with ID " + id + " not found.");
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