using Microsoft.JSInterop;

namespace GalleryWebApp.Components
{
    /// <summary>
    /// Helper class để đọc/ghi sessionId từ localStorage của browser
    /// </summary>
    public class SessionHelper
    {
        private readonly IJSRuntime _js;

        public SessionHelper(IJSRuntime js)
        {
            _js = js;
        }

        public async Task SetSessionIdAsync(string sessionId)
        {
            await _js.InvokeVoidAsync("localStorage.setItem", "sessionId", sessionId);
        }

        public async Task<string?> GetSessionIdAsync()
        {
            return await _js.InvokeAsync<string?>("localStorage.getItem", "sessionId");
        }

        public async Task ClearSessionIdAsync()
        {
            await _js.InvokeVoidAsync("localStorage.removeItem", "sessionId");
        }
    }
}
