namespace API_2.Models
{
	public class User
	{
		public int id { get; set; }

		public string todo { get; set; }

		public bool completed { get; set; }

		public int userId { get; set; }

		public string Totring()
		{
			return $"{id} - {todo} - {completed} - {userId}";
		}



	}
}
