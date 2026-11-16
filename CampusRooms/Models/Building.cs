using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace CampusRooms.Models
{
    public class Building
    {
        public int Id { get; set; }

        [Display(Name = "Building")]
        [Required(ErrorMessage = "Give the building a name")]
        [StringLength(40, ErrorMessage = "The name is at most 40 characters")]
        public string Name { get; set; } = "";

        [ValidateNever]
        public List<Room> Rooms { get; set; } = new List<Room>();
    }
}
