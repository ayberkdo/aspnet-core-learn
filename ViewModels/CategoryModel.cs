using System.ComponentModel.DataAnnotations;

namespace aspnet_test321.ViewModels
{
    public class CategoryModel
    {
        public int Id { get; set; }

        [Display(Name = "Adı")]
        [Required(ErrorMessage = "Kategori Adı Giriniz!")]
        public string Name { get; set; } = String.Empty;



        [Display(Name = "Aktif")]
        public bool IsActive { get; set; }
    }
}
