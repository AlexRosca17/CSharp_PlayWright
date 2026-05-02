using System;
using System.Threading.Tasks;

namespace PlaywrightFramework.loadableComponent
{
    public abstract class CustomLoadableComponent
    {
        public async Task<T> GetAsync<T>() where T : CustomLoadableComponent
        {
            try
            {
                await IsLoadedAsync();
                return (T)this;
            }
            catch (Exception e)
            {
                Console.WriteLine("Error encountered during page load: " + e.Message);
                await LoadAsync();
            }
            await IsLoadedAsync();
            return (T)this;
        }

        public abstract Task LoadAsync();
        public abstract Task IsLoadedAsync();
    }
}
