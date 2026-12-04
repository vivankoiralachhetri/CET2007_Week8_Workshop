CET2007 Week 8 Workshop - Patient Triage System

C# console app (.NET Framework) that shows searching and sorting algorithms and compares how efficient they are.

Exercise summaries

Exercise 1 - Patient class and list. Patient has Id, Name and Severity set by the constructor, and ToString() is overridden. A List<Patient> is printed with a foreach loop.

Exercise 2 - Linear search and bubble sort. Linear search finds a patient by name (case-insensitive), O(n). Bubble sort orders patients by Id, O(n²). A new patient can be entered from the console and added to the list.

Exercise 3 - Binary search and insertion sort. The list is sorted by Id with bubble sort, then binary search finds a patient by Id, O(log n). Insertion sort orders patients by Severity, highest first, O(n²).

Exercise 4 - IComparable, built-in Sort and menu. Patient implements IComparable<Patient> (compares by Name, ignoring case), so patients.Sort() sorts by Name, O(n log n) on average. A while loop with a switch gives a console menu with all features (options 1-7 and 0 to exit). 

How to run

Open CET2007_Week8_Workshop.sln in Visual Studio and press F5. XML documentation is enabled in the project. 
