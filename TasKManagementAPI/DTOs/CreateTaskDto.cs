using System.ComponentModel.DataAnnotations;

namespace TasKManagementAPI.DTOs
{
    public class CreateTaskDto
    {
        [Required(ErrorMessage ="Title is required")]
        [StringLength(200, MinimumLength =1, ErrorMessage ="Title must be between 1 to 200 character")]
        public string Title { get; set; } = string.Empty;
        [StringLength(1000, ErrorMessage ="Description can not exceed 1000 character")]
        public string description { get; set; } = string.Empty;
        [Range(1, 3, ErrorMessage ="Priority must be 1(Low), 2(Medium) or 3(Hight)")]
        public int priority { get; set; } = 1;
    
        public DateTime? DueDate { get; set; }
    }
}
