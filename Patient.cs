namespace CET2007_Week8_Workshop
{
	/// <summary>
	/// Represents a patient in the triage system.
	/// </summary>
	public class Patient
	{
		/// <summary>The unique patient identifier.</summary>
		public int Id { get; }

		/// <summary>The patient's name.</summary>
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
		/// Returns the patient as text: "ID: x, Name: y, Severity: z".
		/// </summary>
		/// <returns>A formatted string describing the patient.</returns>
		public override string ToString()
		{
			return $"ID: {Id}, Name: {Name}, Severity: {Severity}";
		}
	}
}
