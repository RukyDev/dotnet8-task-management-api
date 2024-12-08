using SeamLessTodoAPI.DTOs;
using SeamLessTodoAPI.Model;

namespace SeamLessTodoAPI.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly IRepository<Category> _categoryRepository;

        public CategoryService(IRepository<Category> categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<List<CategoryDto>> GetAllCategoriesAsync()
        {
            var categories = _categoryRepository.GetAll().ToList();
            if (categories == null)
            {
                throw new KeyNotFoundException("Category not found.");
            }
            return categories.Select(c => new CategoryDto
            {
                Title = c.Title,
                ParentCategory = c.ParentCategory
            }).ToList();
        }

        public async Task<CategoryDto> GetCategoryByIdAsync(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("ID must be greater than 0.");
            }
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
            {
                throw new KeyNotFoundException($"Category with ID {id} not found.");
            }
            return new CategoryDto
            {
                Title = category.Title,
                ParentCategory = category.ParentCategory
            };
        }

        public async Task<string> AddCategoryAsync(CategoryDto categoryDto)
        {
            if (string.IsNullOrWhiteSpace(categoryDto.Title))
            {
                throw new ArgumentException("Title is required.");
            }
            else
            {
                var category = new Category
                {
                    Title = categoryDto.Title,
                    ParentCategory = categoryDto.ParentCategory
                };
                await _categoryRepository.AddAsync(category);
                return "Success";
            }
        }

        public async Task UpdateCategoryAsync(CategoryDto categoryDto)
        {
            if (string.IsNullOrWhiteSpace(categoryDto.Title))
            {
                throw new ArgumentException("Title is required.");
            }
            var category = await _categoryRepository.GetByIdAsync(categoryDto.Id);
            if (category == null)
            {
                throw new KeyNotFoundException($"Category with ID {categoryDto.Id} not found.");
            }
            category.Title = categoryDto.Title;
            category.ParentCategory = categoryDto.ParentCategory;
            await _categoryRepository.UpdateAsync(category);
        }

        public async Task DeleteCategoryAsync(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("ID must be greater than 0.");
            }
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
            {
                throw new KeyNotFoundException($"Category with ID {id} not found.");
            }
            await _categoryRepository.DeleteAsync(id);
        }
    }

}
