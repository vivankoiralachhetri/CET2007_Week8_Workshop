using System;

namespace CET2007_Week8_Workshop
{
	/// <summary>
	/// Represents a patient in the triage system.
	/// Patients can be compared by Name, which allows List&lt;Patient&gt;.Sort() to work.
	/// </summary>
	public class Patient : IComparable<Patient>
	{
		/// <summary>The unique patient identifier.</summary>
		public int Id { get; }

		/// <summary>The patient's full name.</summary>
		public string Name { get; }

		/// <summary>The severity of the patient's condition (1 = low, 5 = critical).</summary>
		public int Severity { get; }

		/// <summary>
		/// Creates a new patient.
		/// </summary>
		/// <param name="id">The patient's unique Id.</param>
		/// <param name="name">The patient's name.</param>
		/// <param name="severity">The severity level (1-5).</param>
		public Patient(int id, string name, int severity)
		{
			Id = id;
			Name = name;
			Severity = severity;
		}

		/// <summary>
		/// Returns the patient as text in the form "ID: x, Name: y, Severity: z".
		/// </summary>
		/// <returns>A formatted string describing the patient.</returns>
		public override string ToString()
		{
			return $"ID: {Id}, Name: {Name}, Severity: {Severity}";
		}

		/// <summary>
		/// Compares this patient with another by Name, alphabetically and ignoring case.
		/// </summary>
		/// <param name="other">The patient to compare with.</param>
		/// <returns>
		/// A negative number if this patient comes first, zero if the names are equal,
		/// or a positive number if this patient comes after <paramref name="other"/>.
		/// </returns>
		public int CompareTo(Patient other)
		{
			if (other == null) return 1; // any real patient comes after null
			return string.Compare(Name, other.Name, StringComparison.OrdinalIgnoreCase);
		}
	}
}