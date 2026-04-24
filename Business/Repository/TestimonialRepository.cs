using AutoMapper;
using Business.Repository.IRepository;
using DataAccess.Data;
using Microsoft.EntityFrameworkCore;
using Models;

namespace Business.Repository
{
    public class TestimonialRepository : ITestimonialRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public TestimonialRepository(ApplicationDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        public async Task<TestimonialDTO> CreateTestimonial(TestimonialDTO testimonialDTO)
        {
            var testimonial = _mapper.Map<Testimonial>(testimonialDTO);
            testimonial.CreatedDate = DateTime.UtcNow;
            testimonial.CreatedBy = string.Empty;

            var addedTestimonial = await _db.Testimonials.AddAsync(testimonial);
            await _db.SaveChangesAsync();

            return _mapper.Map<TestimonialDTO>(addedTestimonial.Entity);
        }

        public async Task<TestimonialDTO> UpdateTestimonial(int testimonialId, TestimonialDTO testimonialDTO)
        {
            var testimonial = await _db.Testimonials.FindAsync(testimonialId);
            if (testimonial == null)
            {
                throw new KeyNotFoundException($"Testimonial with id {testimonialId} not found");
            }

            _mapper.Map(testimonialDTO, testimonial);
            testimonial.ModifiedDate = DateTime.UtcNow;

            _db.Testimonials.Update(testimonial);
            await _db.SaveChangesAsync();

            return _mapper.Map<TestimonialDTO>(testimonial);
        }

        public async Task<TestimonialDTO> GetTestimonial(int testimonialId)
        {
            var testimonial = await _db.Testimonials.FindAsync(testimonialId);
            if (testimonial == null)
            {
                throw new KeyNotFoundException($"Testimonial with id {testimonialId} not found");
            }

            return _mapper.Map<TestimonialDTO>(testimonial);
        }

        public async Task<int> DeleteTestimonial(int testimonialId)
        {
            var testimonial = await _db.Testimonials.FindAsync(testimonialId);
            if (testimonial == null)
            {
                throw new KeyNotFoundException($"Testimonial with id {testimonialId} not found");
            }

            _db.Testimonials.Remove(testimonial);
            return await _db.SaveChangesAsync();
        }

        public async Task<IEnumerable<TestimonialDTO>> GetAllTestimonials()
        {
            var testimonials = await _db.Testimonials.ToListAsync();
            return _mapper.Map<IEnumerable<TestimonialDTO>>(testimonials);
        }

        public async Task<IEnumerable<TestimonialDTO>> GetActiveTestimonials()
        {
            var testimonials = await _db.Testimonials.Where(t => t.IsActive).ToListAsync();
            return _mapper.Map<IEnumerable<TestimonialDTO>>(testimonials);
        }
    }
}
