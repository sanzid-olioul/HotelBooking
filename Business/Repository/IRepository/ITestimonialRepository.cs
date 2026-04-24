using Models;

namespace Business.Repository.IRepository
{
    public interface ITestimonialRepository
    {
        Task<TestimonialDTO> CreateTestimonial(TestimonialDTO testimonialDTO);
        Task<TestimonialDTO> UpdateTestimonial(int testimonialId, TestimonialDTO testimonialDTO);
        Task<TestimonialDTO> GetTestimonial(int testimonialId);
        Task<int> DeleteTestimonial(int testimonialId);
        Task<IEnumerable<TestimonialDTO>> GetAllTestimonials();
        Task<IEnumerable<TestimonialDTO>> GetActiveTestimonials();
    }
}
