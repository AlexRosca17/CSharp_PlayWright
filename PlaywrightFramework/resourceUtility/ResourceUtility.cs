using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Resources;
using System.Threading.Tasks;

namespace PlaywrightFramework.resourceUtility
{
    public class ResourceUtility
    {
        public ResourceManager Resource { get; private set; }

        public ResourceUtility(string path)
        {
            PrepareResourceAsync(path).Wait();
        }

        public async Task PrepareResourceAsync(string path)
        {
            await Task.Run(() =>
            {
                Resource = new ResourceManager($"PlaywrightFramework.resources.{path.Replace("Test", "Resource")}", Assembly.GetExecutingAssembly());
            });
        }

        public async Task<Dictionary<string, string>> GetAllKeyValueAsync()
        {
            try
            {
                return await Task.Run(() =>
                {
                    var dictionary = new Dictionary<string, string>();
                    foreach (var resource in Resource.GetResourceSet(CultureInfo.CurrentCulture, true, true))
                    {
                        var result = (System.Collections.DictionaryEntry)resource;
                        dictionary.Add(result.Key.ToString(), result.Value.ToString());
                    }
                    return dictionary;
                });
            }
            catch (MissingManifestResourceException ex)
            {
                Debug.WriteLine($"MissingManifestResourceException: {ex.Message}");
                return new Dictionary<string, string>(); 
            }
        }
    }
}
