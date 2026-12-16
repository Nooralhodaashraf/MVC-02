using MVC_02.Entites.Enums;
using System.ComponentModel.DataAnnotations;

namespace MVC_02.ViewModel.Sessions
{
	public class TrainerSelectViewModel
	{
		public int Id { get; set; }
		public string Name { get; set; } = default!;
	}
}
