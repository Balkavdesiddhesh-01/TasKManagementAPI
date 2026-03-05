using System.ComponentModel.DataAnnotations;

namespace TasKManagementAPI.DTOs
{
    public class UpdateTaskDto
    {
        [StringLength(200, MinimumLength =1, ErrorMessage = "Title must be between 1 to 200 character")]
        public string? Title { get; set; }

        [StringLength(1000, ErrorMessage = "Description can not exceed 1000 character")]
        public string? Description { get; set; }

        public bool? IsCompleted {  get; set; }

        [Range(1, 3, ErrorMessage = "Priority must be 1(Low), 2(Medium) or 3(Hight)")]
        public int? Priority { get; set; }
         
        public DateTime? Created { get; set; }

    }
}
