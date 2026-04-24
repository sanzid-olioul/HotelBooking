using Models;

namespace Business.Repository.IRepository
{
    public interface INewsletterSubscriptionRepository
    {
        Task<NewsletterSubscriptionDTO> Subscribe(NewsletterSubscriptionDTO subscriptionDTO);
        Task<NewsletterSubscriptionDTO> GetSubscription(int subscriptionId);
        Task<int> Unsubscribe(int subscriptionId);
        Task<IEnumerable<NewsletterSubscriptionDTO>> GetAllSubscriptions();
        Task<bool> IsEmailSubscribed(string email);
    }
}
