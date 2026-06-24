using System.ComponentModel.DataAnnotations;

namespace UserManagementApi.DTOs{
    public class UserRequestDto{
        [Required(ErrorMessage = "Tên không được để trống.")]
        [MaxLength(100, ErrorMessage = "Tên không được vượt quá 100 ký tự.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email không được để trống.")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
        public string Email { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Range(0, 150, ErrorMessage = "Tuổi phải nằm trong khoảng từ 0 đến 150.")]
        public int Age { get; set; }

    }

}