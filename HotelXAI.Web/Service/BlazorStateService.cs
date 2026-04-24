using Models;

namespace HotelXAI.Web.Service
{
    public class BlazorStateService
    {
        private Dictionary<string, object> _state = new();
        private List<HotelRoomDTO> _cachedRooms = new();
        private List<HotelAmenityDTO> _cachedAmenities = new();
        private Dictionary<string, List<object>> _filterCache = new();

        public event Action? OnStateChanged;

        public void SetState(string key, object value)
        {
            if (_state.ContainsKey(key))
                _state[key] = value;
            else
                _state.Add(key, value);

            NotifyStateChanged();
        }

        public T? GetState<T>(string key)
        {
            if (_state.TryGetValue(key, out var value) && value is T typedValue)
                return typedValue;
            return default;
        }

        public void CacheRooms(List<HotelRoomDTO> rooms)
        {
            _cachedRooms = rooms;
            NotifyStateChanged();
        }

        public List<HotelRoomDTO> GetCachedRooms()
        {
            return _cachedRooms;
        }

        public void CacheAmenities(List<HotelAmenityDTO> amenities)
        {
            _cachedAmenities = amenities;
        }

        public List<HotelAmenityDTO> GetCachedAmenities()
        {
            return _cachedAmenities;
        }

        public void CacheFilterResults(string filterId, List<object> results)
        {
            _filterCache[filterId] = results;
            NotifyStateChanged();
        }

        public List<object>? GetCachedFilterResults(string filterId)
        {
            return _filterCache.ContainsKey(filterId) ? _filterCache[filterId] : null;
        }

        public void ClearState(string key)
        {
            if (_state.ContainsKey(key))
                _state.Remove(key);

            NotifyStateChanged();
        }

        public void ClearAllState()
        {
            _state.Clear();
            _cachedRooms.Clear();
            _cachedAmenities.Clear();
            _filterCache.Clear();
            NotifyStateChanged();
        }

        private void NotifyStateChanged() => OnStateChanged?.Invoke();
    }
}
