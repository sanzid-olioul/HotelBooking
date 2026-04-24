using AutoMapper;
using Business.Repository.IRepository;
using DataAccess.Data;
using Microsoft.EntityFrameworkCore;
using Models;

namespace Business.Repository
{
    public class NewsletterSubscriptionRepository : INewsletterSubscriptionRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public NewsletterSubscriptionRepository(ApplicationDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        public async Task<NewsletterSubscriptionDTO> Subscribe(NewsletterSubscriptionDTO subscriptionDTO)
        {
            var existing = await _db.NewsletterSubscriptions
                .FirstOrDefaultAsync(n => n.Email == subscriptionDTO.Email && n.IsActive);

            if (existing != null)
            {
                throw new InvalidOperationException("Email is already subscribed");
            }

            var subscription = _mapper.Map<NewsletterSubscription>(subscriptionDTO);
            subscription.SubscribedDate = DateTime.UtcNow;
            subscription.IsActive = true;

            var addedSubscription = await _db.NewsletterSubscriptions.AddAsync(subscription);
            await _db.SaveChangesAsync();

            return _mapper.Map<NewsletterSubscriptionDTO>(addedSubscription.Entity);
        }

        public async Task<NewsletterSubscriptionDTO> GetSubscription(int subscriptionId)
        {
            var subscription = await _db.NewsletterSubscriptions.FindAsync(subscriptionId);
            if (subscription == null)
            {
                throw new KeyNotFoundException($"Subscription with id {subscriptionId} not found");
            }

            return _mapper.Map<NewsletterSubscriptionDTO>(subscription);
        }

        public async Task<int> Unsubscribe(int subscriptionId)
        {
            var subscription = await _db.NewsletterSubscriptions.FindAsync(subscriptionId);
            if (subscription == null)
            {
                throw new KeyNotFoundException($"Subscription with id {subscriptionId} not found");
            }

            subscription.IsActive = false;
            subscription.UnsubscribedDate = DateTime.UtcNow;
            _db.NewsletterSubscriptions.Update(subscription);
            return await _db.SaveChangesAsync();
        }

        public async Task<IEnumerable<NewsletterSubscriptionDTO>> GetAllSubscriptions()
        {
            var subscriptions = await _db.NewsletterSubscriptions.ToListAsync();
            return _mapper.Map<IEnumerable<NewsletterSubscriptionDTO>>(subscriptions);
        }

        public async Task<bool> IsEmailSubscribed(string email)
        {
            return await _db.NewsletterSubscriptions
                .AnyAsync(n => n.Email == email && n.IsActive);
        }
    }
}
