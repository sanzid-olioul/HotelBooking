using Models;

namespace Business.Repository.IRepository
{
    public interface ISiteSettingsRepository
    {
        Task<SiteSettingsDTO> GetSiteSettings();
        Task<SiteSettingsDTO> UpdateSiteSettings(SiteSettingsDTO siteSettingsDTO);
    }
}
