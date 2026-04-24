using AutoMapper;
using Business.Repository.IRepository;
using DataAccess.Data;
using Microsoft.EntityFrameworkCore;
using Models;

namespace Business.Repository
{
    public class SiteSettingsRepository : ISiteSettingsRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public SiteSettingsRepository(ApplicationDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        public async Task<SiteSettingsDTO> GetSiteSettings()
        {
            var settings = await _db.SiteSettings.FirstOrDefaultAsync();

            if (settings == null)
            {
                return new SiteSettingsDTO
                {
                    SiteName = "Hotelier",
                    Email = "info@example.com",
                    Phone = "+012 345 6789",
                    Address = "123 Street, New York, USA",
                    Description = "Welcome to Hotelier - Your Premier Hotel Booking Platform"
                };
            }

            return _mapper.Map<SiteSettingsDTO>(settings);
        }

        public async Task<SiteSettingsDTO> UpdateSiteSettings(SiteSettingsDTO siteSettingsDTO)
        {
            var settings = await _db.SiteSettings.FirstOrDefaultAsync();

            if (settings == null)
            {
                var newSettings = _mapper.Map<SiteSettings>(siteSettingsDTO);
                newSettings.CreatedDate = DateTime.UtcNow;
                newSettings.CreatedBy = string.Empty;

                var addedSettings = await _db.SiteSettings.AddAsync(newSettings);
                await _db.SaveChangesAsync();

                return _mapper.Map<SiteSettingsDTO>(addedSettings.Entity);
            }

            _mapper.Map(siteSettingsDTO, settings);
            settings.ModifiedDate = DateTime.UtcNow;

            _db.SiteSettings.Update(settings);
            await _db.SaveChangesAsync();

            return _mapper.Map<SiteSettingsDTO>(settings);
        }
    }
}
