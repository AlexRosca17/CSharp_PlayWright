using PlaywrightFramework.objectData.objects;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;

namespace PlaywrightFramework.objectData
{
    public class InputObject
    {
        public static async Task<InputObject> PrepareObjectAsync(string objectType, Dictionary<string, string> InputData)
        {
            await Task.Delay(0);

            switch (objectType.Replace("Test", "Object"))
            {
                case ObjectType.PRACTICE_FORM_OBJECT:
                    return new PracticeFormObject(InputData);
                case ObjectType.ALERT_OBJECT: 
                    return new AlertObject(InputData);
                default:
                    return null;
            }
        }

        public async Task PopulateObjectAsync(Dictionary<string, string> Hash)
        {
            await Task.Delay(0);

            foreach (var propertyInfo in GetType().GetProperties(BindingFlags.Instance |
                       BindingFlags.NonPublic | BindingFlags.Public)
                   .Where(propertyInfo => Hash.ContainsKey(propertyInfo.Name)))
            {
                propertyInfo.SetValue(this, Hash[propertyInfo.Name]);
            }
        }


        public async Task<T> GetSpecificObjectAsync<T>() where T : class
        {
            await Task.Delay(0);

            return this as T;
        }
    }
}
